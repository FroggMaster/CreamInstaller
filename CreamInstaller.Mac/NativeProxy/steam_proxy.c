#include "steam_proxy.h"
#include <dlfcn.h>
#include <mach-o/dyld.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <stdarg.h>
#include <pthread.h>
#include <libgen.h>
#include <limits.h>
#include <unistd.h>
#include <sys/stat.h>

// ---------------------------------------------------------------------------
// Native macOS Steamworks proxy (the Mach-O equivalent of the winmm.dll proxy
// used on Windows). The installer renames the game's original library:
//     libsteam_api.dylib      -> libsteam_api_o.dylib   (original, untouched)
// and installs this proxy in its place. Unity/Steamworks.NET dlopens
// "steam_api" and resolves every SteamAPI_* export from this library.
//
// Behavior:
//  * Every export forwards to the original in libsteam_api_o.dylib (lazy
//    dlsym), except the ownership/DLC queries below, which are answered from
//    the installer's config.
//  * IMPORTANT: nothing is written inside the .app bundle. Any file added to a
//    sealed bundle after signing invalidates the signature and macOS refuses
//    to launch the game. Config + log therefore live OUTSIDE the bundle:
//      ~/Library/Application Support/CreamInstaller/ProxyConfig/<AppName>/
//  * Config lookup order: $CREAMINSTALLER_PROXY_CONFIG, then the default
//    ProxyConfig dir above, then (legacy) next to this dylib.
// ---------------------------------------------------------------------------

static void *g_orig_handle = NULL;
static pthread_once_t g_once = PTHREAD_ONCE_INIT;
static char g_dir[PATH_MAX] = {0};
static char g_log_path[PATH_MAX] = {0};
static uint32_t g_appid = 0;
static bool g_extra_protection = false;
static bool g_loaded = false;

// CreamAPI config state
static uint32_t *g_dlc_ids = NULL;
static char **g_dlc_names = NULL;
static size_t g_dlc_count = 0;
// SmokeAPI config state (when no cream_api.ini unlock list exists)
static bool g_smoke_mode = false;
static int g_default_status = 0; // 0=unlocked, 1=locked, 2=original

enum { ST_UNLOCKED = 0, ST_LOCKED = 1, ST_ORIGINAL = 2 };

void log_line(const char *fmt, ...) {
    if (!g_log_path[0]) return;
    FILE *f = fopen(g_log_path, "a");
    if (!f) return;
    va_list ap; va_start(ap, fmt);
    vfprintf(f, fmt, ap);
    va_end(ap);
    fputc('\n', f);
    fclose(f);
}

static char g_config_dir[PATH_MAX] = {0};

static void setup_paths(void) {
    // Directory of this dylib (robust regardless of which image index we are).
    Dl_info info;
    if (dladdr((void*)setup_paths, &info) && info.dli_fname) {
        strncpy(g_dir, info.dli_fname, sizeof(g_dir) - 1);
        char *slash = strrchr(g_dir, '/');
        if (slash) *slash = '\0';
    } else {
        getcwd(g_dir, sizeof(g_dir));
    }

    // External config/log dir (NEVER inside the sealed .app bundle):
    //   $CREAMINSTALLER_PROXY_CONFIG  (installer sets this path explicitly)
    //   ~/Library/Application Support/CreamInstaller/ProxyConfig/<bundle-name>
    const char *env_dir = getenv("CREAMINSTALLER_PROXY_CONFIG");
    if (env_dir && env_dir[0]) {
        strncpy(g_config_dir, env_dir, sizeof(g_config_dir) - 1);
    } else {
        const char *home = getenv("HOME");
        // Bundle name = component 3 levels above the dylib:
        //   <App>.app/Contents/PlugIns/steam_api.bundle/Contents/MacOS/libsteam_api.dylib
        // Walk up from g_dir to find the .app bundle name.
        char bundle[PATH_MAX] = {0};
        {
            char tmp[PATH_MAX];
            strncpy(tmp, g_dir, sizeof(tmp) - 1);
            for (int i = 0; i < 8; i++) {
                char *slash = strrchr(tmp, '/');
                if (!slash) break;
                *slash = '\0';
                const char *base = slash + 1;
                size_t bl = strlen(base);
                if (bl > 4 && strcmp(base + bl - 4, ".app") == 0) {
                    strncpy(bundle, base, sizeof(bundle) - 1);
                    break;
                }
            }
        }
        if (home && home[0] && bundle[0]) {
            snprintf(g_config_dir, sizeof(g_config_dir),
                     "%s/Library/Application Support/CreamInstaller/ProxyConfig/%s",
                     home, bundle);
        } else if (home && home[0]) {
            snprintf(g_config_dir, sizeof(g_config_dir),
                     "%s/Library/Application Support/CreamInstaller/ProxyConfig",
                     home);
        } else {
            strncpy(g_config_dir, g_dir, sizeof(g_config_dir) - 1);
        }
    }
    // Best-effort: create the external dir (outside any bundle, always safe).
    mkdir(g_config_dir, 0755);
    snprintf(g_log_path, sizeof(g_log_path), "%s/CreamInstallerMacProxy.log", g_config_dir);
}

static bool file_append_line(const char *path, const char *line) {
    FILE *f = fopen(path, "a");
    if (!f) return false;
    fputs(line, f); fputc('\n', f); fclose(f);
    return true;
}

// --- tiny helpers -----------------------------------------------------------

static char *read_file(const char *path, size_t *out_len) {
    FILE *f = fopen(path, "rb");
    if (!f) return NULL;
    fseek(f, 0, SEEK_END);
    long n = ftell(f);
    fseek(f, 0, SEEK_SET);
    if (n < 0) { fclose(f); return NULL; }
    char *buf = malloc((size_t)n + 1);
    if (!buf) { fclose(f); return NULL; }
    size_t r = fread(buf, 1, (size_t)n, f);
    buf[r] = '\0';
    fclose(f);
    if (out_len) *out_len = r;
    return buf;
}

static void trim(char *s) {
    // trim leading/trailing whitespace + CR in place (returns via pointer adjust by caller using offset)
    (void)s;
}

static char *trimmeddup(const char *s, size_t len) {
    while (len > 0 && (s[0] == ' ' || s[0] == '\t' || s[0] == '\r')) { s++; len--; }
    while (len > 0 && (s[len-1] == ' ' || s[len-1] == '\t' || s[len-1] == '\r' || s[len-1] == '\n')) len--;
    char *out = malloc(len + 1);
    memcpy(out, s, len); out[len] = '\0';
    return out;
}

// --- config: cream_api.ini --------------------------------------------------

static void add_dlc(uint32_t id, const char *name) {
    g_dlc_ids = realloc(g_dlc_ids, (g_dlc_count + 1) * sizeof(uint32_t));
    g_dlc_names = realloc(g_dlc_names, (g_dlc_count + 1) * sizeof(char*));
    g_dlc_ids[g_dlc_count] = id;
    g_dlc_names[g_dlc_count] = strdup(name ? name : "");
    g_dlc_count++;
}

static void parse_cream_ini(const char *path) {
    char *text = read_file(path, NULL);
    if (!text) return;
    bool in_dlc = false, in_steam = false;
    char *save = NULL;
    for (char *line = strtok_r(text, "\n", &save); line; line = strtok_r(NULL, "\n", &save)) {
        char *t = trimmeddup(line, strlen(line));
        if (t[0] == ';' || t[0] == '#' || t[0] == '\0') { free(t); continue; }
        if (t[0] == '[') {
            in_dlc = (strcasestr(t, "[dlc]") != NULL);
            in_steam = (strcasestr(t, "[steam]") != NULL);
            free(t); continue;
        }
        char *eq = strchr(t, '=');
        if (!eq) { free(t); continue; }
        *eq = '\0';
        char *key = trimmeddup(t, strlen(t));
        char *val = trimmeddup(eq + 1, strlen(eq + 1));
        if (in_steam) {
            if (!strcasecmp(key, "appid")) g_appid = (uint32_t)strtoul(val, NULL, 10);
            else if (!strcasecmp(key, "extraprotection")) g_extra_protection = (!strcasecmp(val, "true") || !strcmp(val, "1"));
        } else if (in_dlc) {
            char *end = NULL;
            long id = strtol(key, &end, 10);
            if (end != key && id > 0) add_dlc((uint32_t)id, val);
        }
        free(key); free(val); free(t);
    }
    free(text);
    if (g_dlc_count > 0) g_smoke_mode = false;
}

// --- config: SmokeAPI.config.json (minimal parsing) -------------------------

static const char *find_key_value(const char *json, const char *key) {
    char pat[128];
    snprintf(pat, sizeof(pat), "\"%s\"", key);
    const char *p = strstr(json, pat);
    if (!p) return NULL;
    p = strchr(p + strlen(pat), ':');
    return p ? p + 1 : NULL;
}

static void parse_smoke_json(const char *path) {
    char *text = read_file(path, NULL);
    if (!text) return;
    g_smoke_mode = true;
    const char *v = find_key_value(text, "default_app_status");
    if (v) {
        if (strstr(v, "\"locked\"")) g_default_status = ST_LOCKED;
        else if (strstr(v, "\"original\"")) g_default_status = ST_ORIGINAL;
        else g_default_status = ST_UNLOCKED;
    }
    // override_dlc_status: {"<id>": "locked"|"unlocked"|"original"}
    const char *ov = find_key_value(text, "override_dlc_status");
    if (ov) {
        const char *p = ov;
        while (*p && *p != '}') {
            if (*p == '"') {
                char *end = NULL;
                long id = strtol(p + 1, &end, 10);
                if (end != p + 1 && *end == '"') {
                    const char *colon = strchr(end, ':');
                    if (colon) {
                        const char *q = colon + 1;
                        while (*q == ' ' || *q == '\t') q++;
                        if (*q == '"') {
                            if (strncmp(q, "\"locked\"", 8) == 0) {
                                // locked ids are recorded with empty name; dlc_is_unlocked checks locked list via g_dlc_names marker
                                add_dlc((uint32_t)id, "\x01locked");
                            } else if (strncmp(q, "\"unlocked\"", 10) == 0) {
                                add_dlc((uint32_t)id, "\x01unlocked");
                            } else if (strncmp(q, "\"original\"", 10) == 0) {
                                add_dlc((uint32_t)id, "\x01original");
                            }
                        }
                    }
                    p = end + 1; continue;
                }
            }
            p++;
        }
    }
    free(text);
}

// --- init -------------------------------------------------------------------

static void init_once(void) {
    setup_paths();
    // Original library sits next to this proxy.
    char orig_path[PATH_MAX];
    snprintf(orig_path, sizeof(orig_path), "%s/libsteam_api_o.dylib", g_dir);
    g_orig_handle = dlopen(orig_path, RTLD_NOW | RTLD_GLOBAL);
    if (!g_orig_handle) {
        log_line("failed to dlopen original %s: %s", orig_path, dlerror());
        // Last resort: RTLD_DEFAULT search (should not happen; proxy must forward).
        g_orig_handle = RTLD_DEFAULT;
    }
    // Config lives OUTSIDE the sealed bundle (see header). Fall back to the
    // legacy bundle-adjacent location only if the external dir has nothing.
    struct stat st;
    char ini[PATH_MAX], smoke[PATH_MAX];
    bool have_ini = false, have_smoke = false;
    snprintf(ini, sizeof(ini), "%s/cream_api.ini", g_config_dir);
    snprintf(smoke, sizeof(smoke), "%s/SmokeAPI.config.json", g_config_dir);
    have_ini = stat(ini, &st) == 0;
    have_smoke = stat(smoke, &st) == 0;
    if (!have_ini && !have_smoke) {
        snprintf(ini, sizeof(ini), "%s/cream_api.ini", g_dir);
        snprintf(smoke, sizeof(smoke), "%s/SmokeAPI.config.json", g_dir);
        have_ini = stat(ini, &st) == 0;
        have_smoke = stat(smoke, &st) == 0;
    }
    if (have_ini) parse_cream_ini(ini);
    if (g_dlc_count == 0 && have_smoke) parse_smoke_json(smoke);
    g_loaded = true;
    log_line("proxy loaded (dir=%s appid=%u dlcs=%zu smoke=%d default_status=%d extraprot=%d)",
             g_dir, g_appid, g_dlc_count, (int)g_smoke_mode, g_default_status, (int)g_extra_protection);
}

void load_config(void) { pthread_once(&g_once, init_once); }

void *resolve_original(const char *name) {
    load_config();
    void *p = dlsym(g_orig_handle, name);
    return p;
}

// --- config queries ---------------------------------------------------------

static int override_status(uint32_t appid) {
    for (size_t i = 0; i < g_dlc_count; i++) {
        if (g_dlc_ids[i] != appid) continue;
        const char *n = g_dlc_names[i];
        if (n[0] == '\x01') {
            if (strstr(n, "locked")) return ST_LOCKED;
            if (strstr(n, "unlocked")) return ST_UNLOCKED;
            if (strstr(n, "original")) return ST_ORIGINAL;
        }
        return ST_UNLOCKED; // cream_api.ini list membership = unlocked
    }
    return -1;
}

bool dlc_is_unlocked(uint32_t appid) {
    load_config();
    if (appid == 0) return false;
    if (!g_smoke_mode) {
        // CreamAPI semantics: listed in [dlc] = unlocked; everything else = locked.
        return override_status(appid) == ST_UNLOCKED;
    }
    int ov = override_status(appid);
    if (ov == ST_UNLOCKED) return true;
    if (ov == ST_LOCKED) return false;
    if (ov == ST_ORIGINAL) return false; // caller falls back to original where needed
    return g_default_status == ST_UNLOCKED;
}

bool is_locked(uint32_t appid) {
    load_config();
    if (!g_smoke_mode) return override_status(appid) != ST_UNLOCKED;
    int ov = override_status(appid);
    if (ov == ST_LOCKED) return true;
    if (ov == ST_UNLOCKED || ov == ST_ORIGINAL) return false;
    return g_default_status == ST_LOCKED;
}

const char *dlc_name_for(uint32_t appid) {
    load_config();
    for (size_t i = 0; i < g_dlc_count; i++)
        if (g_dlc_ids[i] == appid && g_dlc_names[i][0] != '\x01' && g_dlc_names[i][0])
            return g_dlc_names[i];
    return NULL;
}

uint32_t configured_appid(void) { load_config(); return g_appid; }
bool extra_protection_enabled(void) { load_config(); return g_extra_protection; }

// --- forwarding helpers -----------------------------------------------------

typedef bool (*bool_fn)(void);
typedef void (*void_fn)(void);

static bool forward_bool(const char *name) {
    bool (*fn)(void) = (bool (*)(void))resolve_original(name);
    return fn ? fn() : false;
}
static void forward_void(const char *name) {
    void (*fn)(void) = (void (*)(void))resolve_original(name);
    if (fn) fn();
}

// --- intercepted exports ----------------------------------------------------

bool SteamAPI_Init(void) {
    void *fn = resolve_original("SteamAPI_Init");
    log_line("SteamAPI_Init called (orig fn=%p handle=%p)", fn, g_orig_handle);
    bool r = fn ? ((bool (*)(void))fn)() : false;
    log_line("SteamAPI_Init -> %d", (int)r);
    return r;
}
bool SteamAPI_InitSafe(void) { return forward_bool("SteamAPI_InitSafe"); }
bool SteamAPI_InitAnonymousUser(void) { return forward_bool("SteamAPI_InitAnonymousUser"); }
void SteamAPI_Shutdown(void) { forward_void("SteamAPI_Shutdown"); }
void SteamAPI_RunCallbacks(void) { forward_void("SteamAPI_RunCallbacks"); }
bool SteamAPI_IsSteamRunning(void) { return forward_bool("SteamAPI_IsSteamRunning"); }
bool SteamAPI_RestartAppIfNecessary(uint32_t appid) {
    bool (*fn)(uint32_t) = (bool (*)(uint32_t))resolve_original("SteamAPI_RestartAppIfNecessary");
    return fn ? fn(appid) : false;
}
char *SteamAPI_GetSteamInstallPath(void) {
    char *(*fn)(void) = (char *(*)(void))resolve_original("SteamAPI_GetSteamInstallPath");
    return fn ? fn() : NULL;
}
uint32_t SteamAPI_GetHSteamPipe(void) {
    uint32_t (*fn)(void) = (uint32_t (*)(void))resolve_original("SteamAPI_GetHSteamPipe");
    return fn ? fn() : 0;
}
uint32_t SteamAPI_GetHSteamUser(void) {
    uint32_t (*fn)(void) = (uint32_t (*)(void))resolve_original("SteamAPI_GetHSteamUser");
    return fn ? fn() : 0;
}
uint32_t GetHSteamPipe(void) { return SteamAPI_GetHSteamPipe(); }
uint32_t GetHSteamUser(void) { return SteamAPI_GetHSteamUser(); }

// ISteamApps ownership queries.
bool SteamAPI_ISteamApps_BIsSubscribed(void *self) {
    (void)self; log_line("BIsSubscribed -> true");
    return true;
}
bool SteamAPI_ISteamApps_BIsDlcInstalled(void *self, uint32_t appid) {
    load_config();
    bool r = dlc_is_unlocked(appid);
    log_line("BIsDlcInstalled(%u) -> %d", appid, (int)r);
    return r;
}
bool SteamAPI_ISteamApps_BIsSubscribedApp(void *self, uint32_t appid) {
    load_config();
    bool r = dlc_is_unlocked(appid);
    log_line("BIsSubscribedApp(%u) -> %d", appid, (int)r);
    return r;
}
bool SteamAPI_ISteamApps_BIsSubscribedFromFamilySharing(void *self, uint32_t appid) {
    load_config();
    bool (*fn)(void*, uint32_t) = (bool (*)(void*, uint32_t))resolve_original("SteamAPI_ISteamApps_BIsSubscribedFromFamilySharing");
    if (override_status(appid) == ST_ORIGINAL) return fn ? fn(self, appid) : false;
    bool r = dlc_is_unlocked(appid);
    log_line("BIsSubscribedFromFamilySharing(%u) -> %d", appid, (int)r);
    return r;
}
bool SteamAPI_ISteamApps_BIsSubscribedFromFreeWeekend(void *self, uint32_t appid) {
    load_config();
    bool (*fn)(void*, uint32_t) = (bool (*)(void*, uint32_t))resolve_original("SteamAPI_ISteamApps_BIsSubscribedFromFreeWeekend");
    if (override_status(appid) == ST_ORIGINAL) return fn ? fn(self, appid) : false;
    bool r = dlc_is_unlocked(appid);
    log_line("BIsSubscribedFromFreeWeekend(%u) -> %d", appid, (int)r);
    return r;
}
bool SteamAPI_ISteamApps_BIsCybercafe(void *self) {
    bool (*fn)(void*) = (bool (*)(void*))resolve_original("SteamAPI_ISteamApps_BIsCybercafe");
    return fn ? fn(self) : false;
}
bool SteamAPI_ISteamApps_BIsVACBanned(void *self) {
    bool (*fn)(void*) = (bool (*)(void*))resolve_original("SteamAPI_ISteamApps_BIsVACBanned");
    return fn ? fn(self) : false;
}
bool SteamAPI_ISteamApps_BIsAppInstalled(void *self, uint32_t appid) {
    load_config();
    if (override_status(appid) == ST_UNLOCKED) { log_line("BIsAppInstalled(%u) -> true (config)", appid); return true; }
    bool (*fn)(void*, uint32_t) = (bool (*)(void*, uint32_t))resolve_original("SteamAPI_ISteamApps_BIsAppInstalled");
    return fn ? fn(self, appid) : false;
}
uint32_t SteamAPI_ISteamApps_GetEarliestPurchaseUnixTime(void *self, uint32_t appid) {
    load_config();
    if (dlc_is_unlocked(appid)) { log_line("GetEarliestPurchaseUnixTime(%u) -> 1 (config)", appid); return 1; }
    uint32_t (*fn)(void*, uint32_t) = (uint32_t (*)(void*, uint32_t))resolve_original("SteamAPI_ISteamApps_GetEarliestPurchaseUnixTime");
    return fn ? fn(self, appid) : 0;
}
int SteamAPI_ISteamApps_GetDLCCount(void *self) {
    load_config();
    if (!g_smoke_mode) {
        int r = (int)g_dlc_count;
        log_line("GetDLCCount -> %d (config)", r);
        return r;
    }
    int (*fn)(void*) = (int (*)(void*))resolve_original("SteamAPI_ISteamApps_GetDLCCount");
    int orig = fn ? fn(self) : 0;
    int r = g_default_status == ST_UNLOCKED ? orig : orig;
    log_line("GetDLCCount -> %d (original %d)", r, orig);
    return r;
}
bool SteamAPI_ISteamApps_BGetDLCDataByIndex(void *self, int idx, uint32_t *appid_out, bool *available_out, char *name_buf, int name_size) {
    load_config();
    if (!g_smoke_mode) {
        if (idx < 0 || (size_t)idx >= g_dlc_count) return false;
        if (appid_out) *appid_out = g_dlc_ids[idx];
        if (available_out) *available_out = true;
        if (name_buf && name_size > 0) {
            const char *n = dlc_name_for(g_dlc_ids[idx]);
            snprintf(name_buf, (size_t)name_size, "%s", n ? n : "Unknown");
        }
        log_line("BGetDLCDataByIndex(%d) -> appid=%u (config)", idx, g_dlc_ids[idx]);
        return true;
    }
    bool (*fn)(void*, int, uint32_t*, bool*, char*, int) =
        (bool (*)(void*, int, uint32_t*, bool*, char*, int))resolve_original("SteamAPI_ISteamApps_BGetDLCDataByIndex");
    return fn ? fn(self, idx, appid_out, available_out, name_buf, name_size) : false;
}
uint32_t SteamAPI_ISteamUtils_GetAppID(void *self) {
    load_config();
    uint32_t (*fn)(void*) = (uint32_t (*)(void*))resolve_original("SteamAPI_ISteamUtils_GetAppID");
    uint32_t id = fn ? fn(self) : 0;
    if (id == 0 && g_appid != 0) return g_appid;
    return id;
}
uint64_t SteamAPI_ISteamApps_GetAppOwner(void *self) {
    uint64_t (*fn)(void*) = (uint64_t (*)(void*))resolve_original("SteamAPI_ISteamApps_GetAppOwner");
    return fn ? fn(self) : 0;
}

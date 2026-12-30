#pragma once
#include <stdbool.h>
#include <stdint.h>
#include <stddef.h>

void log_line(const char *fmt, ...);
void *resolve_original(const char *name);
void load_config(void);
bool dlc_is_unlocked(uint32_t appid);
bool is_locked(uint32_t appid);
const char *dlc_name_for(uint32_t appid);
uint32_t configured_appid(void);
bool extra_protection_enabled(void);

// DEPRECATED: argument-dropping C stubs. Replaced by dyld re-export (see build-proxy.sh).
// Kept for reference only; do not compile.
// Auto-generated forwarding stubs. Do not edit by hand.
#include "steam_proxy.h"

static void *orig_sym(const char *name) {
    void *p = resolve_original(name);
    if (!p) { log_line("missing original symbol %s", name); }
    return p;
}

__attribute__((visibility("default"))) void SteamAPI_ISteamAppList_GetAppBuildId(void);
void SteamAPI_ISteamAppList_GetAppBuildId(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamAppList_GetAppBuildId"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamAppList_GetAppInstallDir(void);
void SteamAPI_ISteamAppList_GetAppInstallDir(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamAppList_GetAppInstallDir"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamAppList_GetAppName(void);
void SteamAPI_ISteamAppList_GetAppName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamAppList_GetAppName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamAppList_GetInstalledApps(void);
void SteamAPI_ISteamAppList_GetInstalledApps(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamAppList_GetInstalledApps"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamAppList_GetNumInstalledApps(void);
void SteamAPI_ISteamAppList_GetNumInstalledApps(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamAppList_GetNumInstalledApps"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_BIsLowViolence(void);
void SteamAPI_ISteamApps_BIsLowViolence(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_BIsLowViolence"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_BIsTimedTrial(void);
void SteamAPI_ISteamApps_BIsTimedTrial(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_BIsTimedTrial"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetAppBuildId(void);
void SteamAPI_ISteamApps_GetAppBuildId(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetAppBuildId"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetAppInstallDir(void);
void SteamAPI_ISteamApps_GetAppInstallDir(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetAppInstallDir"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetAvailableGameLanguages(void);
void SteamAPI_ISteamApps_GetAvailableGameLanguages(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetAvailableGameLanguages"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetCurrentBetaName(void);
void SteamAPI_ISteamApps_GetCurrentBetaName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetCurrentBetaName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetCurrentGameLanguage(void);
void SteamAPI_ISteamApps_GetCurrentGameLanguage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetCurrentGameLanguage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetDlcDownloadProgress(void);
void SteamAPI_ISteamApps_GetDlcDownloadProgress(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetDlcDownloadProgress"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetFileDetails(void);
void SteamAPI_ISteamApps_GetFileDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetFileDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetInstalledDepots(void);
void SteamAPI_ISteamApps_GetInstalledDepots(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetInstalledDepots"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetLaunchCommandLine(void);
void SteamAPI_ISteamApps_GetLaunchCommandLine(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetLaunchCommandLine"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_GetLaunchQueryParam(void);
void SteamAPI_ISteamApps_GetLaunchQueryParam(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_GetLaunchQueryParam"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_InstallDLC(void);
void SteamAPI_ISteamApps_InstallDLC(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_InstallDLC"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_MarkContentCorrupt(void);
void SteamAPI_ISteamApps_MarkContentCorrupt(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_MarkContentCorrupt"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_RequestAllProofOfPurchaseKeys(void);
void SteamAPI_ISteamApps_RequestAllProofOfPurchaseKeys(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_RequestAllProofOfPurchaseKeys"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_RequestAppProofOfPurchaseKey(void);
void SteamAPI_ISteamApps_RequestAppProofOfPurchaseKey(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_RequestAppProofOfPurchaseKey"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamApps_UninstallDLC(void);
void SteamAPI_ISteamApps_UninstallDLC(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamApps_UninstallDLC"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_BReleaseSteamPipe(void);
void SteamAPI_ISteamClient_BReleaseSteamPipe(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_BReleaseSteamPipe"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_BShutdownIfAllPipesClosed(void);
void SteamAPI_ISteamClient_BShutdownIfAllPipesClosed(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_BShutdownIfAllPipesClosed"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_ConnectToGlobalUser(void);
void SteamAPI_ISteamClient_ConnectToGlobalUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_ConnectToGlobalUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_CreateLocalUser(void);
void SteamAPI_ISteamClient_CreateLocalUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_CreateLocalUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_CreateSteamPipe(void);
void SteamAPI_ISteamClient_CreateSteamPipe(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_CreateSteamPipe"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetIPCCallCount(void);
void SteamAPI_ISteamClient_GetIPCCallCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetIPCCallCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamAppList(void);
void SteamAPI_ISteamClient_GetISteamAppList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamAppList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamApps(void);
void SteamAPI_ISteamClient_GetISteamApps(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamApps"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamController(void);
void SteamAPI_ISteamClient_GetISteamController(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamController"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamFriends(void);
void SteamAPI_ISteamClient_GetISteamFriends(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamFriends"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamGameSearch(void);
void SteamAPI_ISteamClient_GetISteamGameSearch(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamGameSearch"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamGameServer(void);
void SteamAPI_ISteamClient_GetISteamGameServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamGameServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamGameServerStats(void);
void SteamAPI_ISteamClient_GetISteamGameServerStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamGameServerStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamGenericInterface(void);
void SteamAPI_ISteamClient_GetISteamGenericInterface(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamGenericInterface"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamHTMLSurface(void);
void SteamAPI_ISteamClient_GetISteamHTMLSurface(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamHTMLSurface"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamHTTP(void);
void SteamAPI_ISteamClient_GetISteamHTTP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamHTTP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamInput(void);
void SteamAPI_ISteamClient_GetISteamInput(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamInput"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamInventory(void);
void SteamAPI_ISteamClient_GetISteamInventory(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamInventory"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamMatchmaking(void);
void SteamAPI_ISteamClient_GetISteamMatchmaking(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamMatchmaking"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamMatchmakingServers(void);
void SteamAPI_ISteamClient_GetISteamMatchmakingServers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamMatchmakingServers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamMusic(void);
void SteamAPI_ISteamClient_GetISteamMusic(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamMusic"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamMusicRemote(void);
void SteamAPI_ISteamClient_GetISteamMusicRemote(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamMusicRemote"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamNetworking(void);
void SteamAPI_ISteamClient_GetISteamNetworking(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamNetworking"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamParentalSettings(void);
void SteamAPI_ISteamClient_GetISteamParentalSettings(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamParentalSettings"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamParties(void);
void SteamAPI_ISteamClient_GetISteamParties(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamParties"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamRemotePlay(void);
void SteamAPI_ISteamClient_GetISteamRemotePlay(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamRemotePlay"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamRemoteStorage(void);
void SteamAPI_ISteamClient_GetISteamRemoteStorage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamRemoteStorage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamScreenshots(void);
void SteamAPI_ISteamClient_GetISteamScreenshots(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamScreenshots"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamUGC(void);
void SteamAPI_ISteamClient_GetISteamUGC(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamUGC"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamUser(void);
void SteamAPI_ISteamClient_GetISteamUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamUserStats(void);
void SteamAPI_ISteamClient_GetISteamUserStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamUserStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamUtils(void);
void SteamAPI_ISteamClient_GetISteamUtils(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamUtils"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_GetISteamVideo(void);
void SteamAPI_ISteamClient_GetISteamVideo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_GetISteamVideo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_ReleaseUser(void);
void SteamAPI_ISteamClient_ReleaseUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_ReleaseUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_SetLocalIPBinding(void);
void SteamAPI_ISteamClient_SetLocalIPBinding(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_SetLocalIPBinding"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamClient_SetWarningMessageHook(void);
void SteamAPI_ISteamClient_SetWarningMessageHook(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamClient_SetWarningMessageHook"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_ActivateActionSet(void);
void SteamAPI_ISteamController_ActivateActionSet(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_ActivateActionSet"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_ActivateActionSetLayer(void);
void SteamAPI_ISteamController_ActivateActionSetLayer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_ActivateActionSetLayer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_DeactivateActionSetLayer(void);
void SteamAPI_ISteamController_DeactivateActionSetLayer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_DeactivateActionSetLayer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_DeactivateAllActionSetLayers(void);
void SteamAPI_ISteamController_DeactivateAllActionSetLayers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_DeactivateAllActionSetLayers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetActionOriginFromXboxOrigin(void);
void SteamAPI_ISteamController_GetActionOriginFromXboxOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetActionOriginFromXboxOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetActionSetHandle(void);
void SteamAPI_ISteamController_GetActionSetHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetActionSetHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetActiveActionSetLayers(void);
void SteamAPI_ISteamController_GetActiveActionSetLayers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetActiveActionSetLayers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetAnalogActionData(void);
void SteamAPI_ISteamController_GetAnalogActionData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetAnalogActionData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetAnalogActionHandle(void);
void SteamAPI_ISteamController_GetAnalogActionHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetAnalogActionHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetAnalogActionOrigins(void);
void SteamAPI_ISteamController_GetAnalogActionOrigins(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetAnalogActionOrigins"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetConnectedControllers(void);
void SteamAPI_ISteamController_GetConnectedControllers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetConnectedControllers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetControllerBindingRevision(void);
void SteamAPI_ISteamController_GetControllerBindingRevision(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetControllerBindingRevision"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetControllerForGamepadIndex(void);
void SteamAPI_ISteamController_GetControllerForGamepadIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetControllerForGamepadIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetCurrentActionSet(void);
void SteamAPI_ISteamController_GetCurrentActionSet(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetCurrentActionSet"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetDigitalActionData(void);
void SteamAPI_ISteamController_GetDigitalActionData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetDigitalActionData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetDigitalActionHandle(void);
void SteamAPI_ISteamController_GetDigitalActionHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetDigitalActionHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetDigitalActionOrigins(void);
void SteamAPI_ISteamController_GetDigitalActionOrigins(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetDigitalActionOrigins"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetGamepadIndexForController(void);
void SteamAPI_ISteamController_GetGamepadIndexForController(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetGamepadIndexForController"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetGlyphForActionOrigin(void);
void SteamAPI_ISteamController_GetGlyphForActionOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetGlyphForActionOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetGlyphForXboxOrigin(void);
void SteamAPI_ISteamController_GetGlyphForXboxOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetGlyphForXboxOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetInputTypeForHandle(void);
void SteamAPI_ISteamController_GetInputTypeForHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetInputTypeForHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetMotionData(void);
void SteamAPI_ISteamController_GetMotionData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetMotionData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetStringForActionOrigin(void);
void SteamAPI_ISteamController_GetStringForActionOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetStringForActionOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_GetStringForXboxOrigin(void);
void SteamAPI_ISteamController_GetStringForXboxOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_GetStringForXboxOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_Init(void);
void SteamAPI_ISteamController_Init(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_Init"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_RunFrame(void);
void SteamAPI_ISteamController_RunFrame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_RunFrame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_SetLEDColor(void);
void SteamAPI_ISteamController_SetLEDColor(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_SetLEDColor"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_ShowBindingPanel(void);
void SteamAPI_ISteamController_ShowBindingPanel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_ShowBindingPanel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_Shutdown(void);
void SteamAPI_ISteamController_Shutdown(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_Shutdown"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_StopAnalogActionMomentum(void);
void SteamAPI_ISteamController_StopAnalogActionMomentum(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_StopAnalogActionMomentum"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_TranslateActionOrigin(void);
void SteamAPI_ISteamController_TranslateActionOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_TranslateActionOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_TriggerHapticPulse(void);
void SteamAPI_ISteamController_TriggerHapticPulse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_TriggerHapticPulse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_TriggerRepeatedHapticPulse(void);
void SteamAPI_ISteamController_TriggerRepeatedHapticPulse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_TriggerRepeatedHapticPulse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamController_TriggerVibration(void);
void SteamAPI_ISteamController_TriggerVibration(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamController_TriggerVibration"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ActivateGameOverlay(void);
void SteamAPI_ISteamFriends_ActivateGameOverlay(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ActivateGameOverlay"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialog(void);
void SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialog(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialog"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialogConnectString(void);
void SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialogConnectString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ActivateGameOverlayInviteDialogConnectString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ActivateGameOverlayRemotePlayTogetherInviteDialog(void);
void SteamAPI_ISteamFriends_ActivateGameOverlayRemotePlayTogetherInviteDialog(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ActivateGameOverlayRemotePlayTogetherInviteDialog"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ActivateGameOverlayToStore(void);
void SteamAPI_ISteamFriends_ActivateGameOverlayToStore(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ActivateGameOverlayToStore"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ActivateGameOverlayToUser(void);
void SteamAPI_ISteamFriends_ActivateGameOverlayToUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ActivateGameOverlayToUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ActivateGameOverlayToWebPage(void);
void SteamAPI_ISteamFriends_ActivateGameOverlayToWebPage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ActivateGameOverlayToWebPage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ClearRichPresence(void);
void SteamAPI_ISteamFriends_ClearRichPresence(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ClearRichPresence"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_CloseClanChatWindowInSteam(void);
void SteamAPI_ISteamFriends_CloseClanChatWindowInSteam(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_CloseClanChatWindowInSteam"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_DownloadClanActivityCounts(void);
void SteamAPI_ISteamFriends_DownloadClanActivityCounts(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_DownloadClanActivityCounts"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_EnumerateFollowingList(void);
void SteamAPI_ISteamFriends_EnumerateFollowingList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_EnumerateFollowingList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetChatMemberByIndex(void);
void SteamAPI_ISteamFriends_GetChatMemberByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetChatMemberByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanActivityCounts(void);
void SteamAPI_ISteamFriends_GetClanActivityCounts(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanActivityCounts"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanByIndex(void);
void SteamAPI_ISteamFriends_GetClanByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanChatMemberCount(void);
void SteamAPI_ISteamFriends_GetClanChatMemberCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanChatMemberCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanChatMessage(void);
void SteamAPI_ISteamFriends_GetClanChatMessage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanChatMessage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanCount(void);
void SteamAPI_ISteamFriends_GetClanCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanName(void);
void SteamAPI_ISteamFriends_GetClanName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanOfficerByIndex(void);
void SteamAPI_ISteamFriends_GetClanOfficerByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanOfficerByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanOfficerCount(void);
void SteamAPI_ISteamFriends_GetClanOfficerCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanOfficerCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanOwner(void);
void SteamAPI_ISteamFriends_GetClanOwner(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanOwner"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetClanTag(void);
void SteamAPI_ISteamFriends_GetClanTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetClanTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetCoplayFriend(void);
void SteamAPI_ISteamFriends_GetCoplayFriend(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetCoplayFriend"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetCoplayFriendCount(void);
void SteamAPI_ISteamFriends_GetCoplayFriendCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetCoplayFriendCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFollowerCount(void);
void SteamAPI_ISteamFriends_GetFollowerCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFollowerCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendByIndex(void);
void SteamAPI_ISteamFriends_GetFriendByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendCoplayGame(void);
void SteamAPI_ISteamFriends_GetFriendCoplayGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendCoplayGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendCoplayTime(void);
void SteamAPI_ISteamFriends_GetFriendCoplayTime(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendCoplayTime"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendCount(void);
void SteamAPI_ISteamFriends_GetFriendCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendCountFromSource(void);
void SteamAPI_ISteamFriends_GetFriendCountFromSource(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendCountFromSource"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendFromSourceByIndex(void);
void SteamAPI_ISteamFriends_GetFriendFromSourceByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendFromSourceByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendGamePlayed(void);
void SteamAPI_ISteamFriends_GetFriendGamePlayed(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendGamePlayed"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendMessage(void);
void SteamAPI_ISteamFriends_GetFriendMessage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendMessage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendPersonaName(void);
void SteamAPI_ISteamFriends_GetFriendPersonaName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendPersonaName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendPersonaNameHistory(void);
void SteamAPI_ISteamFriends_GetFriendPersonaNameHistory(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendPersonaNameHistory"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendPersonaState(void);
void SteamAPI_ISteamFriends_GetFriendPersonaState(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendPersonaState"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendRelationship(void);
void SteamAPI_ISteamFriends_GetFriendRelationship(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendRelationship"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendRichPresence(void);
void SteamAPI_ISteamFriends_GetFriendRichPresence(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendRichPresence"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendRichPresenceKeyByIndex(void);
void SteamAPI_ISteamFriends_GetFriendRichPresenceKeyByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendRichPresenceKeyByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendRichPresenceKeyCount(void);
void SteamAPI_ISteamFriends_GetFriendRichPresenceKeyCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendRichPresenceKeyCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendSteamLevel(void);
void SteamAPI_ISteamFriends_GetFriendSteamLevel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendSteamLevel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendsGroupCount(void);
void SteamAPI_ISteamFriends_GetFriendsGroupCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendsGroupCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendsGroupIDByIndex(void);
void SteamAPI_ISteamFriends_GetFriendsGroupIDByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendsGroupIDByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendsGroupMembersCount(void);
void SteamAPI_ISteamFriends_GetFriendsGroupMembersCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendsGroupMembersCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendsGroupMembersList(void);
void SteamAPI_ISteamFriends_GetFriendsGroupMembersList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendsGroupMembersList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetFriendsGroupName(void);
void SteamAPI_ISteamFriends_GetFriendsGroupName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetFriendsGroupName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetLargeFriendAvatar(void);
void SteamAPI_ISteamFriends_GetLargeFriendAvatar(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetLargeFriendAvatar"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetMediumFriendAvatar(void);
void SteamAPI_ISteamFriends_GetMediumFriendAvatar(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetMediumFriendAvatar"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetNumChatsWithUnreadPriorityMessages(void);
void SteamAPI_ISteamFriends_GetNumChatsWithUnreadPriorityMessages(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetNumChatsWithUnreadPriorityMessages"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetPersonaName(void);
void SteamAPI_ISteamFriends_GetPersonaName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetPersonaName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetPersonaState(void);
void SteamAPI_ISteamFriends_GetPersonaState(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetPersonaState"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetPlayerNickname(void);
void SteamAPI_ISteamFriends_GetPlayerNickname(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetPlayerNickname"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetSmallFriendAvatar(void);
void SteamAPI_ISteamFriends_GetSmallFriendAvatar(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetSmallFriendAvatar"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_GetUserRestrictions(void);
void SteamAPI_ISteamFriends_GetUserRestrictions(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_GetUserRestrictions"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_HasFriend(void);
void SteamAPI_ISteamFriends_HasFriend(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_HasFriend"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_InviteUserToGame(void);
void SteamAPI_ISteamFriends_InviteUserToGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_InviteUserToGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_IsClanChatAdmin(void);
void SteamAPI_ISteamFriends_IsClanChatAdmin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_IsClanChatAdmin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_IsClanChatWindowOpenInSteam(void);
void SteamAPI_ISteamFriends_IsClanChatWindowOpenInSteam(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_IsClanChatWindowOpenInSteam"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_IsClanOfficialGameGroup(void);
void SteamAPI_ISteamFriends_IsClanOfficialGameGroup(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_IsClanOfficialGameGroup"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_IsClanPublic(void);
void SteamAPI_ISteamFriends_IsClanPublic(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_IsClanPublic"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_IsFollowing(void);
void SteamAPI_ISteamFriends_IsFollowing(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_IsFollowing"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_IsUserInSource(void);
void SteamAPI_ISteamFriends_IsUserInSource(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_IsUserInSource"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_JoinClanChatRoom(void);
void SteamAPI_ISteamFriends_JoinClanChatRoom(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_JoinClanChatRoom"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_LeaveClanChatRoom(void);
void SteamAPI_ISteamFriends_LeaveClanChatRoom(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_LeaveClanChatRoom"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_OpenClanChatWindowInSteam(void);
void SteamAPI_ISteamFriends_OpenClanChatWindowInSteam(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_OpenClanChatWindowInSteam"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_RegisterProtocolInOverlayBrowser(void);
void SteamAPI_ISteamFriends_RegisterProtocolInOverlayBrowser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_RegisterProtocolInOverlayBrowser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_ReplyToFriendMessage(void);
void SteamAPI_ISteamFriends_ReplyToFriendMessage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_ReplyToFriendMessage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_RequestClanOfficerList(void);
void SteamAPI_ISteamFriends_RequestClanOfficerList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_RequestClanOfficerList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_RequestFriendRichPresence(void);
void SteamAPI_ISteamFriends_RequestFriendRichPresence(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_RequestFriendRichPresence"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_RequestUserInformation(void);
void SteamAPI_ISteamFriends_RequestUserInformation(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_RequestUserInformation"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_SendClanChatMessage(void);
void SteamAPI_ISteamFriends_SendClanChatMessage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_SendClanChatMessage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_SetInGameVoiceSpeaking(void);
void SteamAPI_ISteamFriends_SetInGameVoiceSpeaking(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_SetInGameVoiceSpeaking"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_SetListenForFriendsMessages(void);
void SteamAPI_ISteamFriends_SetListenForFriendsMessages(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_SetListenForFriendsMessages"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_SetPersonaName(void);
void SteamAPI_ISteamFriends_SetPersonaName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_SetPersonaName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_SetPlayedWith(void);
void SteamAPI_ISteamFriends_SetPlayedWith(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_SetPlayedWith"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamFriends_SetRichPresence(void);
void SteamAPI_ISteamFriends_SetRichPresence(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamFriends_SetRichPresence"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_AcceptGame(void);
void SteamAPI_ISteamGameSearch_AcceptGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_AcceptGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_AddGameSearchParams(void);
void SteamAPI_ISteamGameSearch_AddGameSearchParams(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_AddGameSearchParams"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_CancelRequestPlayersForGame(void);
void SteamAPI_ISteamGameSearch_CancelRequestPlayersForGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_CancelRequestPlayersForGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_DeclineGame(void);
void SteamAPI_ISteamGameSearch_DeclineGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_DeclineGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_EndGame(void);
void SteamAPI_ISteamGameSearch_EndGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_EndGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_EndGameSearch(void);
void SteamAPI_ISteamGameSearch_EndGameSearch(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_EndGameSearch"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_HostConfirmGameStart(void);
void SteamAPI_ISteamGameSearch_HostConfirmGameStart(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_HostConfirmGameStart"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_RequestPlayersForGame(void);
void SteamAPI_ISteamGameSearch_RequestPlayersForGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_RequestPlayersForGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_RetrieveConnectionDetails(void);
void SteamAPI_ISteamGameSearch_RetrieveConnectionDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_RetrieveConnectionDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_SearchForGameSolo(void);
void SteamAPI_ISteamGameSearch_SearchForGameSolo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_SearchForGameSolo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_SearchForGameWithLobby(void);
void SteamAPI_ISteamGameSearch_SearchForGameWithLobby(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_SearchForGameWithLobby"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_SetConnectionDetails(void);
void SteamAPI_ISteamGameSearch_SetConnectionDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_SetConnectionDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_SetGameHostParams(void);
void SteamAPI_ISteamGameSearch_SetGameHostParams(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_SetGameHostParams"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameSearch_SubmitPlayerResult(void);
void SteamAPI_ISteamGameSearch_SubmitPlayerResult(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameSearch_SubmitPlayerResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_ClearUserAchievement(void);
void SteamAPI_ISteamGameServerStats_ClearUserAchievement(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_ClearUserAchievement"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_GetUserAchievement(void);
void SteamAPI_ISteamGameServerStats_GetUserAchievement(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_GetUserAchievement"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_GetUserStatFloat(void);
void SteamAPI_ISteamGameServerStats_GetUserStatFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_GetUserStatFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_GetUserStatInt32(void);
void SteamAPI_ISteamGameServerStats_GetUserStatInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_GetUserStatInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_RequestUserStats(void);
void SteamAPI_ISteamGameServerStats_RequestUserStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_RequestUserStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_SetUserAchievement(void);
void SteamAPI_ISteamGameServerStats_SetUserAchievement(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_SetUserAchievement"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_SetUserStatFloat(void);
void SteamAPI_ISteamGameServerStats_SetUserStatFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_SetUserStatFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_SetUserStatInt32(void);
void SteamAPI_ISteamGameServerStats_SetUserStatInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_SetUserStatInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_StoreUserStats(void);
void SteamAPI_ISteamGameServerStats_StoreUserStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_StoreUserStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServerStats_UpdateUserAvgRateStat(void);
void SteamAPI_ISteamGameServerStats_UpdateUserAvgRateStat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServerStats_UpdateUserAvgRateStat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_AssociateWithClan(void);
void SteamAPI_ISteamGameServer_AssociateWithClan(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_AssociateWithClan"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_BLoggedOn(void);
void SteamAPI_ISteamGameServer_BLoggedOn(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_BLoggedOn"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_BSecure(void);
void SteamAPI_ISteamGameServer_BSecure(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_BSecure"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_BUpdateUserData(void);
void SteamAPI_ISteamGameServer_BUpdateUserData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_BUpdateUserData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_BeginAuthSession(void);
void SteamAPI_ISteamGameServer_BeginAuthSession(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_BeginAuthSession"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_CancelAuthTicket(void);
void SteamAPI_ISteamGameServer_CancelAuthTicket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_CancelAuthTicket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_ClearAllKeyValues(void);
void SteamAPI_ISteamGameServer_ClearAllKeyValues(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_ClearAllKeyValues"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_ComputeNewPlayerCompatibility(void);
void SteamAPI_ISteamGameServer_ComputeNewPlayerCompatibility(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_ComputeNewPlayerCompatibility"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_CreateUnauthenticatedUserConnection(void);
void SteamAPI_ISteamGameServer_CreateUnauthenticatedUserConnection(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_CreateUnauthenticatedUserConnection"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_EndAuthSession(void);
void SteamAPI_ISteamGameServer_EndAuthSession(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_EndAuthSession"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_GetAuthSessionTicket(void);
void SteamAPI_ISteamGameServer_GetAuthSessionTicket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_GetAuthSessionTicket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_GetGameplayStats(void);
void SteamAPI_ISteamGameServer_GetGameplayStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_GetGameplayStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_GetNextOutgoingPacket(void);
void SteamAPI_ISteamGameServer_GetNextOutgoingPacket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_GetNextOutgoingPacket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_GetPublicIP(void);
void SteamAPI_ISteamGameServer_GetPublicIP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_GetPublicIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_GetServerReputation(void);
void SteamAPI_ISteamGameServer_GetServerReputation(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_GetServerReputation"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_GetSteamID(void);
void SteamAPI_ISteamGameServer_GetSteamID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_GetSteamID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_HandleIncomingPacket(void);
void SteamAPI_ISteamGameServer_HandleIncomingPacket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_HandleIncomingPacket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_LogOff(void);
void SteamAPI_ISteamGameServer_LogOff(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_LogOff"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_LogOn(void);
void SteamAPI_ISteamGameServer_LogOn(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_LogOn"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_LogOnAnonymous(void);
void SteamAPI_ISteamGameServer_LogOnAnonymous(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_LogOnAnonymous"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_RequestUserGroupStatus(void);
void SteamAPI_ISteamGameServer_RequestUserGroupStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_RequestUserGroupStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SendUserConnectAndAuthenticate_DEPRECATED(void);
void SteamAPI_ISteamGameServer_SendUserConnectAndAuthenticate_DEPRECATED(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SendUserConnectAndAuthenticate_DEPRECATED"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SendUserDisconnect_DEPRECATED(void);
void SteamAPI_ISteamGameServer_SendUserDisconnect_DEPRECATED(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SendUserDisconnect_DEPRECATED"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetAdvertiseServerActive(void);
void SteamAPI_ISteamGameServer_SetAdvertiseServerActive(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetAdvertiseServerActive"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetBotPlayerCount(void);
void SteamAPI_ISteamGameServer_SetBotPlayerCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetBotPlayerCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetDedicatedServer(void);
void SteamAPI_ISteamGameServer_SetDedicatedServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetDedicatedServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetGameData(void);
void SteamAPI_ISteamGameServer_SetGameData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetGameData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetGameDescription(void);
void SteamAPI_ISteamGameServer_SetGameDescription(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetGameDescription"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetGameTags(void);
void SteamAPI_ISteamGameServer_SetGameTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetGameTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetKeyValue(void);
void SteamAPI_ISteamGameServer_SetKeyValue(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetKeyValue"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetMapName(void);
void SteamAPI_ISteamGameServer_SetMapName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetMapName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetMaxPlayerCount(void);
void SteamAPI_ISteamGameServer_SetMaxPlayerCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetMaxPlayerCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetModDir(void);
void SteamAPI_ISteamGameServer_SetModDir(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetModDir"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetPasswordProtected(void);
void SteamAPI_ISteamGameServer_SetPasswordProtected(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetPasswordProtected"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetProduct(void);
void SteamAPI_ISteamGameServer_SetProduct(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetProduct"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetRegion(void);
void SteamAPI_ISteamGameServer_SetRegion(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetRegion"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetServerName(void);
void SteamAPI_ISteamGameServer_SetServerName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetServerName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetSpectatorPort(void);
void SteamAPI_ISteamGameServer_SetSpectatorPort(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetSpectatorPort"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_SetSpectatorServerName(void);
void SteamAPI_ISteamGameServer_SetSpectatorServerName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_SetSpectatorServerName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_UserHasLicenseForApp(void);
void SteamAPI_ISteamGameServer_UserHasLicenseForApp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_UserHasLicenseForApp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamGameServer_WasRestartRequested(void);
void SteamAPI_ISteamGameServer_WasRestartRequested(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamGameServer_WasRestartRequested"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_AddHeader(void);
void SteamAPI_ISteamHTMLSurface_AddHeader(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_AddHeader"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_AllowStartRequest(void);
void SteamAPI_ISteamHTMLSurface_AllowStartRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_AllowStartRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_CopyToClipboard(void);
void SteamAPI_ISteamHTMLSurface_CopyToClipboard(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_CopyToClipboard"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_CreateBrowser(void);
void SteamAPI_ISteamHTMLSurface_CreateBrowser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_CreateBrowser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_ExecuteJavascript(void);
void SteamAPI_ISteamHTMLSurface_ExecuteJavascript(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_ExecuteJavascript"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_FileLoadDialogResponse(void);
void SteamAPI_ISteamHTMLSurface_FileLoadDialogResponse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_FileLoadDialogResponse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_Find(void);
void SteamAPI_ISteamHTMLSurface_Find(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_Find"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_GetLinkAtPosition(void);
void SteamAPI_ISteamHTMLSurface_GetLinkAtPosition(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_GetLinkAtPosition"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_GoBack(void);
void SteamAPI_ISteamHTMLSurface_GoBack(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_GoBack"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_GoForward(void);
void SteamAPI_ISteamHTMLSurface_GoForward(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_GoForward"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_Init(void);
void SteamAPI_ISteamHTMLSurface_Init(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_Init"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_JSDialogResponse(void);
void SteamAPI_ISteamHTMLSurface_JSDialogResponse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_JSDialogResponse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_KeyChar(void);
void SteamAPI_ISteamHTMLSurface_KeyChar(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_KeyChar"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_KeyDown(void);
void SteamAPI_ISteamHTMLSurface_KeyDown(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_KeyDown"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_KeyUp(void);
void SteamAPI_ISteamHTMLSurface_KeyUp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_KeyUp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_LoadURL(void);
void SteamAPI_ISteamHTMLSurface_LoadURL(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_LoadURL"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_MouseDoubleClick(void);
void SteamAPI_ISteamHTMLSurface_MouseDoubleClick(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_MouseDoubleClick"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_MouseDown(void);
void SteamAPI_ISteamHTMLSurface_MouseDown(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_MouseDown"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_MouseMove(void);
void SteamAPI_ISteamHTMLSurface_MouseMove(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_MouseMove"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_MouseUp(void);
void SteamAPI_ISteamHTMLSurface_MouseUp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_MouseUp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_MouseWheel(void);
void SteamAPI_ISteamHTMLSurface_MouseWheel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_MouseWheel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_OpenDeveloperTools(void);
void SteamAPI_ISteamHTMLSurface_OpenDeveloperTools(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_OpenDeveloperTools"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_PasteFromClipboard(void);
void SteamAPI_ISteamHTMLSurface_PasteFromClipboard(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_PasteFromClipboard"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_Reload(void);
void SteamAPI_ISteamHTMLSurface_Reload(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_Reload"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_RemoveBrowser(void);
void SteamAPI_ISteamHTMLSurface_RemoveBrowser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_RemoveBrowser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetBackgroundMode(void);
void SteamAPI_ISteamHTMLSurface_SetBackgroundMode(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetBackgroundMode"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetCookie(void);
void SteamAPI_ISteamHTMLSurface_SetCookie(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetCookie"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetDPIScalingFactor(void);
void SteamAPI_ISteamHTMLSurface_SetDPIScalingFactor(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetDPIScalingFactor"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetHorizontalScroll(void);
void SteamAPI_ISteamHTMLSurface_SetHorizontalScroll(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetHorizontalScroll"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetKeyFocus(void);
void SteamAPI_ISteamHTMLSurface_SetKeyFocus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetKeyFocus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetPageScaleFactor(void);
void SteamAPI_ISteamHTMLSurface_SetPageScaleFactor(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetPageScaleFactor"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetSize(void);
void SteamAPI_ISteamHTMLSurface_SetSize(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetSize"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_SetVerticalScroll(void);
void SteamAPI_ISteamHTMLSurface_SetVerticalScroll(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_SetVerticalScroll"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_Shutdown(void);
void SteamAPI_ISteamHTMLSurface_Shutdown(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_Shutdown"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_StopFind(void);
void SteamAPI_ISteamHTMLSurface_StopFind(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_StopFind"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_StopLoad(void);
void SteamAPI_ISteamHTMLSurface_StopLoad(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_StopLoad"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTMLSurface_ViewSource(void);
void SteamAPI_ISteamHTMLSurface_ViewSource(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTMLSurface_ViewSource"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_CreateCookieContainer(void);
void SteamAPI_ISteamHTTP_CreateCookieContainer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_CreateCookieContainer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_CreateHTTPRequest(void);
void SteamAPI_ISteamHTTP_CreateHTTPRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_CreateHTTPRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_DeferHTTPRequest(void);
void SteamAPI_ISteamHTTP_DeferHTTPRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_DeferHTTPRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_GetHTTPDownloadProgressPct(void);
void SteamAPI_ISteamHTTP_GetHTTPDownloadProgressPct(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_GetHTTPDownloadProgressPct"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_GetHTTPRequestWasTimedOut(void);
void SteamAPI_ISteamHTTP_GetHTTPRequestWasTimedOut(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_GetHTTPRequestWasTimedOut"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_GetHTTPResponseBodyData(void);
void SteamAPI_ISteamHTTP_GetHTTPResponseBodyData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_GetHTTPResponseBodyData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_GetHTTPResponseBodySize(void);
void SteamAPI_ISteamHTTP_GetHTTPResponseBodySize(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_GetHTTPResponseBodySize"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_GetHTTPResponseHeaderSize(void);
void SteamAPI_ISteamHTTP_GetHTTPResponseHeaderSize(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_GetHTTPResponseHeaderSize"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_GetHTTPResponseHeaderValue(void);
void SteamAPI_ISteamHTTP_GetHTTPResponseHeaderValue(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_GetHTTPResponseHeaderValue"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_GetHTTPStreamingResponseBodyData(void);
void SteamAPI_ISteamHTTP_GetHTTPStreamingResponseBodyData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_GetHTTPStreamingResponseBodyData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_PrioritizeHTTPRequest(void);
void SteamAPI_ISteamHTTP_PrioritizeHTTPRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_PrioritizeHTTPRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_ReleaseCookieContainer(void);
void SteamAPI_ISteamHTTP_ReleaseCookieContainer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_ReleaseCookieContainer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_ReleaseHTTPRequest(void);
void SteamAPI_ISteamHTTP_ReleaseHTTPRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_ReleaseHTTPRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SendHTTPRequest(void);
void SteamAPI_ISteamHTTP_SendHTTPRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SendHTTPRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SendHTTPRequestAndStreamResponse(void);
void SteamAPI_ISteamHTTP_SendHTTPRequestAndStreamResponse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SendHTTPRequestAndStreamResponse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetCookie(void);
void SteamAPI_ISteamHTTP_SetCookie(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetCookie"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestAbsoluteTimeoutMS(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestAbsoluteTimeoutMS(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestAbsoluteTimeoutMS"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestContextValue(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestContextValue(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestContextValue"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestCookieContainer(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestCookieContainer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestCookieContainer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestGetOrPostParameter(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestGetOrPostParameter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestGetOrPostParameter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestHeaderValue(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestHeaderValue(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestHeaderValue"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestNetworkActivityTimeout(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestNetworkActivityTimeout(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestNetworkActivityTimeout"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestRawPostBody(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestRawPostBody(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestRawPostBody"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestRequiresVerifiedCertificate(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestRequiresVerifiedCertificate(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestRequiresVerifiedCertificate"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamHTTP_SetHTTPRequestUserAgentInfo(void);
void SteamAPI_ISteamHTTP_SetHTTPRequestUserAgentInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamHTTP_SetHTTPRequestUserAgentInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_ActivateActionSet(void);
void SteamAPI_ISteamInput_ActivateActionSet(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_ActivateActionSet"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_ActivateActionSetLayer(void);
void SteamAPI_ISteamInput_ActivateActionSetLayer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_ActivateActionSetLayer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_BNewDataAvailable(void);
void SteamAPI_ISteamInput_BNewDataAvailable(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_BNewDataAvailable"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_BWaitForData(void);
void SteamAPI_ISteamInput_BWaitForData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_BWaitForData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_DeactivateActionSetLayer(void);
void SteamAPI_ISteamInput_DeactivateActionSetLayer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_DeactivateActionSetLayer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_DeactivateAllActionSetLayers(void);
void SteamAPI_ISteamInput_DeactivateAllActionSetLayers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_DeactivateAllActionSetLayers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_EnableActionEventCallbacks(void);
void SteamAPI_ISteamInput_EnableActionEventCallbacks(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_EnableActionEventCallbacks"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_EnableDeviceCallbacks(void);
void SteamAPI_ISteamInput_EnableDeviceCallbacks(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_EnableDeviceCallbacks"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetActionOriginFromXboxOrigin(void);
void SteamAPI_ISteamInput_GetActionOriginFromXboxOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetActionOriginFromXboxOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetActionSetHandle(void);
void SteamAPI_ISteamInput_GetActionSetHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetActionSetHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetActiveActionSetLayers(void);
void SteamAPI_ISteamInput_GetActiveActionSetLayers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetActiveActionSetLayers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetAnalogActionData(void);
void SteamAPI_ISteamInput_GetAnalogActionData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetAnalogActionData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetAnalogActionHandle(void);
void SteamAPI_ISteamInput_GetAnalogActionHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetAnalogActionHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetAnalogActionOrigins(void);
void SteamAPI_ISteamInput_GetAnalogActionOrigins(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetAnalogActionOrigins"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetConnectedControllers(void);
void SteamAPI_ISteamInput_GetConnectedControllers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetConnectedControllers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetControllerForGamepadIndex(void);
void SteamAPI_ISteamInput_GetControllerForGamepadIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetControllerForGamepadIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetCurrentActionSet(void);
void SteamAPI_ISteamInput_GetCurrentActionSet(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetCurrentActionSet"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetDeviceBindingRevision(void);
void SteamAPI_ISteamInput_GetDeviceBindingRevision(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetDeviceBindingRevision"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetDigitalActionData(void);
void SteamAPI_ISteamInput_GetDigitalActionData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetDigitalActionData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetDigitalActionHandle(void);
void SteamAPI_ISteamInput_GetDigitalActionHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetDigitalActionHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetDigitalActionOrigins(void);
void SteamAPI_ISteamInput_GetDigitalActionOrigins(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetDigitalActionOrigins"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetGamepadIndexForController(void);
void SteamAPI_ISteamInput_GetGamepadIndexForController(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetGamepadIndexForController"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetGlyphForActionOrigin_Legacy(void);
void SteamAPI_ISteamInput_GetGlyphForActionOrigin_Legacy(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetGlyphForActionOrigin_Legacy"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetGlyphForXboxOrigin(void);
void SteamAPI_ISteamInput_GetGlyphForXboxOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetGlyphForXboxOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetGlyphPNGForActionOrigin(void);
void SteamAPI_ISteamInput_GetGlyphPNGForActionOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetGlyphPNGForActionOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetGlyphSVGForActionOrigin(void);
void SteamAPI_ISteamInput_GetGlyphSVGForActionOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetGlyphSVGForActionOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetInputTypeForHandle(void);
void SteamAPI_ISteamInput_GetInputTypeForHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetInputTypeForHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetMotionData(void);
void SteamAPI_ISteamInput_GetMotionData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetMotionData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetRemotePlaySessionID(void);
void SteamAPI_ISteamInput_GetRemotePlaySessionID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetRemotePlaySessionID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetSessionInputConfigurationSettings(void);
void SteamAPI_ISteamInput_GetSessionInputConfigurationSettings(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetSessionInputConfigurationSettings"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetStringForActionOrigin(void);
void SteamAPI_ISteamInput_GetStringForActionOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetStringForActionOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetStringForAnalogActionName(void);
void SteamAPI_ISteamInput_GetStringForAnalogActionName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetStringForAnalogActionName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetStringForDigitalActionName(void);
void SteamAPI_ISteamInput_GetStringForDigitalActionName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetStringForDigitalActionName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_GetStringForXboxOrigin(void);
void SteamAPI_ISteamInput_GetStringForXboxOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_GetStringForXboxOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_Init(void);
void SteamAPI_ISteamInput_Init(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_Init"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_Legacy_TriggerHapticPulse(void);
void SteamAPI_ISteamInput_Legacy_TriggerHapticPulse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_Legacy_TriggerHapticPulse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_Legacy_TriggerRepeatedHapticPulse(void);
void SteamAPI_ISteamInput_Legacy_TriggerRepeatedHapticPulse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_Legacy_TriggerRepeatedHapticPulse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_RunFrame(void);
void SteamAPI_ISteamInput_RunFrame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_RunFrame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_SetInputActionManifestFilePath(void);
void SteamAPI_ISteamInput_SetInputActionManifestFilePath(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_SetInputActionManifestFilePath"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_SetLEDColor(void);
void SteamAPI_ISteamInput_SetLEDColor(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_SetLEDColor"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_ShowBindingPanel(void);
void SteamAPI_ISteamInput_ShowBindingPanel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_ShowBindingPanel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_Shutdown(void);
void SteamAPI_ISteamInput_Shutdown(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_Shutdown"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_StopAnalogActionMomentum(void);
void SteamAPI_ISteamInput_StopAnalogActionMomentum(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_StopAnalogActionMomentum"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_TranslateActionOrigin(void);
void SteamAPI_ISteamInput_TranslateActionOrigin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_TranslateActionOrigin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_TriggerSimpleHapticEvent(void);
void SteamAPI_ISteamInput_TriggerSimpleHapticEvent(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_TriggerSimpleHapticEvent"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_TriggerVibration(void);
void SteamAPI_ISteamInput_TriggerVibration(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_TriggerVibration"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInput_TriggerVibrationExtended(void);
void SteamAPI_ISteamInput_TriggerVibrationExtended(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInput_TriggerVibrationExtended"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_AddPromoItem(void);
void SteamAPI_ISteamInventory_AddPromoItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_AddPromoItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_AddPromoItems(void);
void SteamAPI_ISteamInventory_AddPromoItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_AddPromoItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_CheckResultSteamID(void);
void SteamAPI_ISteamInventory_CheckResultSteamID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_CheckResultSteamID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_ConsumeItem(void);
void SteamAPI_ISteamInventory_ConsumeItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_ConsumeItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_DeserializeResult(void);
void SteamAPI_ISteamInventory_DeserializeResult(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_DeserializeResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_DestroyResult(void);
void SteamAPI_ISteamInventory_DestroyResult(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_DestroyResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_ExchangeItems(void);
void SteamAPI_ISteamInventory_ExchangeItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_ExchangeItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GenerateItems(void);
void SteamAPI_ISteamInventory_GenerateItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GenerateItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetAllItems(void);
void SteamAPI_ISteamInventory_GetAllItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetAllItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetEligiblePromoItemDefinitionIDs(void);
void SteamAPI_ISteamInventory_GetEligiblePromoItemDefinitionIDs(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetEligiblePromoItemDefinitionIDs"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetItemDefinitionIDs(void);
void SteamAPI_ISteamInventory_GetItemDefinitionIDs(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetItemDefinitionIDs"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetItemDefinitionProperty(void);
void SteamAPI_ISteamInventory_GetItemDefinitionProperty(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetItemDefinitionProperty"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetItemPrice(void);
void SteamAPI_ISteamInventory_GetItemPrice(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetItemPrice"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetItemsByID(void);
void SteamAPI_ISteamInventory_GetItemsByID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetItemsByID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetItemsWithPrices(void);
void SteamAPI_ISteamInventory_GetItemsWithPrices(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetItemsWithPrices"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetNumItemsWithPrices(void);
void SteamAPI_ISteamInventory_GetNumItemsWithPrices(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetNumItemsWithPrices"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetResultItemProperty(void);
void SteamAPI_ISteamInventory_GetResultItemProperty(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetResultItemProperty"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetResultItems(void);
void SteamAPI_ISteamInventory_GetResultItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetResultItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetResultStatus(void);
void SteamAPI_ISteamInventory_GetResultStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetResultStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GetResultTimestamp(void);
void SteamAPI_ISteamInventory_GetResultTimestamp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GetResultTimestamp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_GrantPromoItems(void);
void SteamAPI_ISteamInventory_GrantPromoItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_GrantPromoItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_InspectItem(void);
void SteamAPI_ISteamInventory_InspectItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_InspectItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_LoadItemDefinitions(void);
void SteamAPI_ISteamInventory_LoadItemDefinitions(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_LoadItemDefinitions"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_RemoveProperty(void);
void SteamAPI_ISteamInventory_RemoveProperty(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_RemoveProperty"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_RequestEligiblePromoItemDefinitionsIDs(void);
void SteamAPI_ISteamInventory_RequestEligiblePromoItemDefinitionsIDs(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_RequestEligiblePromoItemDefinitionsIDs"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_RequestPrices(void);
void SteamAPI_ISteamInventory_RequestPrices(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_RequestPrices"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_SendItemDropHeartbeat(void);
void SteamAPI_ISteamInventory_SendItemDropHeartbeat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_SendItemDropHeartbeat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_SerializeResult(void);
void SteamAPI_ISteamInventory_SerializeResult(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_SerializeResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_SetPropertyBool(void);
void SteamAPI_ISteamInventory_SetPropertyBool(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_SetPropertyBool"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_SetPropertyFloat(void);
void SteamAPI_ISteamInventory_SetPropertyFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_SetPropertyFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_SetPropertyInt64(void);
void SteamAPI_ISteamInventory_SetPropertyInt64(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_SetPropertyInt64"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_SetPropertyString(void);
void SteamAPI_ISteamInventory_SetPropertyString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_SetPropertyString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_StartPurchase(void);
void SteamAPI_ISteamInventory_StartPurchase(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_StartPurchase"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_StartUpdateProperties(void);
void SteamAPI_ISteamInventory_StartUpdateProperties(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_StartUpdateProperties"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_SubmitUpdateProperties(void);
void SteamAPI_ISteamInventory_SubmitUpdateProperties(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_SubmitUpdateProperties"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_TradeItems(void);
void SteamAPI_ISteamInventory_TradeItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_TradeItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_TransferItemQuantity(void);
void SteamAPI_ISteamInventory_TransferItemQuantity(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_TransferItemQuantity"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamInventory_TriggerItemDrop(void);
void SteamAPI_ISteamInventory_TriggerItemDrop(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamInventory_TriggerItemDrop"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingPingResponse_ServerFailedToRespond(void);
void SteamAPI_ISteamMatchmakingPingResponse_ServerFailedToRespond(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingPingResponse_ServerFailedToRespond"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingPingResponse_ServerResponded(void);
void SteamAPI_ISteamMatchmakingPingResponse_ServerResponded(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingPingResponse_ServerResponded"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingPlayersResponse_AddPlayerToList(void);
void SteamAPI_ISteamMatchmakingPlayersResponse_AddPlayerToList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingPlayersResponse_AddPlayerToList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingPlayersResponse_PlayersFailedToRespond(void);
void SteamAPI_ISteamMatchmakingPlayersResponse_PlayersFailedToRespond(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingPlayersResponse_PlayersFailedToRespond"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingPlayersResponse_PlayersRefreshComplete(void);
void SteamAPI_ISteamMatchmakingPlayersResponse_PlayersRefreshComplete(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingPlayersResponse_PlayersRefreshComplete"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingRulesResponse_RulesFailedToRespond(void);
void SteamAPI_ISteamMatchmakingRulesResponse_RulesFailedToRespond(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingRulesResponse_RulesFailedToRespond"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingRulesResponse_RulesRefreshComplete(void);
void SteamAPI_ISteamMatchmakingRulesResponse_RulesRefreshComplete(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingRulesResponse_RulesRefreshComplete"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingRulesResponse_RulesResponded(void);
void SteamAPI_ISteamMatchmakingRulesResponse_RulesResponded(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingRulesResponse_RulesResponded"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServerListResponse_RefreshComplete(void);
void SteamAPI_ISteamMatchmakingServerListResponse_RefreshComplete(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServerListResponse_RefreshComplete"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServerListResponse_ServerFailedToRespond(void);
void SteamAPI_ISteamMatchmakingServerListResponse_ServerFailedToRespond(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServerListResponse_ServerFailedToRespond"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServerListResponse_ServerResponded(void);
void SteamAPI_ISteamMatchmakingServerListResponse_ServerResponded(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServerListResponse_ServerResponded"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_CancelQuery(void);
void SteamAPI_ISteamMatchmakingServers_CancelQuery(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_CancelQuery"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_CancelServerQuery(void);
void SteamAPI_ISteamMatchmakingServers_CancelServerQuery(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_CancelServerQuery"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_GetServerCount(void);
void SteamAPI_ISteamMatchmakingServers_GetServerCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_GetServerCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_GetServerDetails(void);
void SteamAPI_ISteamMatchmakingServers_GetServerDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_GetServerDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_IsRefreshing(void);
void SteamAPI_ISteamMatchmakingServers_IsRefreshing(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_IsRefreshing"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_PingServer(void);
void SteamAPI_ISteamMatchmakingServers_PingServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_PingServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_PlayerDetails(void);
void SteamAPI_ISteamMatchmakingServers_PlayerDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_PlayerDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RefreshQuery(void);
void SteamAPI_ISteamMatchmakingServers_RefreshQuery(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RefreshQuery"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RefreshServer(void);
void SteamAPI_ISteamMatchmakingServers_RefreshServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RefreshServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_ReleaseRequest(void);
void SteamAPI_ISteamMatchmakingServers_ReleaseRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_ReleaseRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RequestFavoritesServerList(void);
void SteamAPI_ISteamMatchmakingServers_RequestFavoritesServerList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RequestFavoritesServerList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RequestFriendsServerList(void);
void SteamAPI_ISteamMatchmakingServers_RequestFriendsServerList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RequestFriendsServerList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RequestHistoryServerList(void);
void SteamAPI_ISteamMatchmakingServers_RequestHistoryServerList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RequestHistoryServerList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RequestInternetServerList(void);
void SteamAPI_ISteamMatchmakingServers_RequestInternetServerList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RequestInternetServerList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RequestLANServerList(void);
void SteamAPI_ISteamMatchmakingServers_RequestLANServerList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RequestLANServerList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_RequestSpectatorServerList(void);
void SteamAPI_ISteamMatchmakingServers_RequestSpectatorServerList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_RequestSpectatorServerList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmakingServers_ServerRules(void);
void SteamAPI_ISteamMatchmakingServers_ServerRules(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmakingServers_ServerRules"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddFavoriteGame(void);
void SteamAPI_ISteamMatchmaking_AddFavoriteGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddFavoriteGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddRequestLobbyListCompatibleMembersFilter(void);
void SteamAPI_ISteamMatchmaking_AddRequestLobbyListCompatibleMembersFilter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddRequestLobbyListCompatibleMembersFilter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddRequestLobbyListDistanceFilter(void);
void SteamAPI_ISteamMatchmaking_AddRequestLobbyListDistanceFilter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddRequestLobbyListDistanceFilter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddRequestLobbyListFilterSlotsAvailable(void);
void SteamAPI_ISteamMatchmaking_AddRequestLobbyListFilterSlotsAvailable(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddRequestLobbyListFilterSlotsAvailable"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddRequestLobbyListNearValueFilter(void);
void SteamAPI_ISteamMatchmaking_AddRequestLobbyListNearValueFilter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddRequestLobbyListNearValueFilter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddRequestLobbyListNumericalFilter(void);
void SteamAPI_ISteamMatchmaking_AddRequestLobbyListNumericalFilter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddRequestLobbyListNumericalFilter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddRequestLobbyListResultCountFilter(void);
void SteamAPI_ISteamMatchmaking_AddRequestLobbyListResultCountFilter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddRequestLobbyListResultCountFilter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_AddRequestLobbyListStringFilter(void);
void SteamAPI_ISteamMatchmaking_AddRequestLobbyListStringFilter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_AddRequestLobbyListStringFilter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_CreateLobby(void);
void SteamAPI_ISteamMatchmaking_CreateLobby(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_CreateLobby"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_DeleteLobbyData(void);
void SteamAPI_ISteamMatchmaking_DeleteLobbyData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_DeleteLobbyData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetFavoriteGame(void);
void SteamAPI_ISteamMatchmaking_GetFavoriteGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetFavoriteGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetFavoriteGameCount(void);
void SteamAPI_ISteamMatchmaking_GetFavoriteGameCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetFavoriteGameCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyByIndex(void);
void SteamAPI_ISteamMatchmaking_GetLobbyByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyChatEntry(void);
void SteamAPI_ISteamMatchmaking_GetLobbyChatEntry(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyChatEntry"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyData(void);
void SteamAPI_ISteamMatchmaking_GetLobbyData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyDataByIndex(void);
void SteamAPI_ISteamMatchmaking_GetLobbyDataByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyDataByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyDataCount(void);
void SteamAPI_ISteamMatchmaking_GetLobbyDataCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyDataCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyGameServer(void);
void SteamAPI_ISteamMatchmaking_GetLobbyGameServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyGameServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyMemberByIndex(void);
void SteamAPI_ISteamMatchmaking_GetLobbyMemberByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyMemberByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyMemberData(void);
void SteamAPI_ISteamMatchmaking_GetLobbyMemberData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyMemberData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyMemberLimit(void);
void SteamAPI_ISteamMatchmaking_GetLobbyMemberLimit(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyMemberLimit"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetLobbyOwner(void);
void SteamAPI_ISteamMatchmaking_GetLobbyOwner(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetLobbyOwner"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_GetNumLobbyMembers(void);
void SteamAPI_ISteamMatchmaking_GetNumLobbyMembers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_GetNumLobbyMembers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_InviteUserToLobby(void);
void SteamAPI_ISteamMatchmaking_InviteUserToLobby(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_InviteUserToLobby"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_JoinLobby(void);
void SteamAPI_ISteamMatchmaking_JoinLobby(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_JoinLobby"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_LeaveLobby(void);
void SteamAPI_ISteamMatchmaking_LeaveLobby(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_LeaveLobby"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_RemoveFavoriteGame(void);
void SteamAPI_ISteamMatchmaking_RemoveFavoriteGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_RemoveFavoriteGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_RequestLobbyData(void);
void SteamAPI_ISteamMatchmaking_RequestLobbyData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_RequestLobbyData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_RequestLobbyList(void);
void SteamAPI_ISteamMatchmaking_RequestLobbyList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_RequestLobbyList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SendLobbyChatMsg(void);
void SteamAPI_ISteamMatchmaking_SendLobbyChatMsg(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SendLobbyChatMsg"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLinkedLobby(void);
void SteamAPI_ISteamMatchmaking_SetLinkedLobby(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLinkedLobby"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLobbyData(void);
void SteamAPI_ISteamMatchmaking_SetLobbyData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLobbyData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLobbyGameServer(void);
void SteamAPI_ISteamMatchmaking_SetLobbyGameServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLobbyGameServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLobbyJoinable(void);
void SteamAPI_ISteamMatchmaking_SetLobbyJoinable(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLobbyJoinable"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLobbyMemberData(void);
void SteamAPI_ISteamMatchmaking_SetLobbyMemberData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLobbyMemberData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLobbyMemberLimit(void);
void SteamAPI_ISteamMatchmaking_SetLobbyMemberLimit(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLobbyMemberLimit"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLobbyOwner(void);
void SteamAPI_ISteamMatchmaking_SetLobbyOwner(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLobbyOwner"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMatchmaking_SetLobbyType(void);
void SteamAPI_ISteamMatchmaking_SetLobbyType(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMatchmaking_SetLobbyType"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_BActivationSuccess(void);
void SteamAPI_ISteamMusicRemote_BActivationSuccess(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_BActivationSuccess"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_BIsCurrentMusicRemote(void);
void SteamAPI_ISteamMusicRemote_BIsCurrentMusicRemote(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_BIsCurrentMusicRemote"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_CurrentEntryDidChange(void);
void SteamAPI_ISteamMusicRemote_CurrentEntryDidChange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_CurrentEntryDidChange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_CurrentEntryIsAvailable(void);
void SteamAPI_ISteamMusicRemote_CurrentEntryIsAvailable(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_CurrentEntryIsAvailable"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_CurrentEntryWillChange(void);
void SteamAPI_ISteamMusicRemote_CurrentEntryWillChange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_CurrentEntryWillChange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_DeregisterSteamMusicRemote(void);
void SteamAPI_ISteamMusicRemote_DeregisterSteamMusicRemote(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_DeregisterSteamMusicRemote"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_EnableLooped(void);
void SteamAPI_ISteamMusicRemote_EnableLooped(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_EnableLooped"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_EnablePlayNext(void);
void SteamAPI_ISteamMusicRemote_EnablePlayNext(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_EnablePlayNext"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_EnablePlayPrevious(void);
void SteamAPI_ISteamMusicRemote_EnablePlayPrevious(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_EnablePlayPrevious"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_EnablePlaylists(void);
void SteamAPI_ISteamMusicRemote_EnablePlaylists(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_EnablePlaylists"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_EnableQueue(void);
void SteamAPI_ISteamMusicRemote_EnableQueue(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_EnableQueue"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_EnableShuffled(void);
void SteamAPI_ISteamMusicRemote_EnableShuffled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_EnableShuffled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_PlaylistDidChange(void);
void SteamAPI_ISteamMusicRemote_PlaylistDidChange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_PlaylistDidChange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_PlaylistWillChange(void);
void SteamAPI_ISteamMusicRemote_PlaylistWillChange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_PlaylistWillChange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_QueueDidChange(void);
void SteamAPI_ISteamMusicRemote_QueueDidChange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_QueueDidChange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_QueueWillChange(void);
void SteamAPI_ISteamMusicRemote_QueueWillChange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_QueueWillChange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_RegisterSteamMusicRemote(void);
void SteamAPI_ISteamMusicRemote_RegisterSteamMusicRemote(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_RegisterSteamMusicRemote"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_ResetPlaylistEntries(void);
void SteamAPI_ISteamMusicRemote_ResetPlaylistEntries(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_ResetPlaylistEntries"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_ResetQueueEntries(void);
void SteamAPI_ISteamMusicRemote_ResetQueueEntries(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_ResetQueueEntries"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_SetCurrentPlaylistEntry(void);
void SteamAPI_ISteamMusicRemote_SetCurrentPlaylistEntry(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_SetCurrentPlaylistEntry"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_SetCurrentQueueEntry(void);
void SteamAPI_ISteamMusicRemote_SetCurrentQueueEntry(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_SetCurrentQueueEntry"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_SetDisplayName(void);
void SteamAPI_ISteamMusicRemote_SetDisplayName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_SetDisplayName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_SetPNGIcon_64x64(void);
void SteamAPI_ISteamMusicRemote_SetPNGIcon_64x64(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_SetPNGIcon_64x64"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_SetPlaylistEntry(void);
void SteamAPI_ISteamMusicRemote_SetPlaylistEntry(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_SetPlaylistEntry"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_SetQueueEntry(void);
void SteamAPI_ISteamMusicRemote_SetQueueEntry(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_SetQueueEntry"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_UpdateCurrentEntryCoverArt(void);
void SteamAPI_ISteamMusicRemote_UpdateCurrentEntryCoverArt(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_UpdateCurrentEntryCoverArt"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds(void);
void SteamAPI_ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_UpdateCurrentEntryText(void);
void SteamAPI_ISteamMusicRemote_UpdateCurrentEntryText(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_UpdateCurrentEntryText"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_UpdateLooped(void);
void SteamAPI_ISteamMusicRemote_UpdateLooped(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_UpdateLooped"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_UpdatePlaybackStatus(void);
void SteamAPI_ISteamMusicRemote_UpdatePlaybackStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_UpdatePlaybackStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_UpdateShuffled(void);
void SteamAPI_ISteamMusicRemote_UpdateShuffled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_UpdateShuffled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusicRemote_UpdateVolume(void);
void SteamAPI_ISteamMusicRemote_UpdateVolume(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusicRemote_UpdateVolume"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_BIsEnabled(void);
void SteamAPI_ISteamMusic_BIsEnabled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_BIsEnabled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_BIsPlaying(void);
void SteamAPI_ISteamMusic_BIsPlaying(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_BIsPlaying"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_GetPlaybackStatus(void);
void SteamAPI_ISteamMusic_GetPlaybackStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_GetPlaybackStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_GetVolume(void);
void SteamAPI_ISteamMusic_GetVolume(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_GetVolume"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_Pause(void);
void SteamAPI_ISteamMusic_Pause(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_Pause"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_Play(void);
void SteamAPI_ISteamMusic_Play(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_Play"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_PlayNext(void);
void SteamAPI_ISteamMusic_PlayNext(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_PlayNext"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_PlayPrevious(void);
void SteamAPI_ISteamMusic_PlayPrevious(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_PlayPrevious"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamMusic_SetVolume(void);
void SteamAPI_ISteamMusic_SetVolume(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamMusic_SetVolume"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingFakeUDPPort_DestroyFakeUDPPort(void);
void SteamAPI_ISteamNetworkingFakeUDPPort_DestroyFakeUDPPort(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingFakeUDPPort_DestroyFakeUDPPort"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingFakeUDPPort_ReceiveMessages(void);
void SteamAPI_ISteamNetworkingFakeUDPPort_ReceiveMessages(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingFakeUDPPort_ReceiveMessages"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingFakeUDPPort_ScheduleCleanup(void);
void SteamAPI_ISteamNetworkingFakeUDPPort_ScheduleCleanup(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingFakeUDPPort_ScheduleCleanup"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingFakeUDPPort_SendMessageToFakeIP(void);
void SteamAPI_ISteamNetworkingFakeUDPPort_SendMessageToFakeIP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingFakeUDPPort_SendMessageToFakeIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingMessages_AcceptSessionWithUser(void);
void SteamAPI_ISteamNetworkingMessages_AcceptSessionWithUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingMessages_AcceptSessionWithUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingMessages_CloseChannelWithUser(void);
void SteamAPI_ISteamNetworkingMessages_CloseChannelWithUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingMessages_CloseChannelWithUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingMessages_CloseSessionWithUser(void);
void SteamAPI_ISteamNetworkingMessages_CloseSessionWithUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingMessages_CloseSessionWithUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingMessages_GetSessionConnectionInfo(void);
void SteamAPI_ISteamNetworkingMessages_GetSessionConnectionInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingMessages_GetSessionConnectionInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingMessages_ReceiveMessagesOnChannel(void);
void SteamAPI_ISteamNetworkingMessages_ReceiveMessagesOnChannel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingMessages_ReceiveMessagesOnChannel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingMessages_SendMessageToUser(void);
void SteamAPI_ISteamNetworkingMessages_SendMessageToUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingMessages_SendMessageToUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_AcceptConnection(void);
void SteamAPI_ISteamNetworkingSockets_AcceptConnection(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_AcceptConnection"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_BeginAsyncRequestFakeIP(void);
void SteamAPI_ISteamNetworkingSockets_BeginAsyncRequestFakeIP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_BeginAsyncRequestFakeIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CloseConnection(void);
void SteamAPI_ISteamNetworkingSockets_CloseConnection(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CloseConnection"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CloseListenSocket(void);
void SteamAPI_ISteamNetworkingSockets_CloseListenSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CloseListenSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ConfigureConnectionLanes(void);
void SteamAPI_ISteamNetworkingSockets_ConfigureConnectionLanes(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ConfigureConnectionLanes"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ConnectByIPAddress(void);
void SteamAPI_ISteamNetworkingSockets_ConnectByIPAddress(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ConnectByIPAddress"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ConnectP2P(void);
void SteamAPI_ISteamNetworkingSockets_ConnectP2P(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ConnectP2P"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ConnectP2PCustomSignaling(void);
void SteamAPI_ISteamNetworkingSockets_ConnectP2PCustomSignaling(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ConnectP2PCustomSignaling"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ConnectToHostedDedicatedServer(void);
void SteamAPI_ISteamNetworkingSockets_ConnectToHostedDedicatedServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ConnectToHostedDedicatedServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CreateFakeUDPPort(void);
void SteamAPI_ISteamNetworkingSockets_CreateFakeUDPPort(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CreateFakeUDPPort"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CreateHostedDedicatedServerListenSocket(void);
void SteamAPI_ISteamNetworkingSockets_CreateHostedDedicatedServerListenSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CreateHostedDedicatedServerListenSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CreateListenSocketIP(void);
void SteamAPI_ISteamNetworkingSockets_CreateListenSocketIP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CreateListenSocketIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2P(void);
void SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2P(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2P"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2PFakeIP(void);
void SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2PFakeIP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2PFakeIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CreatePollGroup(void);
void SteamAPI_ISteamNetworkingSockets_CreatePollGroup(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CreatePollGroup"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_CreateSocketPair(void);
void SteamAPI_ISteamNetworkingSockets_CreateSocketPair(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_CreateSocketPair"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_DestroyPollGroup(void);
void SteamAPI_ISteamNetworkingSockets_DestroyPollGroup(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_DestroyPollGroup"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_FindRelayAuthTicketForServer(void);
void SteamAPI_ISteamNetworkingSockets_FindRelayAuthTicketForServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_FindRelayAuthTicketForServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_FlushMessagesOnConnection(void);
void SteamAPI_ISteamNetworkingSockets_FlushMessagesOnConnection(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_FlushMessagesOnConnection"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetAuthenticationStatus(void);
void SteamAPI_ISteamNetworkingSockets_GetAuthenticationStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetAuthenticationStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetCertificateRequest(void);
void SteamAPI_ISteamNetworkingSockets_GetCertificateRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetCertificateRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetConnectionInfo(void);
void SteamAPI_ISteamNetworkingSockets_GetConnectionInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetConnectionInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetConnectionName(void);
void SteamAPI_ISteamNetworkingSockets_GetConnectionName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetConnectionName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetConnectionRealTimeStatus(void);
void SteamAPI_ISteamNetworkingSockets_GetConnectionRealTimeStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetConnectionRealTimeStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetConnectionUserData(void);
void SteamAPI_ISteamNetworkingSockets_GetConnectionUserData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetConnectionUserData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetDetailedConnectionStatus(void);
void SteamAPI_ISteamNetworkingSockets_GetDetailedConnectionStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetDetailedConnectionStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetFakeIP(void);
void SteamAPI_ISteamNetworkingSockets_GetFakeIP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetFakeIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetGameCoordinatorServerLogin(void);
void SteamAPI_ISteamNetworkingSockets_GetGameCoordinatorServerLogin(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetGameCoordinatorServerLogin"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerAddress(void);
void SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerAddress(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerAddress"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPOPID(void);
void SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPOPID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPOPID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPort(void);
void SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPort(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPort"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetIdentity(void);
void SteamAPI_ISteamNetworkingSockets_GetIdentity(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetIdentity"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetListenSocketAddress(void);
void SteamAPI_ISteamNetworkingSockets_GetListenSocketAddress(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetListenSocketAddress"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_GetRemoteFakeIPForConnection(void);
void SteamAPI_ISteamNetworkingSockets_GetRemoteFakeIPForConnection(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_GetRemoteFakeIPForConnection"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_InitAuthentication(void);
void SteamAPI_ISteamNetworkingSockets_InitAuthentication(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_InitAuthentication"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnConnection(void);
void SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnConnection(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnConnection"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnPollGroup(void);
void SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnPollGroup(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnPollGroup"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ReceivedP2PCustomSignal(void);
void SteamAPI_ISteamNetworkingSockets_ReceivedP2PCustomSignal(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ReceivedP2PCustomSignal"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ReceivedRelayAuthTicket(void);
void SteamAPI_ISteamNetworkingSockets_ReceivedRelayAuthTicket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ReceivedRelayAuthTicket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_ResetIdentity(void);
void SteamAPI_ISteamNetworkingSockets_ResetIdentity(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_ResetIdentity"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_RunCallbacks(void);
void SteamAPI_ISteamNetworkingSockets_RunCallbacks(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_RunCallbacks"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_SendMessageToConnection(void);
void SteamAPI_ISteamNetworkingSockets_SendMessageToConnection(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_SendMessageToConnection"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_SendMessages(void);
void SteamAPI_ISteamNetworkingSockets_SendMessages(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_SendMessages"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_SetCertificate(void);
void SteamAPI_ISteamNetworkingSockets_SetCertificate(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_SetCertificate"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_SetConnectionName(void);
void SteamAPI_ISteamNetworkingSockets_SetConnectionName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_SetConnectionName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_SetConnectionPollGroup(void);
void SteamAPI_ISteamNetworkingSockets_SetConnectionPollGroup(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_SetConnectionPollGroup"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingSockets_SetConnectionUserData(void);
void SteamAPI_ISteamNetworkingSockets_SetConnectionUserData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingSockets_SetConnectionUserData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_AllocateMessage(void);
void SteamAPI_ISteamNetworkingUtils_AllocateMessage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_AllocateMessage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_CheckPingDataUpToDate(void);
void SteamAPI_ISteamNetworkingUtils_CheckPingDataUpToDate(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_CheckPingDataUpToDate"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_ConvertPingLocationToString(void);
void SteamAPI_ISteamNetworkingUtils_ConvertPingLocationToString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_ConvertPingLocationToString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_EstimatePingTimeBetweenTwoLocations(void);
void SteamAPI_ISteamNetworkingUtils_EstimatePingTimeBetweenTwoLocations(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_EstimatePingTimeBetweenTwoLocations"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_EstimatePingTimeFromLocalHost(void);
void SteamAPI_ISteamNetworkingUtils_EstimatePingTimeFromLocalHost(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_EstimatePingTimeFromLocalHost"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetConfigValue(void);
void SteamAPI_ISteamNetworkingUtils_GetConfigValue(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetConfigValue"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetConfigValueInfo(void);
void SteamAPI_ISteamNetworkingUtils_GetConfigValueInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetConfigValueInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetDirectPingToPOP(void);
void SteamAPI_ISteamNetworkingUtils_GetDirectPingToPOP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetDirectPingToPOP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetIPv4FakeIPType(void);
void SteamAPI_ISteamNetworkingUtils_GetIPv4FakeIPType(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetIPv4FakeIPType"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetLocalPingLocation(void);
void SteamAPI_ISteamNetworkingUtils_GetLocalPingLocation(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetLocalPingLocation"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetLocalTimestamp(void);
void SteamAPI_ISteamNetworkingUtils_GetLocalTimestamp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetLocalTimestamp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetPOPCount(void);
void SteamAPI_ISteamNetworkingUtils_GetPOPCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetPOPCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetPOPList(void);
void SteamAPI_ISteamNetworkingUtils_GetPOPList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetPOPList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetPingToDataCenter(void);
void SteamAPI_ISteamNetworkingUtils_GetPingToDataCenter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetPingToDataCenter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetRealIdentityForFakeIP(void);
void SteamAPI_ISteamNetworkingUtils_GetRealIdentityForFakeIP(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetRealIdentityForFakeIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_GetRelayNetworkStatus(void);
void SteamAPI_ISteamNetworkingUtils_GetRelayNetworkStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_GetRelayNetworkStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_InitRelayNetworkAccess(void);
void SteamAPI_ISteamNetworkingUtils_InitRelayNetworkAccess(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_InitRelayNetworkAccess"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_IsFakeIPv4(void);
void SteamAPI_ISteamNetworkingUtils_IsFakeIPv4(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_IsFakeIPv4"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_IterateGenericEditableConfigValues(void);
void SteamAPI_ISteamNetworkingUtils_IterateGenericEditableConfigValues(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_IterateGenericEditableConfigValues"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_ParsePingLocationString(void);
void SteamAPI_ISteamNetworkingUtils_ParsePingLocationString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_ParsePingLocationString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetConfigValue(void);
void SteamAPI_ISteamNetworkingUtils_SetConfigValue(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetConfigValue"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetConfigValueStruct(void);
void SteamAPI_ISteamNetworkingUtils_SetConfigValueStruct(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetConfigValueStruct"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueFloat(void);
void SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueInt32(void);
void SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueString(void);
void SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetDebugOutputFunction(void);
void SteamAPI_ISteamNetworkingUtils_SetDebugOutputFunction(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetDebugOutputFunction"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_FakeIPResult(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_FakeIPResult(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_FakeIPResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionFailed(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionFailed(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionFailed"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionRequest(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetAuthenticationStatusChanged(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetAuthenticationStatusChanged(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetAuthenticationStatusChanged"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetConnectionStatusChanged(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetConnectionStatusChanged(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetConnectionStatusChanged"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamRelayNetworkStatusChanged(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamRelayNetworkStatusChanged(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamRelayNetworkStatusChanged"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueFloat(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueInt32(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValuePtr(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValuePtr(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValuePtr"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueString(void);
void SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_GetFakeIPType(void);
void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_GetFakeIPType(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_GetFakeIPType"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ParseString(void);
void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ParseString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ParseString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ToString(void);
void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ToString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ToString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ParseString(void);
void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ParseString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ParseString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ToString(void);
void SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ToString(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ToString"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_AcceptP2PSessionWithUser(void);
void SteamAPI_ISteamNetworking_AcceptP2PSessionWithUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_AcceptP2PSessionWithUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_AllowP2PPacketRelay(void);
void SteamAPI_ISteamNetworking_AllowP2PPacketRelay(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_AllowP2PPacketRelay"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_CloseP2PChannelWithUser(void);
void SteamAPI_ISteamNetworking_CloseP2PChannelWithUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_CloseP2PChannelWithUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_CloseP2PSessionWithUser(void);
void SteamAPI_ISteamNetworking_CloseP2PSessionWithUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_CloseP2PSessionWithUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_CreateConnectionSocket(void);
void SteamAPI_ISteamNetworking_CreateConnectionSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_CreateConnectionSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_CreateListenSocket(void);
void SteamAPI_ISteamNetworking_CreateListenSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_CreateListenSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_CreateP2PConnectionSocket(void);
void SteamAPI_ISteamNetworking_CreateP2PConnectionSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_CreateP2PConnectionSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_DestroyListenSocket(void);
void SteamAPI_ISteamNetworking_DestroyListenSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_DestroyListenSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_DestroySocket(void);
void SteamAPI_ISteamNetworking_DestroySocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_DestroySocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_GetListenSocketInfo(void);
void SteamAPI_ISteamNetworking_GetListenSocketInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_GetListenSocketInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_GetMaxPacketSize(void);
void SteamAPI_ISteamNetworking_GetMaxPacketSize(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_GetMaxPacketSize"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_GetP2PSessionState(void);
void SteamAPI_ISteamNetworking_GetP2PSessionState(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_GetP2PSessionState"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_GetSocketConnectionType(void);
void SteamAPI_ISteamNetworking_GetSocketConnectionType(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_GetSocketConnectionType"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_GetSocketInfo(void);
void SteamAPI_ISteamNetworking_GetSocketInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_GetSocketInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_IsDataAvailable(void);
void SteamAPI_ISteamNetworking_IsDataAvailable(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_IsDataAvailable"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_IsDataAvailableOnSocket(void);
void SteamAPI_ISteamNetworking_IsDataAvailableOnSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_IsDataAvailableOnSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_IsP2PPacketAvailable(void);
void SteamAPI_ISteamNetworking_IsP2PPacketAvailable(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_IsP2PPacketAvailable"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_ReadP2PPacket(void);
void SteamAPI_ISteamNetworking_ReadP2PPacket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_ReadP2PPacket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_RetrieveData(void);
void SteamAPI_ISteamNetworking_RetrieveData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_RetrieveData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_RetrieveDataFromSocket(void);
void SteamAPI_ISteamNetworking_RetrieveDataFromSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_RetrieveDataFromSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_SendDataOnSocket(void);
void SteamAPI_ISteamNetworking_SendDataOnSocket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_SendDataOnSocket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamNetworking_SendP2PPacket(void);
void SteamAPI_ISteamNetworking_SendP2PPacket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamNetworking_SendP2PPacket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParentalSettings_BIsAppBlocked(void);
void SteamAPI_ISteamParentalSettings_BIsAppBlocked(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParentalSettings_BIsAppBlocked"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParentalSettings_BIsAppInBlockList(void);
void SteamAPI_ISteamParentalSettings_BIsAppInBlockList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParentalSettings_BIsAppInBlockList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParentalSettings_BIsFeatureBlocked(void);
void SteamAPI_ISteamParentalSettings_BIsFeatureBlocked(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParentalSettings_BIsFeatureBlocked"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParentalSettings_BIsFeatureInBlockList(void);
void SteamAPI_ISteamParentalSettings_BIsFeatureInBlockList(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParentalSettings_BIsFeatureInBlockList"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParentalSettings_BIsParentalLockEnabled(void);
void SteamAPI_ISteamParentalSettings_BIsParentalLockEnabled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParentalSettings_BIsParentalLockEnabled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParentalSettings_BIsParentalLockLocked(void);
void SteamAPI_ISteamParentalSettings_BIsParentalLockLocked(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParentalSettings_BIsParentalLockLocked"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_CancelReservation(void);
void SteamAPI_ISteamParties_CancelReservation(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_CancelReservation"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_ChangeNumOpenSlots(void);
void SteamAPI_ISteamParties_ChangeNumOpenSlots(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_ChangeNumOpenSlots"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_CreateBeacon(void);
void SteamAPI_ISteamParties_CreateBeacon(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_CreateBeacon"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_DestroyBeacon(void);
void SteamAPI_ISteamParties_DestroyBeacon(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_DestroyBeacon"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_GetAvailableBeaconLocations(void);
void SteamAPI_ISteamParties_GetAvailableBeaconLocations(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_GetAvailableBeaconLocations"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_GetBeaconByIndex(void);
void SteamAPI_ISteamParties_GetBeaconByIndex(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_GetBeaconByIndex"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_GetBeaconDetails(void);
void SteamAPI_ISteamParties_GetBeaconDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_GetBeaconDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_GetBeaconLocationData(void);
void SteamAPI_ISteamParties_GetBeaconLocationData(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_GetBeaconLocationData"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_GetNumActiveBeacons(void);
void SteamAPI_ISteamParties_GetNumActiveBeacons(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_GetNumActiveBeacons"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_GetNumAvailableBeaconLocations(void);
void SteamAPI_ISteamParties_GetNumAvailableBeaconLocations(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_GetNumAvailableBeaconLocations"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_JoinParty(void);
void SteamAPI_ISteamParties_JoinParty(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_JoinParty"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamParties_OnReservationCompleted(void);
void SteamAPI_ISteamParties_OnReservationCompleted(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamParties_OnReservationCompleted"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemotePlay_BGetSessionClientResolution(void);
void SteamAPI_ISteamRemotePlay_BGetSessionClientResolution(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemotePlay_BGetSessionClientResolution"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemotePlay_BSendRemotePlayTogetherInvite(void);
void SteamAPI_ISteamRemotePlay_BSendRemotePlayTogetherInvite(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemotePlay_BSendRemotePlayTogetherInvite"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemotePlay_GetSessionClientFormFactor(void);
void SteamAPI_ISteamRemotePlay_GetSessionClientFormFactor(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemotePlay_GetSessionClientFormFactor"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemotePlay_GetSessionClientName(void);
void SteamAPI_ISteamRemotePlay_GetSessionClientName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemotePlay_GetSessionClientName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemotePlay_GetSessionCount(void);
void SteamAPI_ISteamRemotePlay_GetSessionCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemotePlay_GetSessionCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemotePlay_GetSessionID(void);
void SteamAPI_ISteamRemotePlay_GetSessionID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemotePlay_GetSessionID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemotePlay_GetSessionSteamID(void);
void SteamAPI_ISteamRemotePlay_GetSessionSteamID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemotePlay_GetSessionSteamID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_BeginFileWriteBatch(void);
void SteamAPI_ISteamRemoteStorage_BeginFileWriteBatch(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_BeginFileWriteBatch"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_CommitPublishedFileUpdate(void);
void SteamAPI_ISteamRemoteStorage_CommitPublishedFileUpdate(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_CommitPublishedFileUpdate"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_CreatePublishedFileUpdateRequest(void);
void SteamAPI_ISteamRemoteStorage_CreatePublishedFileUpdateRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_CreatePublishedFileUpdateRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_DeletePublishedFile(void);
void SteamAPI_ISteamRemoteStorage_DeletePublishedFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_DeletePublishedFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_EndFileWriteBatch(void);
void SteamAPI_ISteamRemoteStorage_EndFileWriteBatch(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_EndFileWriteBatch"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_EnumeratePublishedFilesByUserAction(void);
void SteamAPI_ISteamRemoteStorage_EnumeratePublishedFilesByUserAction(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_EnumeratePublishedFilesByUserAction"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_EnumeratePublishedWorkshopFiles(void);
void SteamAPI_ISteamRemoteStorage_EnumeratePublishedWorkshopFiles(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_EnumeratePublishedWorkshopFiles"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_EnumerateUserPublishedFiles(void);
void SteamAPI_ISteamRemoteStorage_EnumerateUserPublishedFiles(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_EnumerateUserPublishedFiles"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_EnumerateUserSharedWorkshopFiles(void);
void SteamAPI_ISteamRemoteStorage_EnumerateUserSharedWorkshopFiles(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_EnumerateUserSharedWorkshopFiles"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_EnumerateUserSubscribedFiles(void);
void SteamAPI_ISteamRemoteStorage_EnumerateUserSubscribedFiles(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_EnumerateUserSubscribedFiles"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileDelete(void);
void SteamAPI_ISteamRemoteStorage_FileDelete(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileDelete"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileExists(void);
void SteamAPI_ISteamRemoteStorage_FileExists(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileExists"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileForget(void);
void SteamAPI_ISteamRemoteStorage_FileForget(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileForget"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FilePersisted(void);
void SteamAPI_ISteamRemoteStorage_FilePersisted(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FilePersisted"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileRead(void);
void SteamAPI_ISteamRemoteStorage_FileRead(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileRead"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileReadAsync(void);
void SteamAPI_ISteamRemoteStorage_FileReadAsync(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileReadAsync"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileReadAsyncComplete(void);
void SteamAPI_ISteamRemoteStorage_FileReadAsyncComplete(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileReadAsyncComplete"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileShare(void);
void SteamAPI_ISteamRemoteStorage_FileShare(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileShare"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileWrite(void);
void SteamAPI_ISteamRemoteStorage_FileWrite(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileWrite"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileWriteAsync(void);
void SteamAPI_ISteamRemoteStorage_FileWriteAsync(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileWriteAsync"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileWriteStreamCancel(void);
void SteamAPI_ISteamRemoteStorage_FileWriteStreamCancel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileWriteStreamCancel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileWriteStreamClose(void);
void SteamAPI_ISteamRemoteStorage_FileWriteStreamClose(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileWriteStreamClose"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileWriteStreamOpen(void);
void SteamAPI_ISteamRemoteStorage_FileWriteStreamOpen(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileWriteStreamOpen"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_FileWriteStreamWriteChunk(void);
void SteamAPI_ISteamRemoteStorage_FileWriteStreamWriteChunk(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_FileWriteStreamWriteChunk"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetCachedUGCCount(void);
void SteamAPI_ISteamRemoteStorage_GetCachedUGCCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetCachedUGCCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetCachedUGCHandle(void);
void SteamAPI_ISteamRemoteStorage_GetCachedUGCHandle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetCachedUGCHandle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetFileCount(void);
void SteamAPI_ISteamRemoteStorage_GetFileCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetFileCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetFileNameAndSize(void);
void SteamAPI_ISteamRemoteStorage_GetFileNameAndSize(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetFileNameAndSize"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetFileSize(void);
void SteamAPI_ISteamRemoteStorage_GetFileSize(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetFileSize"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetFileTimestamp(void);
void SteamAPI_ISteamRemoteStorage_GetFileTimestamp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetFileTimestamp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetLocalFileChange(void);
void SteamAPI_ISteamRemoteStorage_GetLocalFileChange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetLocalFileChange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetLocalFileChangeCount(void);
void SteamAPI_ISteamRemoteStorage_GetLocalFileChangeCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetLocalFileChangeCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetPublishedFileDetails(void);
void SteamAPI_ISteamRemoteStorage_GetPublishedFileDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetPublishedFileDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetPublishedItemVoteDetails(void);
void SteamAPI_ISteamRemoteStorage_GetPublishedItemVoteDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetPublishedItemVoteDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetQuota(void);
void SteamAPI_ISteamRemoteStorage_GetQuota(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetQuota"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetSyncPlatforms(void);
void SteamAPI_ISteamRemoteStorage_GetSyncPlatforms(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetSyncPlatforms"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetUGCDetails(void);
void SteamAPI_ISteamRemoteStorage_GetUGCDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetUGCDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetUGCDownloadProgress(void);
void SteamAPI_ISteamRemoteStorage_GetUGCDownloadProgress(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetUGCDownloadProgress"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_GetUserPublishedItemVoteDetails(void);
void SteamAPI_ISteamRemoteStorage_GetUserPublishedItemVoteDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_GetUserPublishedItemVoteDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_IsCloudEnabledForAccount(void);
void SteamAPI_ISteamRemoteStorage_IsCloudEnabledForAccount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_IsCloudEnabledForAccount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_IsCloudEnabledForApp(void);
void SteamAPI_ISteamRemoteStorage_IsCloudEnabledForApp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_IsCloudEnabledForApp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_PublishVideo(void);
void SteamAPI_ISteamRemoteStorage_PublishVideo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_PublishVideo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_PublishWorkshopFile(void);
void SteamAPI_ISteamRemoteStorage_PublishWorkshopFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_PublishWorkshopFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_SetCloudEnabledForApp(void);
void SteamAPI_ISteamRemoteStorage_SetCloudEnabledForApp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_SetCloudEnabledForApp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_SetSyncPlatforms(void);
void SteamAPI_ISteamRemoteStorage_SetSyncPlatforms(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_SetSyncPlatforms"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_SetUserPublishedFileAction(void);
void SteamAPI_ISteamRemoteStorage_SetUserPublishedFileAction(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_SetUserPublishedFileAction"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_SubscribePublishedFile(void);
void SteamAPI_ISteamRemoteStorage_SubscribePublishedFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_SubscribePublishedFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UGCDownload(void);
void SteamAPI_ISteamRemoteStorage_UGCDownload(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UGCDownload"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UGCDownloadToLocation(void);
void SteamAPI_ISteamRemoteStorage_UGCDownloadToLocation(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UGCDownloadToLocation"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UGCRead(void);
void SteamAPI_ISteamRemoteStorage_UGCRead(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UGCRead"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UnsubscribePublishedFile(void);
void SteamAPI_ISteamRemoteStorage_UnsubscribePublishedFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UnsubscribePublishedFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileDescription(void);
void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileDescription(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdatePublishedFileDescription"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileFile(void);
void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdatePublishedFileFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdatePublishedFilePreviewFile(void);
void SteamAPI_ISteamRemoteStorage_UpdatePublishedFilePreviewFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdatePublishedFilePreviewFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileSetChangeDescription(void);
void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileSetChangeDescription(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdatePublishedFileSetChangeDescription"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTags(void);
void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTitle(void);
void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTitle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdatePublishedFileTitle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileVisibility(void);
void SteamAPI_ISteamRemoteStorage_UpdatePublishedFileVisibility(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdatePublishedFileVisibility"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamRemoteStorage_UpdateUserPublishedItemVote(void);
void SteamAPI_ISteamRemoteStorage_UpdateUserPublishedItemVote(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamRemoteStorage_UpdateUserPublishedItemVote"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_AddScreenshotToLibrary(void);
void SteamAPI_ISteamScreenshots_AddScreenshotToLibrary(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_AddScreenshotToLibrary"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_AddVRScreenshotToLibrary(void);
void SteamAPI_ISteamScreenshots_AddVRScreenshotToLibrary(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_AddVRScreenshotToLibrary"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_HookScreenshots(void);
void SteamAPI_ISteamScreenshots_HookScreenshots(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_HookScreenshots"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_IsScreenshotsHooked(void);
void SteamAPI_ISteamScreenshots_IsScreenshotsHooked(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_IsScreenshotsHooked"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_SetLocation(void);
void SteamAPI_ISteamScreenshots_SetLocation(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_SetLocation"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_TagPublishedFile(void);
void SteamAPI_ISteamScreenshots_TagPublishedFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_TagPublishedFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_TagUser(void);
void SteamAPI_ISteamScreenshots_TagUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_TagUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_TriggerScreenshot(void);
void SteamAPI_ISteamScreenshots_TriggerScreenshot(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_TriggerScreenshot"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamScreenshots_WriteScreenshot(void);
void SteamAPI_ISteamScreenshots_WriteScreenshot(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamScreenshots_WriteScreenshot"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddAppDependency(void);
void SteamAPI_ISteamUGC_AddAppDependency(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddAppDependency"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddDependency(void);
void SteamAPI_ISteamUGC_AddDependency(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddDependency"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddExcludedTag(void);
void SteamAPI_ISteamUGC_AddExcludedTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddExcludedTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddItemKeyValueTag(void);
void SteamAPI_ISteamUGC_AddItemKeyValueTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddItemKeyValueTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddItemPreviewFile(void);
void SteamAPI_ISteamUGC_AddItemPreviewFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddItemPreviewFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddItemPreviewVideo(void);
void SteamAPI_ISteamUGC_AddItemPreviewVideo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddItemPreviewVideo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddItemToFavorites(void);
void SteamAPI_ISteamUGC_AddItemToFavorites(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddItemToFavorites"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddRequiredKeyValueTag(void);
void SteamAPI_ISteamUGC_AddRequiredKeyValueTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddRequiredKeyValueTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddRequiredTag(void);
void SteamAPI_ISteamUGC_AddRequiredTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddRequiredTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_AddRequiredTagGroup(void);
void SteamAPI_ISteamUGC_AddRequiredTagGroup(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_AddRequiredTagGroup"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_BInitWorkshopForGameServer(void);
void SteamAPI_ISteamUGC_BInitWorkshopForGameServer(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_BInitWorkshopForGameServer"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_CreateItem(void);
void SteamAPI_ISteamUGC_CreateItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_CreateItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_CreateQueryAllUGCRequestCursor(void);
void SteamAPI_ISteamUGC_CreateQueryAllUGCRequestCursor(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_CreateQueryAllUGCRequestCursor"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_CreateQueryAllUGCRequestPage(void);
void SteamAPI_ISteamUGC_CreateQueryAllUGCRequestPage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_CreateQueryAllUGCRequestPage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_CreateQueryUGCDetailsRequest(void);
void SteamAPI_ISteamUGC_CreateQueryUGCDetailsRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_CreateQueryUGCDetailsRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_CreateQueryUserUGCRequest(void);
void SteamAPI_ISteamUGC_CreateQueryUserUGCRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_CreateQueryUserUGCRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_DeleteItem(void);
void SteamAPI_ISteamUGC_DeleteItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_DeleteItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_DownloadItem(void);
void SteamAPI_ISteamUGC_DownloadItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_DownloadItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetAppDependencies(void);
void SteamAPI_ISteamUGC_GetAppDependencies(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetAppDependencies"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetItemDownloadInfo(void);
void SteamAPI_ISteamUGC_GetItemDownloadInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetItemDownloadInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetItemInstallInfo(void);
void SteamAPI_ISteamUGC_GetItemInstallInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetItemInstallInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetItemState(void);
void SteamAPI_ISteamUGC_GetItemState(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetItemState"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetItemUpdateProgress(void);
void SteamAPI_ISteamUGC_GetItemUpdateProgress(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetItemUpdateProgress"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetNumSubscribedItems(void);
void SteamAPI_ISteamUGC_GetNumSubscribedItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetNumSubscribedItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryFirstUGCKeyValueTag(void);
void SteamAPI_ISteamUGC_GetQueryFirstUGCKeyValueTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryFirstUGCKeyValueTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCAdditionalPreview(void);
void SteamAPI_ISteamUGC_GetQueryUGCAdditionalPreview(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCAdditionalPreview"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCChildren(void);
void SteamAPI_ISteamUGC_GetQueryUGCChildren(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCChildren"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCKeyValueTag(void);
void SteamAPI_ISteamUGC_GetQueryUGCKeyValueTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCKeyValueTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCMetadata(void);
void SteamAPI_ISteamUGC_GetQueryUGCMetadata(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCMetadata"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCNumAdditionalPreviews(void);
void SteamAPI_ISteamUGC_GetQueryUGCNumAdditionalPreviews(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCNumAdditionalPreviews"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCNumKeyValueTags(void);
void SteamAPI_ISteamUGC_GetQueryUGCNumKeyValueTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCNumKeyValueTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCNumTags(void);
void SteamAPI_ISteamUGC_GetQueryUGCNumTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCNumTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCPreviewURL(void);
void SteamAPI_ISteamUGC_GetQueryUGCPreviewURL(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCPreviewURL"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCResult(void);
void SteamAPI_ISteamUGC_GetQueryUGCResult(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCStatistic(void);
void SteamAPI_ISteamUGC_GetQueryUGCStatistic(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCStatistic"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCTag(void);
void SteamAPI_ISteamUGC_GetQueryUGCTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetQueryUGCTagDisplayName(void);
void SteamAPI_ISteamUGC_GetQueryUGCTagDisplayName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetQueryUGCTagDisplayName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetSubscribedItems(void);
void SteamAPI_ISteamUGC_GetSubscribedItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetSubscribedItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetUserItemVote(void);
void SteamAPI_ISteamUGC_GetUserItemVote(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetUserItemVote"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_GetWorkshopEULAStatus(void);
void SteamAPI_ISteamUGC_GetWorkshopEULAStatus(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_GetWorkshopEULAStatus"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_ReleaseQueryUGCRequest(void);
void SteamAPI_ISteamUGC_ReleaseQueryUGCRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_ReleaseQueryUGCRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_RemoveAllItemKeyValueTags(void);
void SteamAPI_ISteamUGC_RemoveAllItemKeyValueTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_RemoveAllItemKeyValueTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_RemoveAppDependency(void);
void SteamAPI_ISteamUGC_RemoveAppDependency(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_RemoveAppDependency"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_RemoveDependency(void);
void SteamAPI_ISteamUGC_RemoveDependency(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_RemoveDependency"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_RemoveItemFromFavorites(void);
void SteamAPI_ISteamUGC_RemoveItemFromFavorites(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_RemoveItemFromFavorites"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_RemoveItemKeyValueTags(void);
void SteamAPI_ISteamUGC_RemoveItemKeyValueTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_RemoveItemKeyValueTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_RemoveItemPreview(void);
void SteamAPI_ISteamUGC_RemoveItemPreview(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_RemoveItemPreview"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_RequestUGCDetails(void);
void SteamAPI_ISteamUGC_RequestUGCDetails(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_RequestUGCDetails"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SendQueryUGCRequest(void);
void SteamAPI_ISteamUGC_SendQueryUGCRequest(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SendQueryUGCRequest"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetAllowCachedResponse(void);
void SteamAPI_ISteamUGC_SetAllowCachedResponse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetAllowCachedResponse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetAllowLegacyUpload(void);
void SteamAPI_ISteamUGC_SetAllowLegacyUpload(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetAllowLegacyUpload"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetCloudFileNameFilter(void);
void SteamAPI_ISteamUGC_SetCloudFileNameFilter(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetCloudFileNameFilter"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemContent(void);
void SteamAPI_ISteamUGC_SetItemContent(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemContent"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemDescription(void);
void SteamAPI_ISteamUGC_SetItemDescription(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemDescription"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemMetadata(void);
void SteamAPI_ISteamUGC_SetItemMetadata(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemMetadata"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemPreview(void);
void SteamAPI_ISteamUGC_SetItemPreview(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemPreview"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemTags(void);
void SteamAPI_ISteamUGC_SetItemTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemTitle(void);
void SteamAPI_ISteamUGC_SetItemTitle(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemTitle"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemUpdateLanguage(void);
void SteamAPI_ISteamUGC_SetItemUpdateLanguage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemUpdateLanguage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetItemVisibility(void);
void SteamAPI_ISteamUGC_SetItemVisibility(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetItemVisibility"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetLanguage(void);
void SteamAPI_ISteamUGC_SetLanguage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetLanguage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetMatchAnyTag(void);
void SteamAPI_ISteamUGC_SetMatchAnyTag(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetMatchAnyTag"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetRankedByTrendDays(void);
void SteamAPI_ISteamUGC_SetRankedByTrendDays(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetRankedByTrendDays"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnAdditionalPreviews(void);
void SteamAPI_ISteamUGC_SetReturnAdditionalPreviews(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnAdditionalPreviews"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnChildren(void);
void SteamAPI_ISteamUGC_SetReturnChildren(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnChildren"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnKeyValueTags(void);
void SteamAPI_ISteamUGC_SetReturnKeyValueTags(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnKeyValueTags"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnLongDescription(void);
void SteamAPI_ISteamUGC_SetReturnLongDescription(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnLongDescription"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnMetadata(void);
void SteamAPI_ISteamUGC_SetReturnMetadata(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnMetadata"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnOnlyIDs(void);
void SteamAPI_ISteamUGC_SetReturnOnlyIDs(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnOnlyIDs"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnPlaytimeStats(void);
void SteamAPI_ISteamUGC_SetReturnPlaytimeStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnPlaytimeStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetReturnTotalOnly(void);
void SteamAPI_ISteamUGC_SetReturnTotalOnly(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetReturnTotalOnly"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetSearchText(void);
void SteamAPI_ISteamUGC_SetSearchText(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetSearchText"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetTimeCreatedDateRange(void);
void SteamAPI_ISteamUGC_SetTimeCreatedDateRange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetTimeCreatedDateRange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetTimeUpdatedDateRange(void);
void SteamAPI_ISteamUGC_SetTimeUpdatedDateRange(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetTimeUpdatedDateRange"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SetUserItemVote(void);
void SteamAPI_ISteamUGC_SetUserItemVote(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SetUserItemVote"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_ShowWorkshopEULA(void);
void SteamAPI_ISteamUGC_ShowWorkshopEULA(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_ShowWorkshopEULA"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_StartItemUpdate(void);
void SteamAPI_ISteamUGC_StartItemUpdate(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_StartItemUpdate"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_StartPlaytimeTracking(void);
void SteamAPI_ISteamUGC_StartPlaytimeTracking(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_StartPlaytimeTracking"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_StopPlaytimeTracking(void);
void SteamAPI_ISteamUGC_StopPlaytimeTracking(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_StopPlaytimeTracking"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_StopPlaytimeTrackingForAllItems(void);
void SteamAPI_ISteamUGC_StopPlaytimeTrackingForAllItems(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_StopPlaytimeTrackingForAllItems"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SubmitItemUpdate(void);
void SteamAPI_ISteamUGC_SubmitItemUpdate(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SubmitItemUpdate"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SubscribeItem(void);
void SteamAPI_ISteamUGC_SubscribeItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SubscribeItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_SuspendDownloads(void);
void SteamAPI_ISteamUGC_SuspendDownloads(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_SuspendDownloads"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_UnsubscribeItem(void);
void SteamAPI_ISteamUGC_UnsubscribeItem(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_UnsubscribeItem"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_UpdateItemPreviewFile(void);
void SteamAPI_ISteamUGC_UpdateItemPreviewFile(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_UpdateItemPreviewFile"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUGC_UpdateItemPreviewVideo(void);
void SteamAPI_ISteamUGC_UpdateItemPreviewVideo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUGC_UpdateItemPreviewVideo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_AttachLeaderboardUGC(void);
void SteamAPI_ISteamUserStats_AttachLeaderboardUGC(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_AttachLeaderboardUGC"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_ClearAchievement(void);
void SteamAPI_ISteamUserStats_ClearAchievement(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_ClearAchievement"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_DownloadLeaderboardEntries(void);
void SteamAPI_ISteamUserStats_DownloadLeaderboardEntries(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_DownloadLeaderboardEntries"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_DownloadLeaderboardEntriesForUsers(void);
void SteamAPI_ISteamUserStats_DownloadLeaderboardEntriesForUsers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_DownloadLeaderboardEntriesForUsers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_FindLeaderboard(void);
void SteamAPI_ISteamUserStats_FindLeaderboard(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_FindLeaderboard"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_FindOrCreateLeaderboard(void);
void SteamAPI_ISteamUserStats_FindOrCreateLeaderboard(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_FindOrCreateLeaderboard"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievement(void);
void SteamAPI_ISteamUserStats_GetAchievement(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievement"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievementAchievedPercent(void);
void SteamAPI_ISteamUserStats_GetAchievementAchievedPercent(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievementAchievedPercent"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievementAndUnlockTime(void);
void SteamAPI_ISteamUserStats_GetAchievementAndUnlockTime(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievementAndUnlockTime"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievementDisplayAttribute(void);
void SteamAPI_ISteamUserStats_GetAchievementDisplayAttribute(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievementDisplayAttribute"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievementIcon(void);
void SteamAPI_ISteamUserStats_GetAchievementIcon(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievementIcon"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievementName(void);
void SteamAPI_ISteamUserStats_GetAchievementName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievementName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievementProgressLimitsFloat(void);
void SteamAPI_ISteamUserStats_GetAchievementProgressLimitsFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievementProgressLimitsFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetAchievementProgressLimitsInt32(void);
void SteamAPI_ISteamUserStats_GetAchievementProgressLimitsInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetAchievementProgressLimitsInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetDownloadedLeaderboardEntry(void);
void SteamAPI_ISteamUserStats_GetDownloadedLeaderboardEntry(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetDownloadedLeaderboardEntry"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetGlobalStatDouble(void);
void SteamAPI_ISteamUserStats_GetGlobalStatDouble(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetGlobalStatDouble"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetGlobalStatHistoryDouble(void);
void SteamAPI_ISteamUserStats_GetGlobalStatHistoryDouble(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetGlobalStatHistoryDouble"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetGlobalStatHistoryInt64(void);
void SteamAPI_ISteamUserStats_GetGlobalStatHistoryInt64(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetGlobalStatHistoryInt64"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetGlobalStatInt64(void);
void SteamAPI_ISteamUserStats_GetGlobalStatInt64(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetGlobalStatInt64"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetLeaderboardDisplayType(void);
void SteamAPI_ISteamUserStats_GetLeaderboardDisplayType(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetLeaderboardDisplayType"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetLeaderboardEntryCount(void);
void SteamAPI_ISteamUserStats_GetLeaderboardEntryCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetLeaderboardEntryCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetLeaderboardName(void);
void SteamAPI_ISteamUserStats_GetLeaderboardName(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetLeaderboardName"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetLeaderboardSortMethod(void);
void SteamAPI_ISteamUserStats_GetLeaderboardSortMethod(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetLeaderboardSortMethod"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetMostAchievedAchievementInfo(void);
void SteamAPI_ISteamUserStats_GetMostAchievedAchievementInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetMostAchievedAchievementInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetNextMostAchievedAchievementInfo(void);
void SteamAPI_ISteamUserStats_GetNextMostAchievedAchievementInfo(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetNextMostAchievedAchievementInfo"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetNumAchievements(void);
void SteamAPI_ISteamUserStats_GetNumAchievements(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetNumAchievements"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetNumberOfCurrentPlayers(void);
void SteamAPI_ISteamUserStats_GetNumberOfCurrentPlayers(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetNumberOfCurrentPlayers"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetStatFloat(void);
void SteamAPI_ISteamUserStats_GetStatFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetStatFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetStatInt32(void);
void SteamAPI_ISteamUserStats_GetStatInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetStatInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetUserAchievement(void);
void SteamAPI_ISteamUserStats_GetUserAchievement(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetUserAchievement"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetUserAchievementAndUnlockTime(void);
void SteamAPI_ISteamUserStats_GetUserAchievementAndUnlockTime(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetUserAchievementAndUnlockTime"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetUserStatFloat(void);
void SteamAPI_ISteamUserStats_GetUserStatFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetUserStatFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_GetUserStatInt32(void);
void SteamAPI_ISteamUserStats_GetUserStatInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_GetUserStatInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_IndicateAchievementProgress(void);
void SteamAPI_ISteamUserStats_IndicateAchievementProgress(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_IndicateAchievementProgress"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_RequestCurrentStats(void);
void SteamAPI_ISteamUserStats_RequestCurrentStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_RequestCurrentStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_RequestGlobalAchievementPercentages(void);
void SteamAPI_ISteamUserStats_RequestGlobalAchievementPercentages(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_RequestGlobalAchievementPercentages"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_RequestGlobalStats(void);
void SteamAPI_ISteamUserStats_RequestGlobalStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_RequestGlobalStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_RequestUserStats(void);
void SteamAPI_ISteamUserStats_RequestUserStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_RequestUserStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_ResetAllStats(void);
void SteamAPI_ISteamUserStats_ResetAllStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_ResetAllStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_SetAchievement(void);
void SteamAPI_ISteamUserStats_SetAchievement(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_SetAchievement"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_SetStatFloat(void);
void SteamAPI_ISteamUserStats_SetStatFloat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_SetStatFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_SetStatInt32(void);
void SteamAPI_ISteamUserStats_SetStatInt32(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_SetStatInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_StoreStats(void);
void SteamAPI_ISteamUserStats_StoreStats(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_StoreStats"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_UpdateAvgRateStat(void);
void SteamAPI_ISteamUserStats_UpdateAvgRateStat(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_UpdateAvgRateStat"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUserStats_UploadLeaderboardScore(void);
void SteamAPI_ISteamUserStats_UploadLeaderboardScore(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUserStats_UploadLeaderboardScore"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_AdvertiseGame(void);
void SteamAPI_ISteamUser_AdvertiseGame(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_AdvertiseGame"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BIsBehindNAT(void);
void SteamAPI_ISteamUser_BIsBehindNAT(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BIsBehindNAT"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BIsPhoneIdentifying(void);
void SteamAPI_ISteamUser_BIsPhoneIdentifying(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BIsPhoneIdentifying"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BIsPhoneRequiringVerification(void);
void SteamAPI_ISteamUser_BIsPhoneRequiringVerification(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BIsPhoneRequiringVerification"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BIsPhoneVerified(void);
void SteamAPI_ISteamUser_BIsPhoneVerified(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BIsPhoneVerified"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BIsTwoFactorEnabled(void);
void SteamAPI_ISteamUser_BIsTwoFactorEnabled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BIsTwoFactorEnabled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BLoggedOn(void);
void SteamAPI_ISteamUser_BLoggedOn(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BLoggedOn"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BSetDurationControlOnlineState(void);
void SteamAPI_ISteamUser_BSetDurationControlOnlineState(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BSetDurationControlOnlineState"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_BeginAuthSession(void);
void SteamAPI_ISteamUser_BeginAuthSession(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_BeginAuthSession"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_CancelAuthTicket(void);
void SteamAPI_ISteamUser_CancelAuthTicket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_CancelAuthTicket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_DecompressVoice(void);
void SteamAPI_ISteamUser_DecompressVoice(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_DecompressVoice"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_EndAuthSession(void);
void SteamAPI_ISteamUser_EndAuthSession(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_EndAuthSession"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetAuthSessionTicket(void);
void SteamAPI_ISteamUser_GetAuthSessionTicket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetAuthSessionTicket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetAvailableVoice(void);
void SteamAPI_ISteamUser_GetAvailableVoice(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetAvailableVoice"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetDurationControl(void);
void SteamAPI_ISteamUser_GetDurationControl(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetDurationControl"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetEncryptedAppTicket(void);
void SteamAPI_ISteamUser_GetEncryptedAppTicket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetEncryptedAppTicket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetGameBadgeLevel(void);
void SteamAPI_ISteamUser_GetGameBadgeLevel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetGameBadgeLevel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetHSteamUser(void);
void SteamAPI_ISteamUser_GetHSteamUser(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetHSteamUser"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetMarketEligibility(void);
void SteamAPI_ISteamUser_GetMarketEligibility(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetMarketEligibility"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetPlayerSteamLevel(void);
void SteamAPI_ISteamUser_GetPlayerSteamLevel(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetPlayerSteamLevel"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetSteamID(void);
void SteamAPI_ISteamUser_GetSteamID(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetSteamID"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetUserDataFolder(void);
void SteamAPI_ISteamUser_GetUserDataFolder(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetUserDataFolder"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetVoice(void);
void SteamAPI_ISteamUser_GetVoice(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetVoice"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_GetVoiceOptimalSampleRate(void);
void SteamAPI_ISteamUser_GetVoiceOptimalSampleRate(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_GetVoiceOptimalSampleRate"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_InitiateGameConnection_DEPRECATED(void);
void SteamAPI_ISteamUser_InitiateGameConnection_DEPRECATED(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_InitiateGameConnection_DEPRECATED"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_RequestEncryptedAppTicket(void);
void SteamAPI_ISteamUser_RequestEncryptedAppTicket(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_RequestEncryptedAppTicket"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_RequestStoreAuthURL(void);
void SteamAPI_ISteamUser_RequestStoreAuthURL(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_RequestStoreAuthURL"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_StartVoiceRecording(void);
void SteamAPI_ISteamUser_StartVoiceRecording(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_StartVoiceRecording"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_StopVoiceRecording(void);
void SteamAPI_ISteamUser_StopVoiceRecording(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_StopVoiceRecording"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_TerminateGameConnection_DEPRECATED(void);
void SteamAPI_ISteamUser_TerminateGameConnection_DEPRECATED(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_TerminateGameConnection_DEPRECATED"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_TrackAppUsageEvent(void);
void SteamAPI_ISteamUser_TrackAppUsageEvent(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_TrackAppUsageEvent"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUser_UserHasLicenseForApp(void);
void SteamAPI_ISteamUser_UserHasLicenseForApp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUser_UserHasLicenseForApp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_BOverlayNeedsPresent(void);
void SteamAPI_ISteamUtils_BOverlayNeedsPresent(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_BOverlayNeedsPresent"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_CheckFileSignature(void);
void SteamAPI_ISteamUtils_CheckFileSignature(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_CheckFileSignature"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_DismissFloatingGamepadTextInput(void);
void SteamAPI_ISteamUtils_DismissFloatingGamepadTextInput(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_DismissFloatingGamepadTextInput"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_FilterText(void);
void SteamAPI_ISteamUtils_FilterText(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_FilterText"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetAPICallFailureReason(void);
void SteamAPI_ISteamUtils_GetAPICallFailureReason(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetAPICallFailureReason"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetAPICallResult(void);
void SteamAPI_ISteamUtils_GetAPICallResult(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetAPICallResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetConnectedUniverse(void);
void SteamAPI_ISteamUtils_GetConnectedUniverse(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetConnectedUniverse"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetCurrentBatteryPower(void);
void SteamAPI_ISteamUtils_GetCurrentBatteryPower(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetCurrentBatteryPower"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetEnteredGamepadTextInput(void);
void SteamAPI_ISteamUtils_GetEnteredGamepadTextInput(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetEnteredGamepadTextInput"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetEnteredGamepadTextLength(void);
void SteamAPI_ISteamUtils_GetEnteredGamepadTextLength(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetEnteredGamepadTextLength"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetIPCCallCount(void);
void SteamAPI_ISteamUtils_GetIPCCallCount(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetIPCCallCount"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetIPCountry(void);
void SteamAPI_ISteamUtils_GetIPCountry(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetIPCountry"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetIPv6ConnectivityState(void);
void SteamAPI_ISteamUtils_GetIPv6ConnectivityState(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetIPv6ConnectivityState"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetImageRGBA(void);
void SteamAPI_ISteamUtils_GetImageRGBA(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetImageRGBA"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetImageSize(void);
void SteamAPI_ISteamUtils_GetImageSize(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetImageSize"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetSecondsSinceAppActive(void);
void SteamAPI_ISteamUtils_GetSecondsSinceAppActive(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetSecondsSinceAppActive"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetSecondsSinceComputerActive(void);
void SteamAPI_ISteamUtils_GetSecondsSinceComputerActive(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetSecondsSinceComputerActive"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetServerRealTime(void);
void SteamAPI_ISteamUtils_GetServerRealTime(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetServerRealTime"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_GetSteamUILanguage(void);
void SteamAPI_ISteamUtils_GetSteamUILanguage(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_GetSteamUILanguage"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_InitFilterText(void);
void SteamAPI_ISteamUtils_InitFilterText(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_InitFilterText"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_IsAPICallCompleted(void);
void SteamAPI_ISteamUtils_IsAPICallCompleted(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_IsAPICallCompleted"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_IsOverlayEnabled(void);
void SteamAPI_ISteamUtils_IsOverlayEnabled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_IsOverlayEnabled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_IsSteamChinaLauncher(void);
void SteamAPI_ISteamUtils_IsSteamChinaLauncher(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_IsSteamChinaLauncher"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_IsSteamInBigPictureMode(void);
void SteamAPI_ISteamUtils_IsSteamInBigPictureMode(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_IsSteamInBigPictureMode"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_IsSteamRunningInVR(void);
void SteamAPI_ISteamUtils_IsSteamRunningInVR(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_IsSteamRunningInVR"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_IsSteamRunningOnSteamDeck(void);
void SteamAPI_ISteamUtils_IsSteamRunningOnSteamDeck(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_IsSteamRunningOnSteamDeck"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled(void);
void SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_SetGameLauncherMode(void);
void SteamAPI_ISteamUtils_SetGameLauncherMode(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_SetGameLauncherMode"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_SetOverlayNotificationInset(void);
void SteamAPI_ISteamUtils_SetOverlayNotificationInset(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_SetOverlayNotificationInset"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_SetOverlayNotificationPosition(void);
void SteamAPI_ISteamUtils_SetOverlayNotificationPosition(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_SetOverlayNotificationPosition"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled(void);
void SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_SetWarningMessageHook(void);
void SteamAPI_ISteamUtils_SetWarningMessageHook(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_SetWarningMessageHook"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_ShowFloatingGamepadTextInput(void);
void SteamAPI_ISteamUtils_ShowFloatingGamepadTextInput(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_ShowFloatingGamepadTextInput"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_ShowGamepadTextInput(void);
void SteamAPI_ISteamUtils_ShowGamepadTextInput(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_ShowGamepadTextInput"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamUtils_StartVRDashboard(void);
void SteamAPI_ISteamUtils_StartVRDashboard(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamUtils_StartVRDashboard"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamVideo_GetOPFSettings(void);
void SteamAPI_ISteamVideo_GetOPFSettings(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamVideo_GetOPFSettings"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamVideo_GetOPFStringForApp(void);
void SteamAPI_ISteamVideo_GetOPFStringForApp(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamVideo_GetOPFStringForApp"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamVideo_GetVideoURL(void);
void SteamAPI_ISteamVideo_GetVideoURL(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamVideo_GetVideoURL"))(); }
__attribute__((visibility("default"))) void SteamAPI_ISteamVideo_IsBroadcasting(void);
void SteamAPI_ISteamVideo_IsBroadcasting(void) { ((void (*)(void))orig_sym("SteamAPI_ISteamVideo_IsBroadcasting"))(); }
__attribute__((visibility("default"))) void SteamAPI_ManualDispatch_FreeLastCallback(void);
void SteamAPI_ManualDispatch_FreeLastCallback(void) { ((void (*)(void))orig_sym("SteamAPI_ManualDispatch_FreeLastCallback"))(); }
__attribute__((visibility("default"))) void SteamAPI_ManualDispatch_GetAPICallResult(void);
void SteamAPI_ManualDispatch_GetAPICallResult(void) { ((void (*)(void))orig_sym("SteamAPI_ManualDispatch_GetAPICallResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_ManualDispatch_GetNextCallback(void);
void SteamAPI_ManualDispatch_GetNextCallback(void) { ((void (*)(void))orig_sym("SteamAPI_ManualDispatch_GetNextCallback"))(); }
__attribute__((visibility("default"))) void SteamAPI_ManualDispatch_Init(void);
void SteamAPI_ManualDispatch_Init(void) { ((void (*)(void))orig_sym("SteamAPI_ManualDispatch_Init"))(); }
__attribute__((visibility("default"))) void SteamAPI_ManualDispatch_RunFrame(void);
void SteamAPI_ManualDispatch_RunFrame(void) { ((void (*)(void))orig_sym("SteamAPI_ManualDispatch_RunFrame"))(); }
__attribute__((visibility("default"))) void SteamAPI_MatchMakingKeyValuePair_t_Construct(void);
void SteamAPI_MatchMakingKeyValuePair_t_Construct(void) { ((void (*)(void))orig_sym("SteamAPI_MatchMakingKeyValuePair_t_Construct"))(); }
__attribute__((visibility("default"))) void SteamAPI_RegisterCallResult(void);
void SteamAPI_RegisterCallResult(void) { ((void (*)(void))orig_sym("SteamAPI_RegisterCallResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_RegisterCallback(void);
void SteamAPI_RegisterCallback(void) { ((void (*)(void))orig_sym("SteamAPI_RegisterCallback"))(); }
__attribute__((visibility("default"))) void SteamAPI_ReleaseCurrentThreadMemory(void);
void SteamAPI_ReleaseCurrentThreadMemory(void) { ((void (*)(void))orig_sym("SteamAPI_ReleaseCurrentThreadMemory"))(); }
__attribute__((visibility("default"))) void SteamAPI_SetBreakpadAppID(void);
void SteamAPI_SetBreakpadAppID(void) { ((void (*)(void))orig_sym("SteamAPI_SetBreakpadAppID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SetMiniDumpComment(void);
void SteamAPI_SetMiniDumpComment(void) { ((void (*)(void))orig_sym("SteamAPI_SetMiniDumpComment"))(); }
__attribute__((visibility("default"))) void SteamAPI_SetTryCatchCallbacks(void);
void SteamAPI_SetTryCatchCallbacks(void) { ((void (*)(void))orig_sym("SteamAPI_SetTryCatchCallbacks"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamAppList_v001(void);
void SteamAPI_SteamAppList_v001(void) { ((void (*)(void))orig_sym("SteamAPI_SteamAppList_v001"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamApps_v008(void);
void SteamAPI_SteamApps_v008(void) { ((void (*)(void))orig_sym("SteamAPI_SteamApps_v008"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamController_v008(void);
void SteamAPI_SteamController_v008(void) { ((void (*)(void))orig_sym("SteamAPI_SteamController_v008"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamDatagramHostedAddress_Clear(void);
void SteamAPI_SteamDatagramHostedAddress_Clear(void) { ((void (*)(void))orig_sym("SteamAPI_SteamDatagramHostedAddress_Clear"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamDatagramHostedAddress_GetPopID(void);
void SteamAPI_SteamDatagramHostedAddress_GetPopID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamDatagramHostedAddress_GetPopID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamDatagramHostedAddress_SetDevAddress(void);
void SteamAPI_SteamDatagramHostedAddress_SetDevAddress(void) { ((void (*)(void))orig_sym("SteamAPI_SteamDatagramHostedAddress_SetDevAddress"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamFriends_v017(void);
void SteamAPI_SteamFriends_v017(void) { ((void (*)(void))orig_sym("SteamAPI_SteamFriends_v017"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameSearch_v001(void);
void SteamAPI_SteamGameSearch_v001(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameSearch_v001"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerHTTP_v003(void);
void SteamAPI_SteamGameServerHTTP_v003(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerHTTP_v003"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerInventory_v003(void);
void SteamAPI_SteamGameServerInventory_v003(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerInventory_v003"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerNetworkingMessages_SteamAPI_v002(void);
void SteamAPI_SteamGameServerNetworkingMessages_SteamAPI_v002(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerNetworkingMessages_SteamAPI_v002"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerNetworkingSockets_SteamAPI_v012(void);
void SteamAPI_SteamGameServerNetworkingSockets_SteamAPI_v012(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerNetworkingSockets_SteamAPI_v012"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerNetworking_v006(void);
void SteamAPI_SteamGameServerNetworking_v006(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerNetworking_v006"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerStats_v001(void);
void SteamAPI_SteamGameServerStats_v001(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerStats_v001"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerUGC_v016(void);
void SteamAPI_SteamGameServerUGC_v016(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerUGC_v016"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServerUtils_v010(void);
void SteamAPI_SteamGameServerUtils_v010(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServerUtils_v010"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamGameServer_v014(void);
void SteamAPI_SteamGameServer_v014(void) { ((void (*)(void))orig_sym("SteamAPI_SteamGameServer_v014"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamHTMLSurface_v005(void);
void SteamAPI_SteamHTMLSurface_v005(void) { ((void (*)(void))orig_sym("SteamAPI_SteamHTMLSurface_v005"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamHTTP_v003(void);
void SteamAPI_SteamHTTP_v003(void) { ((void (*)(void))orig_sym("SteamAPI_SteamHTTP_v003"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamIPAddress_t_IsSet(void);
void SteamAPI_SteamIPAddress_t_IsSet(void) { ((void (*)(void))orig_sym("SteamAPI_SteamIPAddress_t_IsSet"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamInput_v006(void);
void SteamAPI_SteamInput_v006(void) { ((void (*)(void))orig_sym("SteamAPI_SteamInput_v006"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamInventory_v003(void);
void SteamAPI_SteamInventory_v003(void) { ((void (*)(void))orig_sym("SteamAPI_SteamInventory_v003"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamMatchmakingServers_v002(void);
void SteamAPI_SteamMatchmakingServers_v002(void) { ((void (*)(void))orig_sym("SteamAPI_SteamMatchmakingServers_v002"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamMatchmaking_v009(void);
void SteamAPI_SteamMatchmaking_v009(void) { ((void (*)(void))orig_sym("SteamAPI_SteamMatchmaking_v009"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamMusicRemote_v001(void);
void SteamAPI_SteamMusicRemote_v001(void) { ((void (*)(void))orig_sym("SteamAPI_SteamMusicRemote_v001"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamMusic_v001(void);
void SteamAPI_SteamMusic_v001(void) { ((void (*)(void))orig_sym("SteamAPI_SteamMusic_v001"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingConfigValue_t_SetFloat(void);
void SteamAPI_SteamNetworkingConfigValue_t_SetFloat(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingConfigValue_t_SetFloat"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingConfigValue_t_SetInt32(void);
void SteamAPI_SteamNetworkingConfigValue_t_SetInt32(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingConfigValue_t_SetInt32"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingConfigValue_t_SetInt64(void);
void SteamAPI_SteamNetworkingConfigValue_t_SetInt64(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingConfigValue_t_SetInt64"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingConfigValue_t_SetPtr(void);
void SteamAPI_SteamNetworkingConfigValue_t_SetPtr(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingConfigValue_t_SetPtr"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingConfigValue_t_SetString(void);
void SteamAPI_SteamNetworkingConfigValue_t_SetString(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingConfigValue_t_SetString"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_Clear(void);
void SteamAPI_SteamNetworkingIPAddr_Clear(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_Clear"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_GetFakeIPType(void);
void SteamAPI_SteamNetworkingIPAddr_GetFakeIPType(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_GetFakeIPType"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_GetIPv4(void);
void SteamAPI_SteamNetworkingIPAddr_GetIPv4(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_GetIPv4"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_IsEqualTo(void);
void SteamAPI_SteamNetworkingIPAddr_IsEqualTo(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_IsEqualTo"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_IsFakeIP(void);
void SteamAPI_SteamNetworkingIPAddr_IsFakeIP(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_IsFakeIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_IsIPv4(void);
void SteamAPI_SteamNetworkingIPAddr_IsIPv4(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_IsIPv4"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_IsIPv6AllZeros(void);
void SteamAPI_SteamNetworkingIPAddr_IsIPv6AllZeros(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_IsIPv6AllZeros"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_IsLocalHost(void);
void SteamAPI_SteamNetworkingIPAddr_IsLocalHost(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_IsLocalHost"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_ParseString(void);
void SteamAPI_SteamNetworkingIPAddr_ParseString(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_ParseString"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_SetIPv4(void);
void SteamAPI_SteamNetworkingIPAddr_SetIPv4(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_SetIPv4"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_SetIPv6(void);
void SteamAPI_SteamNetworkingIPAddr_SetIPv6(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_SetIPv6"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_SetIPv6LocalHost(void);
void SteamAPI_SteamNetworkingIPAddr_SetIPv6LocalHost(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_SetIPv6LocalHost"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIPAddr_ToString(void);
void SteamAPI_SteamNetworkingIPAddr_ToString(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIPAddr_ToString"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_Clear(void);
void SteamAPI_SteamNetworkingIdentity_Clear(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_Clear"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetFakeIPType(void);
void SteamAPI_SteamNetworkingIdentity_GetFakeIPType(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetFakeIPType"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetGenericBytes(void);
void SteamAPI_SteamNetworkingIdentity_GetGenericBytes(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetGenericBytes"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetGenericString(void);
void SteamAPI_SteamNetworkingIdentity_GetGenericString(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetGenericString"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetIPAddr(void);
void SteamAPI_SteamNetworkingIdentity_GetIPAddr(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetIPAddr"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetIPv4(void);
void SteamAPI_SteamNetworkingIdentity_GetIPv4(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetIPv4"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetPSNID(void);
void SteamAPI_SteamNetworkingIdentity_GetPSNID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetPSNID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetStadiaID(void);
void SteamAPI_SteamNetworkingIdentity_GetStadiaID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetStadiaID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetSteamID(void);
void SteamAPI_SteamNetworkingIdentity_GetSteamID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetSteamID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetSteamID64(void);
void SteamAPI_SteamNetworkingIdentity_GetSteamID64(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetSteamID64"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_GetXboxPairwiseID(void);
void SteamAPI_SteamNetworkingIdentity_GetXboxPairwiseID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_GetXboxPairwiseID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_IsEqualTo(void);
void SteamAPI_SteamNetworkingIdentity_IsEqualTo(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_IsEqualTo"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_IsFakeIP(void);
void SteamAPI_SteamNetworkingIdentity_IsFakeIP(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_IsFakeIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_IsInvalid(void);
void SteamAPI_SteamNetworkingIdentity_IsInvalid(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_IsInvalid"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_IsLocalHost(void);
void SteamAPI_SteamNetworkingIdentity_IsLocalHost(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_IsLocalHost"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_ParseString(void);
void SteamAPI_SteamNetworkingIdentity_ParseString(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_ParseString"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetGenericBytes(void);
void SteamAPI_SteamNetworkingIdentity_SetGenericBytes(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetGenericBytes"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetGenericString(void);
void SteamAPI_SteamNetworkingIdentity_SetGenericString(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetGenericString"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetIPAddr(void);
void SteamAPI_SteamNetworkingIdentity_SetIPAddr(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetIPAddr"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetIPv4Addr(void);
void SteamAPI_SteamNetworkingIdentity_SetIPv4Addr(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetIPv4Addr"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetLocalHost(void);
void SteamAPI_SteamNetworkingIdentity_SetLocalHost(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetLocalHost"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetPSNID(void);
void SteamAPI_SteamNetworkingIdentity_SetPSNID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetPSNID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetStadiaID(void);
void SteamAPI_SteamNetworkingIdentity_SetStadiaID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetStadiaID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetSteamID(void);
void SteamAPI_SteamNetworkingIdentity_SetSteamID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetSteamID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetSteamID64(void);
void SteamAPI_SteamNetworkingIdentity_SetSteamID64(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetSteamID64"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_SetXboxPairwiseID(void);
void SteamAPI_SteamNetworkingIdentity_SetXboxPairwiseID(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_SetXboxPairwiseID"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingIdentity_ToString(void);
void SteamAPI_SteamNetworkingIdentity_ToString(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingIdentity_ToString"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingMessage_t_Release(void);
void SteamAPI_SteamNetworkingMessage_t_Release(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingMessage_t_Release"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingMessages_SteamAPI_v002(void);
void SteamAPI_SteamNetworkingMessages_SteamAPI_v002(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingMessages_SteamAPI_v002"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingSockets_SteamAPI_v012(void);
void SteamAPI_SteamNetworkingSockets_SteamAPI_v012(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingSockets_SteamAPI_v012"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworkingUtils_SteamAPI_v004(void);
void SteamAPI_SteamNetworkingUtils_SteamAPI_v004(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworkingUtils_SteamAPI_v004"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamNetworking_v006(void);
void SteamAPI_SteamNetworking_v006(void) { ((void (*)(void))orig_sym("SteamAPI_SteamNetworking_v006"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamParentalSettings_v001(void);
void SteamAPI_SteamParentalSettings_v001(void) { ((void (*)(void))orig_sym("SteamAPI_SteamParentalSettings_v001"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamParties_v002(void);
void SteamAPI_SteamParties_v002(void) { ((void (*)(void))orig_sym("SteamAPI_SteamParties_v002"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamRemotePlay_v001(void);
void SteamAPI_SteamRemotePlay_v001(void) { ((void (*)(void))orig_sym("SteamAPI_SteamRemotePlay_v001"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamRemoteStorage_v016(void);
void SteamAPI_SteamRemoteStorage_v016(void) { ((void (*)(void))orig_sym("SteamAPI_SteamRemoteStorage_v016"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamScreenshots_v003(void);
void SteamAPI_SteamScreenshots_v003(void) { ((void (*)(void))orig_sym("SteamAPI_SteamScreenshots_v003"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamUGC_v016(void);
void SteamAPI_SteamUGC_v016(void) { ((void (*)(void))orig_sym("SteamAPI_SteamUGC_v016"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamUserStats_v012(void);
void SteamAPI_SteamUserStats_v012(void) { ((void (*)(void))orig_sym("SteamAPI_SteamUserStats_v012"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamUser_v021(void);
void SteamAPI_SteamUser_v021(void) { ((void (*)(void))orig_sym("SteamAPI_SteamUser_v021"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamUtils_v010(void);
void SteamAPI_SteamUtils_v010(void) { ((void (*)(void))orig_sym("SteamAPI_SteamUtils_v010"))(); }
__attribute__((visibility("default"))) void SteamAPI_SteamVideo_v002(void);
void SteamAPI_SteamVideo_v002(void) { ((void (*)(void))orig_sym("SteamAPI_SteamVideo_v002"))(); }
__attribute__((visibility("default"))) void SteamAPI_UnregisterCallResult(void);
void SteamAPI_UnregisterCallResult(void) { ((void (*)(void))orig_sym("SteamAPI_UnregisterCallResult"))(); }
__attribute__((visibility("default"))) void SteamAPI_UnregisterCallback(void);
void SteamAPI_UnregisterCallback(void) { ((void (*)(void))orig_sym("SteamAPI_UnregisterCallback"))(); }
__attribute__((visibility("default"))) void SteamAPI_UseBreakpadCrashHandler(void);
void SteamAPI_UseBreakpadCrashHandler(void) { ((void (*)(void))orig_sym("SteamAPI_UseBreakpadCrashHandler"))(); }
__attribute__((visibility("default"))) void SteamAPI_WriteMiniDump(void);
void SteamAPI_WriteMiniDump(void) { ((void (*)(void))orig_sym("SteamAPI_WriteMiniDump"))(); }
__attribute__((visibility("default"))) void SteamAPI_gameserveritem_t_Construct(void);
void SteamAPI_gameserveritem_t_Construct(void) { ((void (*)(void))orig_sym("SteamAPI_gameserveritem_t_Construct"))(); }
__attribute__((visibility("default"))) void SteamAPI_gameserveritem_t_GetName(void);
void SteamAPI_gameserveritem_t_GetName(void) { ((void (*)(void))orig_sym("SteamAPI_gameserveritem_t_GetName"))(); }
__attribute__((visibility("default"))) void SteamAPI_gameserveritem_t_SetName(void);
void SteamAPI_gameserveritem_t_SetName(void) { ((void (*)(void))orig_sym("SteamAPI_gameserveritem_t_SetName"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_Assign(void);
void SteamAPI_servernetadr_t_Assign(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_Assign"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_Construct(void);
void SteamAPI_servernetadr_t_Construct(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_Construct"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_GetConnectionAddressString(void);
void SteamAPI_servernetadr_t_GetConnectionAddressString(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_GetConnectionAddressString"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_GetConnectionPort(void);
void SteamAPI_servernetadr_t_GetConnectionPort(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_GetConnectionPort"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_GetIP(void);
void SteamAPI_servernetadr_t_GetIP(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_GetIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_GetQueryAddressString(void);
void SteamAPI_servernetadr_t_GetQueryAddressString(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_GetQueryAddressString"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_GetQueryPort(void);
void SteamAPI_servernetadr_t_GetQueryPort(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_GetQueryPort"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_Init(void);
void SteamAPI_servernetadr_t_Init(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_Init"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_IsLessThan(void);
void SteamAPI_servernetadr_t_IsLessThan(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_IsLessThan"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_SetConnectionPort(void);
void SteamAPI_servernetadr_t_SetConnectionPort(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_SetConnectionPort"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_SetIP(void);
void SteamAPI_servernetadr_t_SetIP(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_SetIP"))(); }
__attribute__((visibility("default"))) void SteamAPI_servernetadr_t_SetQueryPort(void);
void SteamAPI_servernetadr_t_SetQueryPort(void) { ((void (*)(void))orig_sym("SteamAPI_servernetadr_t_SetQueryPort"))(); }
__attribute__((visibility("default"))) void SteamClient(void);
void SteamClient(void) { ((void (*)(void))orig_sym("SteamClient"))(); }
__attribute__((visibility("default"))) void SteamGameServer_BSecure(void);
void SteamGameServer_BSecure(void) { ((void (*)(void))orig_sym("SteamGameServer_BSecure"))(); }
__attribute__((visibility("default"))) void SteamGameServer_GetHSteamPipe(void);
void SteamGameServer_GetHSteamPipe(void) { ((void (*)(void))orig_sym("SteamGameServer_GetHSteamPipe"))(); }
__attribute__((visibility("default"))) void SteamGameServer_GetHSteamUser(void);
void SteamGameServer_GetHSteamUser(void) { ((void (*)(void))orig_sym("SteamGameServer_GetHSteamUser"))(); }
__attribute__((visibility("default"))) void SteamGameServer_GetIPCCallCount(void);
void SteamGameServer_GetIPCCallCount(void) { ((void (*)(void))orig_sym("SteamGameServer_GetIPCCallCount"))(); }
__attribute__((visibility("default"))) void SteamGameServer_GetSteamID(void);
void SteamGameServer_GetSteamID(void) { ((void (*)(void))orig_sym("SteamGameServer_GetSteamID"))(); }
__attribute__((visibility("default"))) void SteamGameServer_InitSafe(void);
void SteamGameServer_InitSafe(void) { ((void (*)(void))orig_sym("SteamGameServer_InitSafe"))(); }
__attribute__((visibility("default"))) void SteamGameServer_RunCallbacks(void);
void SteamGameServer_RunCallbacks(void) { ((void (*)(void))orig_sym("SteamGameServer_RunCallbacks"))(); }
__attribute__((visibility("default"))) void SteamGameServer_Shutdown(void);
void SteamGameServer_Shutdown(void) { ((void (*)(void))orig_sym("SteamGameServer_Shutdown"))(); }
__attribute__((visibility("default"))) void SteamInternal_ContextInit(void);
void SteamInternal_ContextInit(void) { ((void (*)(void))orig_sym("SteamInternal_ContextInit"))(); }
__attribute__((visibility("default"))) void SteamInternal_CreateInterface(void);
void SteamInternal_CreateInterface(void) { ((void (*)(void))orig_sym("SteamInternal_CreateInterface"))(); }
__attribute__((visibility("default"))) void SteamInternal_FindOrCreateGameServerInterface(void);
void SteamInternal_FindOrCreateGameServerInterface(void) { ((void (*)(void))orig_sym("SteamInternal_FindOrCreateGameServerInterface"))(); }
__attribute__((visibility("default"))) void SteamInternal_FindOrCreateUserInterface(void);
void SteamInternal_FindOrCreateUserInterface(void) { ((void (*)(void))orig_sym("SteamInternal_FindOrCreateUserInterface"))(); }
__attribute__((visibility("default"))) void SteamInternal_GameServer_Init(void);
void SteamInternal_GameServer_Init(void) { ((void (*)(void))orig_sym("SteamInternal_GameServer_Init"))(); }
__attribute__((visibility("default"))) void g_pSteamClientGameServer(void);
void g_pSteamClientGameServer(void) { ((void (*)(void))orig_sym("g_pSteamClientGameServer"))(); }

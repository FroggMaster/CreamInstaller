using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreamInstaller.Resources;
using CreamInstaller.Utility;
using static CreamInstaller.Resources.Resources;

namespace CreamInstaller.Platforms.Paradox;

internal static class ParadoxLauncher
{
    public enum RepairResult
    {
        Failure = -1,
        Unnecessary = 0,
        Success
    }

    private static string installPath;

    internal static string InstallPath
    {
        get
        {
            installPath ??= ResolveInstallPath();
            return installPath?.ResolvePath();
        }
    }

    private static string ResolveInstallPath()
    {
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] candidates =
        [
            Path.Combine(home, "Library", "Application Support", "Paradox Interactive", "Launcher v2"),
            Path.Combine(home, "Paradox Interactive", "Launcher"),
        ];
        foreach (string candidate in candidates)
            if (candidate.DirectoryExists())
                return candidate;
        return null;
    }

    private static void PopulateDlc(Selection paradoxLauncher = null)
    {
        paradoxLauncher ??= Selection.FromId(Platform.Paradox, "PL");
        if (paradoxLauncher is null)
            return;
        paradoxLauncher.ExtraSelections.Clear();
        foreach (Selection selection in Selection.AllEnabled.Where(s =>
                     !s.Equals(paradoxLauncher) && s.Publisher == "Paradox Interactive"))
            _ = paradoxLauncher.ExtraSelections.Add(selection);
        if (paradoxLauncher.ExtraSelections.Count > 0)
            return;
        foreach (Selection selection in Selection.All.Keys.Where(s =>
                     !s.Equals(paradoxLauncher) && s.Publisher == "Paradox Interactive"))
            _ = paradoxLauncher.ExtraSelections.Add(selection);
    }

    internal static bool DlcDialog(object form)
    {
        Selection paradoxLauncher = Selection.FromId(Platform.Paradox, "PL");
        if (paradoxLauncher is null || !paradoxLauncher.Enabled)
            return false;
        PopulateDlc(paradoxLauncher);
        if (paradoxLauncher.ExtraSelections.Count > 0)
            return false;
        
        return Dialogs.ShowWarning(form,
            "WARNING: There are no scanned games with DLC that can be added to the Paradox Launcher!"
            + "\n\nInstalling DLC unlockers for the Paradox Launcher alone can cause existing configurations to be deleted!",
            "Ignore", "Cancel",
            "Paradox Launcher") != true;
    }

    internal static async Task<RepairResult> Repair(object form, Selection selection)
    {
        InstallerLog installForm = form is CreamInstaller.Views.InstallWindow iw ? (InstallerLog)iw : form as InstallerLog;
        StringBuilder dialogText = null;
        if (installForm is null)
        {
            Program.Canceled = false;
            dialogText = new();
        }

        
        bool creamInstalled = false;
        byte[] steamOriginalSdk32 = null;
        byte[] steamOriginalSdk64 = null;
        bool screamInstalled = false;
        byte[] epicOriginalSdk32 = null;
        byte[] epicOriginalSdk64 = null;
        foreach (string directory in selection.DllDirectories.TakeWhile(_ => !Program.Canceled))
        {
            string api32;
            string api32_o;
            string api64;
            string api64_o;
            if (Program.UseSmokeAPI)
            {
                directory.GetSmokeApiComponents(out api32, out api32_o, out api64, out api64_o,
                    out _, out _, out _, out _, out _);
                creamInstalled = creamInstalled || api32_o.FileExists() || api64_o.FileExists()
                                 || api32.FileExists() && api32.IsResourceFile(ResourceIdentifier.Steamworks32)
                                 || api64.FileExists() && api64.IsResourceFile(ResourceIdentifier.Steamworks64);
                await SmokeAPI.Uninstall(directory, deleteOthers: false);
            }
            else
            {
                directory.GetCreamApiComponents(out api32, out api32_o, out api64, out api64_o, out _);
                creamInstalled = creamInstalled || api32_o.FileExists() || api64_o.FileExists()
                                 || api32.FileExists() && api32.IsResourceFile(ResourceIdentifier.Steamworks32)
                                 || api64.FileExists() && api64.IsResourceFile(ResourceIdentifier.Steamworks64);
                await CreamAPI.Uninstall(directory, deleteOthers: false);
            }

            if (steamOriginalSdk32 is null && api32.FileExists() &&
                !api32.IsResourceFile(ResourceIdentifier.Steamworks32))
                steamOriginalSdk32 = api32.ReadFileBytes(true);
            if (steamOriginalSdk64 is null && api64.FileExists() &&
                !api64.IsResourceFile(ResourceIdentifier.Steamworks64))
                steamOriginalSdk64 = api64.ReadFileBytes(true);
            directory.GetScreamApiComponents(out api32, out api32_o, out api64, out api64_o, out _, out _, out _, out _);
            screamInstalled = screamInstalled || api32_o.FileExists() || api64_o.FileExists()
                              || api32.FileExists() && api32.IsResourceFile(ResourceIdentifier.EpicOnlineServices32)
                              || api64.FileExists() && api64.IsResourceFile(ResourceIdentifier.EpicOnlineServices64);
            await ScreamAPI.Uninstall(directory, deleteOthers: false);
            if (epicOriginalSdk32 is null && api32.FileExists() &&
                !api32.IsResourceFile(ResourceIdentifier.EpicOnlineServices32))
                epicOriginalSdk32 = api32.ReadFileBytes(true);
            if (epicOriginalSdk64 is null && api64.FileExists() &&
                !api64.IsResourceFile(ResourceIdentifier.EpicOnlineServices64))
                epicOriginalSdk64 = api64.ReadFileBytes(true);
        }

        if (steamOriginalSdk32 is not null || steamOriginalSdk64 is not null || epicOriginalSdk32 is not null ||
            epicOriginalSdk64 is not null)
        {
            bool neededRepair = false;
            foreach (string directory in selection.DllDirectories.TakeWhile(_ => !Program.Canceled))
            {
                string api32;
                string api64;
                if (Program.UseSmokeAPI)
                    directory.GetSmokeApiComponents(out api32, out _, out api64, out _, out _, out _,
                        out _,
                        out _, out _);
                else
                    directory.GetCreamApiComponents(out api32, out _, out api64, out _, out _);

                if (steamOriginalSdk32 is not null && api32.IsResourceFile(ResourceIdentifier.Steamworks32))
                {
                    steamOriginalSdk32.WriteResource(api32);
                    if (installForm is not null)
                        installForm.UpdateUser("Corrected Steamworks: " + api32, LogTextBox.Action);
                    else
                        dialogText.AppendLine("Corrected Steamworks: " + api32);
                    neededRepair = true;
                }

                if (steamOriginalSdk64 is not null && api64.IsResourceFile(ResourceIdentifier.Steamworks64))
                {
                    steamOriginalSdk64.WriteResource(api64);
                    if (installForm is not null)
                        installForm.UpdateUser("Corrected Steamworks: " + api64, LogTextBox.Action);
                    else
                        dialogText.AppendLine("Corrected Steamworks: " + api64);
                    neededRepair = true;
                }

                if (creamInstalled)
                    if (Program.UseSmokeAPI)
                        await SmokeAPI.Install(directory, selection, generateConfig: false);
                    else
                        await CreamAPI.Install(directory, selection, generateConfig: false);

                directory.GetScreamApiComponents(out api32, out _, out api64, out _, out _, out _, out _, out _);
                if (epicOriginalSdk32 is not null && api32.IsResourceFile(ResourceIdentifier.EpicOnlineServices32))
                {
                    epicOriginalSdk32.WriteResource(api32);
                    if (installForm is not null)
                        installForm.UpdateUser("Corrected Epic Online Services: " + api32, LogTextBox.Action);
                    else
                        dialogText.AppendLine("Corrected Epic Online Services: " + api32);
                    neededRepair = true;
                }

                if (epicOriginalSdk64 is not null && api64.IsResourceFile(ResourceIdentifier.EpicOnlineServices64))
                {
                    epicOriginalSdk64.WriteResource(api64);
                    if (installForm is not null)
                        installForm.UpdateUser("Corrected Epic Online Services: " + api64, LogTextBox.Action);
                    else
                        dialogText.AppendLine("Corrected Epic Online Services: " + api64);
                    neededRepair = true;
                }

                if (screamInstalled)
                    await ScreamAPI.Install(directory, selection, generateConfig: false);
            }

            if (!Program.Canceled)
            {
                if (neededRepair)
                {
                    if (installForm is not null)
                        installForm.UpdateUser("Paradox Launcher successfully repaired!", LogTextBox.Action);
                    else
                    {
                        dialogText.AppendLine("\nParadox Launcher successfully repaired!");
                        _ = Dialogs.ShowInfoIcon(form, dialogText.ToString(), caption: "Paradox Launcher");
                    }

                    return RepairResult.Success;
                }

                if (installForm is not null)
                    installForm.UpdateUser("Paradox Launcher did not need to be repaired.", LogTextBox.Success);
                else
                    _ = Dialogs.ShowInfo(form, "Paradox Launcher does not need to be repaired.",
                        caption: "Paradox Launcher");
                return RepairResult.Unnecessary;
            }
        }

        if (Program.Canceled)
        {
            _ = form is CreamInstaller.Views.InstallWindow || form is InstallerLog
                ? throw new CustomMessageException("Repair failed! The operation was canceled.")
                : Dialogs.ShowError(form, "Paradox Launcher repair failed! The operation was canceled.",
                    caption: "Paradox Launcher");
            return RepairResult.Failure;
        }

        _ = form is CreamInstaller.Views.InstallWindow || form is InstallerLog
            ? throw new CustomMessageException(
                "Repair failed! " + "An original Steamworks and/or Epic Online Services file could not be found. "
                                  + "You will likely have to reinstall Paradox Launcher to fix this issue.")
            : Dialogs.ShowError(form,
                "Paradox Launcher repair failed!" + "\n\nAn original Steamworks and/or Epic Online Services file could not be found."
                                                  + "\nYou will likely have to reinstall Paradox Launcher to fix this issue.",
                caption: "Paradox Launcher");
        return RepairResult.Failure;
    }
}
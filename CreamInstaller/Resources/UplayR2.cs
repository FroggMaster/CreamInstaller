using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreamInstaller.Components;
using CreamInstaller.Forms;
using CreamInstaller.Utility;
using static CreamInstaller.Resources.Resources;

namespace CreamInstaller.Resources;

internal static class UplayR2
{
    internal static void GetUplayR2Components(this string directory, out string old_api32, out string old_api64,
        out string api32, out string api32_o,
        out string api64, out string api64_o, out string config, out string log)
    {
        old_api32 = directory + @"\uplay_r2_loader.dll";
        old_api64 = directory + @"\uplay_r2_loader64.dll";
        api32 = directory + @"\upc_r2_loader.dll";
        api32_o = directory + @"\upc_r2_loader_o.dll";
        api64 = directory + @"\upc_r2_loader64.dll";
        api64_o = directory + @"\upc_r2_loader64_o.dll";
        config = directory + @"\UplayR2Unlocker.jsonc";
        log = directory + @"\UplayR2Unlocker.log";
    }

    internal static void CheckConfig(string directory, Selection selection, InstallForm installForm = null)
    {
        directory.GetUplayR2Components(out _, out _, out _, out _, out _, out _, out string config, out _);
        HashSet<SelectionDLC> blacklistDlc = selection.DLC.Where(dlc => !dlc.Enabled).ToHashSet();
        foreach (SelectionDLC extraDlc in selection.ExtraSelections.SelectMany(extraSelection =>
                     extraSelection.DLC.Where(dlc => !dlc.Enabled)))
            _ = blacklistDlc.Add(extraDlc);
        if (config.FileExists())
        {
            config.DeleteFile();
            ProgramData.Log.Info($"[UplayR2] Deleted unnecessary configuration: {Path.GetFileName(config)} | Directory: {directory}", LogDestination.Unlocker);
        }
        /*ProgramData.Log.Info($"[UplayR2] Generating Uplay R2 Unlocker configuration for {selection.Name} in directory \"{directory}\"", LogDestination.Unlocker);*/
        config.CreateFile(true, installForm)?.Close();
        StreamWriter writer = new(config, true, Encoding.UTF8);
        WriteConfig(writer, new(blacklistDlc.ToDictionary(dlc => dlc.Id, dlc => dlc), PlatformIdComparer.String));
        writer.Flush();
        writer.Close();
    }

    private static void WriteConfig(StreamWriter writer, SortedList<string, SelectionDLC> blacklistDlc)
    {
        writer.WriteLine("{");
        writer.WriteLine("  \"logging\": false,");
        writer.WriteLine("  \"lang\": \"default\",");
        writer.WriteLine("  \"auto_fetch\": true,");
        writer.WriteLine("  \"dlcs\": [],");
        writer.WriteLine("  \"items\": [],");
        if (blacklistDlc.Count > 0)
        {
            writer.WriteLine("  \"blacklist\": [");
            KeyValuePair<string, SelectionDLC> lastBlacklistDlc = blacklistDlc.Last();
            foreach (KeyValuePair<string, SelectionDLC> pair in blacklistDlc)
            {
                SelectionDLC selectionDlc = pair.Value;
                writer.WriteLine($"    {selectionDlc.Id}{(pair.Equals(lastBlacklistDlc) ? "" : ",")}");
                ProgramData.Log.Info($"[UplayR2] Added blacklist DLC to UplayR2Unlocker.jsonc with appid {selectionDlc.Id} ({selectionDlc.Name})", LogDestination.Unlocker);
            }

            writer.WriteLine("  ]");
        }
        else
            writer.WriteLine("  \"blacklist\": []");

        writer.WriteLine("}");
    }

    internal static async Task Uninstall(string directory, InstallForm installForm = null, bool deleteOthers = true)
        => await Task.Run(() =>
        {
            directory.GetUplayR2Components(out string old_api32, out string old_api64, out string api32,
                out string api32_o, out string api64,
                out string api64_o, out string config, out string log);
            if (api32_o.FileExists())
            {
                string api = old_api32.FileExists() ? old_api32 : api32;
                if (api.FileExists())
                {
                    api.DeleteFile(true);
                    ProgramData.Log.Info($"[UplayR2] Deleted Uplay R2 Unlocker: {Path.GetFileName(api)} | Directory: {directory}", LogDestination.Unlocker);
                }

                api32_o.MoveFile(api!);
                ProgramData.Log.Info($"[UplayR2] Restored Uplay R2: {Path.GetFileName(api32_o)} -> {Path.GetFileName(api)} | Directory: {directory}", LogDestination.Unlocker);
            }

            if (api64_o.FileExists())
            {
                string api = old_api64.FileExists() ? old_api64 : api64;
                if (api.FileExists())
                {
                    api.DeleteFile(true);
                    ProgramData.Log.Info($"[UplayR2] Deleted Uplay R2 Unlocker: {Path.GetFileName(api)} | Directory: {directory}", LogDestination.Unlocker);
                }

                api64_o.MoveFile(api!);
                ProgramData.Log.Info($"[UplayR2] Restored Uplay R2: {Path.GetFileName(api64_o)} -> {Path.GetFileName(api)} | Directory: {directory}", LogDestination.Unlocker);
            }

            if (!deleteOthers)
                return;
            if (config.FileExists())
            {
                config.DeleteFile();
                ProgramData.Log.Info($"[UplayR2] Deleted configuration: {Path.GetFileName(config)} | Directory: {directory}", LogDestination.Unlocker);
            }

            if (!log.FileExists())
                return;
            log.DeleteFile();
            ProgramData.Log.Info($"[UplayR2] Deleted log: {Path.GetFileName(log)} | Directory: {directory}", LogDestination.Unlocker);
        });

    internal static async Task Install(string directory, Selection selection, InstallForm installForm = null,
        bool generateConfig = true)
        => await Task.Run(() =>
        {
            directory.GetUplayR2Components(out string old_api32, out string old_api64, out string api32,
                out string api32_o, out string api64,
                out string api64_o, out _, out _);
            string api = old_api32.FileExists() ? old_api32 : api32;
            if (api.FileExists() && !api32_o.FileExists())
            {
                api.MoveFile(api32_o!, true);
                ProgramData.Log.Info($"[UplayR2] Renamed Uplay R2: {Path.GetFileName(api)} -> {Path.GetFileName(api32_o)} | Directory: {directory}", LogDestination.Unlocker);
            }

            if (api32_o.FileExists())
            {
                "UplayR2.upc_r2_loader.dll".WriteManifestResource(api);
                ProgramData.Log.Info($"[UplayR2] Wrote Uplay R2 Unlocker: {Path.GetFileName(api)} | Directory: {directory}", LogDestination.Unlocker);
            }

            api = old_api64.FileExists() ? old_api64 : api64;
            if (api.FileExists() && !api64_o.FileExists())
            {
                api.MoveFile(api64_o!, true);
                ProgramData.Log.Info($"[UplayR2] Renamed Uplay R2: {Path.GetFileName(api)} -> {Path.GetFileName(api64_o)} | Directory: {directory}", LogDestination.Unlocker);
            }

            if (api64_o.FileExists())
            {
                "UplayR2.upc_r2_loader64.dll".WriteManifestResource(api);
                ProgramData.Log.Info($"[UplayR2] Wrote Uplay R2 Unlocker: {Path.GetFileName(api)} | Directory: {directory}", LogDestination.Unlocker);
            }

            if (generateConfig)
                CheckConfig(directory, selection, installForm);
        });

    internal static readonly Dictionary<ResourceIdentifier, HashSet<string>> ResourceMD5s = new()
    {
        [ResourceIdentifier.Upc32] =
        [
            "C14368BC4EE19FDE8DBAC07E31C67AE4", // Uplay R2 Unlocker v3.0.0
            "DED3A3EA1876E3110D7D87B9A22946B0" // Uplay R2 Unlocker v3.0.1
        ],
        [ResourceIdentifier.Upc64] =
        [
            "7D9A4C12972BAABCB6C181920CC0F19B", // Uplay R2 Unlocker v3.0.0
            "D7FDBFE0FC8D7600FEB8EC0A97713184" // Uplay R2 Unlocker v3.0.1
        ]
    };
}
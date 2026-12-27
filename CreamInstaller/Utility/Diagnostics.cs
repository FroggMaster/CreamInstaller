using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using static CreamInstaller.Utility.NativeImports;

namespace CreamInstaller.Utility;

internal static class Diagnostics
{
    private static string nppPath;

    private static string NppPath
    {
        get
        {
            nppPath ??= Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Notepad++", "", null) as string;
            nppPath ??= Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432NODE\Notepad++", "", null) as string;
            return nppPath;
        }
    }

    internal static string GetNotepadPath()
    {
        string npp = NppPath + @"\notepad++.exe";
        return npp.FileExists() ? npp : Environment.GetFolderPath(Environment.SpecialFolder.Windows) + @"\notepad.exe";
    }

    internal static void OpenFileInNotepad(string path)
    {
        string npp = NppPath + @"\notepad++.exe";
        if (npp.FileExists())
            OpenFileInNotepadPlusPlus(npp, path);
        else
            OpenFileInWindowsNotepad(path);
    }

    private static void OpenFileInNotepadPlusPlus(string npp, string path) =>
        Process.Start(new ProcessStartInfo { FileName = npp, Arguments = path });

    private static void OpenFileInWindowsNotepad(string path) => Process.Start(new ProcessStartInfo
        { FileName = "notepad.exe", Arguments = path });

    internal static void OpenDirectoryInFileExplorer(string path) => Process.Start(new ProcessStartInfo
        { FileName = "explorer.exe", Arguments = path });

    internal static void OpenUrlInInternetBrowser(string url) =>
        Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });

    internal static string ResolvePath(this string path)
    {
        if (path is null || !path.FileExists() && !path.DirectoryExists())
            return null;
        DirectoryInfo info = new(path);
        if (info.Parent is null)
            return info.Name.ToUpperInvariant();
        string parent = ResolvePath(info.Parent.FullName);
        try
        {
            FileSystemInfo[] infos = info.Parent.GetFileSystemInfos(info.Name);
            string name = infos.Length > 0 ? infos[0].Name : info.Name;
            return parent is null ? name : Path.Combine(parent, name);
        }
        catch
        {
            // Fall back to the raw name if the filesystem call fails (e.g. on a slow external drive)
            return parent is null ? info.Name : Path.Combine(parent, info.Name);
        }
    }

    /// <summary>
    /// Resolves the real location of a path, with every junction and symbolic link in it expanded.
    /// A path that is reached through a link still reports the link's location to the file system,
    /// while protection software and the file system itself work on the real location, so the real
    /// location is the one that matters for exclusions and for comparing locations.
    /// </summary>
    /// <param name="path">The path to resolve.</param>
    /// <returns>The resolved path, or the given path when it cannot be resolved.</returns>
    internal static string ResolveFinalPath(this string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return path;
        try
        {
            string full = Path.GetFullPath(path);
            string existing = full;
            List<string> missing = [];
            while (!Directory.Exists(existing) && !File.Exists(existing))
            {
                string parent = Path.GetDirectoryName(existing);
                if (string.IsNullOrEmpty(parent) || parent == existing)
                    return full;
                missing.Insert(0, Path.GetFileName(existing));
                existing = parent;
            }

            string resolved = GetFinalPath(existing);
            if (resolved is null)
                return full;
            return missing.Count == 0 ? resolved : Path.Combine([resolved, .. missing]);
        }
        catch
        {
            // The path cannot be resolved, so the given one is used as it is.
            return path;
        }
    }

    /// <summary>Reads the normalized path of an existing file or directory.</summary>
    private static string GetFinalPath(string path)
    {
        try
        {
            using SafeFileHandle handle = CreateFileW(path, FILE_READ_ATTRIBUTES,
                FILE_SHARE_READ | FILE_SHARE_WRITE | FILE_SHARE_DELETE, nint.Zero, OPEN_EXISTING,
                FILE_FLAG_BACKUP_SEMANTICS, nint.Zero);
            if (handle.IsInvalid)
                return null;

            uint capacity = 512;
            nint buffer = nint.Zero;
            try
            {
                while (true)
                {
                    buffer = Marshal.AllocHGlobal((int)capacity * sizeof(char));
                    uint length = GetFinalPathNameByHandle(handle, buffer, capacity, 0);
                    if (length == 0)
                        return null;
                    if (length < capacity)
                        return NormalizeFinalPath(Marshal.PtrToStringUni(buffer, (int)length) ?? "");
                    // The path does not fit into the buffer, so a larger one is used.
                    Marshal.FreeHGlobal(buffer);
                    buffer = nint.Zero;
                    capacity = length + 1;
                }
            }
            finally
            {
                if (buffer != nint.Zero)
                    Marshal.FreeHGlobal(buffer);
            }
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Removes the extended path prefix that the Windows API returns.</summary>
    private static string NormalizeFinalPath(string path)
    {
        if (path.StartsWith(@"\\?\UNC\", StringComparison.Ordinal))
            return @"\\" + path[8..];
        if (path.StartsWith(@"\\?\", StringComparison.Ordinal))
            return path[4..];
        return path;
    }
}
using System;
using System.Diagnostics;
using System.IO;

namespace CreamInstaller.Utility;

internal static class Diagnostics
{
    internal static string GetNotepadPath()
    {
        // macOS: prefer TextEdit, fall back to `open` in OpenFileInNotepad.
        string textEdit = "/System/Applications/TextEdit.app";
        return Directory.Exists(textEdit) ? textEdit : "open";
    }

    internal static void OpenFileInNotepad(string path)
    {
        // TextEdit is the macOS equivalent of Notepad for plain-text appinfo files.
        string npp = "/Applications/TextEdit.app";
        if (!Directory.Exists(npp))
            npp = "/System/Applications/TextEdit.app";
        if (Directory.Exists(npp))
            Process.Start(new ProcessStartInfo { FileName = "open", Arguments = $"-a \"{npp}\" \"{path}\"" });
        else
            Process.Start(new ProcessStartInfo { FileName = "open", Arguments = $"\"{path}\"" });
    }

    internal static void OpenDirectoryInFileExplorer(string path) =>
        Process.Start(new ProcessStartInfo { FileName = "open", Arguments = $"\"{path}\"" });

    internal static void OpenUrlInInternetBrowser(string url) =>
        Process.Start(new ProcessStartInfo { FileName = "open", Arguments = $"\"{url}\"" });

    internal static string ResolvePath(this string path)
    {
        if (path is null || !path.FileExists() && !path.DirectoryExists())
            return null;
        DirectoryInfo info = new(path);
        if (info.Parent is null)
            return info.Name;
        string parent = ResolvePath(info.Parent.FullName);
        try
        {
            FileSystemInfo[] infos = info.Parent.GetFileSystemInfos(info.Name);
            string name = infos.Length > 0 ? infos[0].Name : info.Name;
            return parent is null ? name : Path.Combine(parent, name);
        }
        catch
        {
            return parent is null ? info.Name : Path.Combine(parent, info.Name);
        }
    }
}

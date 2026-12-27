using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using static CreamInstaller.Resources.Resources;

namespace CreamInstaller.Utility;

internal static partial class NativeImports
{
    internal const uint FILE_READ_ATTRIBUTES = 0x0080;
    internal const uint FILE_SHARE_READ = 0x00000001;
    internal const uint FILE_SHARE_WRITE = 0x00000002;
    internal const uint FILE_SHARE_DELETE = 0x00000004;
    internal const uint OPEN_EXISTING = 3;
    internal const uint FILE_FLAG_BACKUP_SEMANTICS = 0x02000000;

    internal const short SWP_NOACTIVATE = 0x0010;
    internal const short SWP_SHOWWINDOW = 0x0040;
    internal const short SWP_NOMOVE = 0x0002;
    internal const short SWP_NOSIZE = 0x0001;

    internal static readonly nint HWND_NOTOPMOST = new(-2);
    internal static readonly nint HWND_TOPMOST = new(-1);

    [LibraryImport("kernel32.dll", SetLastError = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool GetBinaryType([MarshalAs(UnmanagedType.LPStr)] string lpApplicationName,
        out BinaryType lpBinaryType);

    [LibraryImport("user32.dll", SetLastError = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial void SetWindowPos(nint hWnd, nint hWndInsertAfter, int x, int y, int cx, int cy,
        uint uFlags);

    // Windows theming (scrollbars / dark mode for some controls)
    [LibraryImport("uxtheme.dll", SetLastError = true)]
    internal static partial int SetWindowTheme(nint hWnd, [MarshalAs(UnmanagedType.LPWStr)] string pszSubAppName,
        [MarshalAs(UnmanagedType.LPWStr)] string pszSubIdList);

    /// <summary>Opens a handle to an existing file or directory without requiring read access to its content.</summary>
    [LibraryImport("kernel32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    internal static partial SafeFileHandle CreateFileW(string lpFileName, uint dwDesiredAccess, uint dwShareMode,
        nint lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, nint hTemplateFile);

    /// <summary>
    /// Reads the normalized path of an open handle, with every reparse point resolved. Returns the
    /// length of the path, or the required buffer size when the buffer is too small.
    /// </summary>
    [LibraryImport("kernel32.dll", SetLastError = true, EntryPoint = "GetFinalPathNameByHandleW")]
    internal static partial uint GetFinalPathNameByHandle(SafeFileHandle hFile, nint lpszFilePath, uint cchFilePath,
        uint dwFlags);
}
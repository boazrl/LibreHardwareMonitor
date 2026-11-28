// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at http://mozilla.org/MPL/2.0/.
// Copyright (C) LibreHardwareMonitor and Contributors.
// All Rights Reserved.

using System;
using System.IO;
using System.Runtime.InteropServices;

namespace LibreHardwareMonitor.Interop;

/// <summary>
/// Loads vendor DLLs from the Windows system directory only: never the application directory, the current directory,
/// PATH or any other copy, with the DLL's own imports resolved from the system directory too. Callers keep the module
/// loaded for the process lifetime.
/// </summary>
internal static class SystemLibrary
{
    private const uint LOAD_LIBRARY_SEARCH_SYSTEM32 = 0x00000800;
    private const uint LOAD_WITH_ALTERED_SEARCH_PATH = 0x00000008;
    private const int ERROR_INVALID_PARAMETER = 87;

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "LoadLibraryExW", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, uint dwFlags);

    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern IntPtr GetProcAddressNative(IntPtr module, string procName);

    /// <summary>Returns the module handle, or <see cref="IntPtr.Zero" /> when the DLL is not in the system directory.</summary>
    internal static IntPtr Load(string fileName)
    {
        try
        {
            string path = Path.Combine(Environment.SystemDirectory, fileName);
            IntPtr module = LoadLibraryEx(path, IntPtr.Zero, LOAD_LIBRARY_SEARCH_SYSTEM32);

            // Windows 7 without KB2533623 rejects the flag: the same absolute path, its imports resolved from its folder.
            if (module == IntPtr.Zero && Marshal.GetLastWin32Error() == ERROR_INVALID_PARAMETER)
                module = LoadLibraryEx(path, IntPtr.Zero, LOAD_WITH_ALTERED_SEARCH_PATH);

            return module;
        }
        catch (Exception e) when (e is EntryPointNotFoundException or ArgumentException)
        {
            return IntPtr.Zero;
        }
    }

    internal static IntPtr GetProcAddress(IntPtr module, string procName) => module == IntPtr.Zero ? IntPtr.Zero : GetProcAddressNative(module, procName);
}

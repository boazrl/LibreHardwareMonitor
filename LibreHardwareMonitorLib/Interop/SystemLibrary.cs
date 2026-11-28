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
            return LoadLibraryEx(Path.Combine(Environment.SystemDirectory, fileName), IntPtr.Zero, LOAD_LIBRARY_SEARCH_SYSTEM32);
        }
        catch (Exception e) when (e is EntryPointNotFoundException or ArgumentException)
        {
            return IntPtr.Zero;
        }
    }

    internal static IntPtr GetProcAddress(IntPtr module, string procName) => module == IntPtr.Zero ? IntPtr.Zero : GetProcAddressNative(module, procName);
}

// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at http://mozilla.org/MPL/2.0/.
// Copyright (C) LibreHardwareMonitor and Contributors.
// All Rights Reserved.

using System;

namespace LibreHardwareMonitor.Hardware;

/// <summary>
/// InpOut is disabled in this fork, as Ring0 is.
/// <para>
/// Upstream extracts the InpOut DLL from an embedded resource, writes it to disk, loads it into the host process and
/// lets it install a kernel driver for physical memory access (Ryzen SMU tables, Gigabyte controllers). A host that runs
/// unelevated can never complete that install, so it only paid for the file write and the DLL load. The binaries are no
/// longer embedded; the accessors keep their signatures and report failure, a state callers already handle whenever
/// the driver failed to load.
/// </para>
/// </summary>
internal static class InpOut
{
    public static bool IsOpen => false;

    public static bool Open()
    {
        return false;
    }

    public static void Close()
    { }

    public static byte[] ReadMemory(IntPtr baseAddress, uint size)
    {
        return null;
    }

    public static bool WriteMemory(IntPtr baseAddress, byte value)
    {
        return false;
    }

    public static IntPtr MapMemory(IntPtr baseAddress, uint size, out IntPtr handle)
    {
        handle = IntPtr.Zero;
        return IntPtr.Zero;
    }

    public static bool UnmapMemory(IntPtr handle, IntPtr address)
    {
        return false;
    }
}

// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at http://mozilla.org/MPL/2.0/.
// Copyright (C) LibreHardwareMonitor and Contributors.
// Partial Copyright (C) Michael Möller <mmoeller@openhardwaremonitor.org> and Contributors.
// All Rights Reserved.

namespace LibreHardwareMonitor.Hardware;

/// <summary>
/// Ring0 is disabled in the Control-hub fork.
/// <para>
/// Upstream extracts the WinRing0 kernel driver from an embedded resource, writes it next to
/// the host executable and installs it as a service. Windows Defender detects the extracted
/// file as VulnerableDriver:WinNT/Winring0. This library is consumed only by the Overwolf
/// plugin, which runs unelevated in the renderer and can never complete that install, and
/// every elevated reading the product actually ships comes from the HWiNFO-backed system
/// service instead.
/// </para>
/// <para>
/// The driver binaries are no longer embedded in this assembly and the KernelDriver service
/// plumbing is gone, so there is nothing to extract, install or clean up. The accessors below
/// keep their upstream signatures and report failure, which is exactly the state callers
/// already handled whenever the driver failed to load.
/// </para>
/// </summary>
internal static class Ring0
{
    public static bool IsOpen => false;

    public static void Open()
    { }

    public static void Close()
    { }

    public static string GetReport()
    {
        return null;
    }

    public static bool ReadMsr(uint index, out uint eax, out uint edx)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public static bool ReadMsr(uint index, out uint eax, out uint edx, GroupAffinity affinity)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public static bool WriteMsr(uint index, uint eax, uint edx)
    {
        return false;
    }

    public static byte ReadIoPort(uint port)
    {
        return 0;
    }

    public static void WriteIoPort(uint port, byte value)
    { }

    public static uint GetPciAddress(byte bus, byte device, byte function)
    {
        return (uint)(((bus & 0xFF) << 8) | ((device & 0x1F) << 3) | (function & 7));
    }

    public static bool ReadPciConfig(uint pciAddress, uint regAddress, out uint value)
    {
        value = 0;
        return false;
    }

    public static bool WritePciConfig(uint pciAddress, uint regAddress, uint value)
    {
        return false;
    }

    public static bool ReadMemory<T>(ulong address, ref T buffer)
    {
        return false;
    }

    public static bool ReadMemory<T>(ulong address, ref T[] buffer)
    {
        return false;
    }
}

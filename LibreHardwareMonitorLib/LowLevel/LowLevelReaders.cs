// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at http://mozilla.org/MPL/2.0/.
// Copyright (C) LibreHardwareMonitor and Contributors.
// All Rights Reserved.

using LibreHardwareMonitor.Hardware;

namespace LibreHardwareMonitor.LowLevel;

// This build has no kernel-mode access of any kind: no driver, no device handle, no I/O control codes, no driver
// modules embedded or extracted. Upstream reads MSRs, SMN/SMU registers, LPC/EC ports and SMBus through a kernel driver;
// here the readers below keep the members the hardware classes call, and every one reports "not available": reads
// return false (and leave thread affinity alone) or zero, writes do nothing. Sensors that need these reads stay empty,
// as they do on a system without the driver.

/// <summary>Model-specific registers on Intel CPUs. Not available in this build.</summary>
public class IntelMsr
{
    public bool IsLoaded => false;

    public bool ReadMsr(uint index, out ulong value)
    {
        value = 0;
        return false;
    }

    public bool ReadMsr(uint index, out uint eax, out uint edx)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public bool ReadMsr(uint index, out uint eax, out uint edx, GroupAffinity affinity)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public void Close() { }
}

/// <summary>MSRs and thermal trip state on AMD family 0Fh CPUs. Not available in this build.</summary>
public class AmdFamily0F
{
    public bool IsLoaded => false;

    public bool ReadMsr(uint index, out uint eax, out uint edx)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public bool ReadMsr(uint index, out uint eax, out uint edx, GroupAffinity affinity)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public uint GetThermtrip(int cpuIndex, uint coreIndex) => 0;

    public void Close() { }
}

/// <summary>MSRs, SMU and miscellaneous control registers on AMD family 10h-16h CPUs. Not available in this build.</summary>
public class AmdFamily10
{
    public bool IsLoaded => false;

    public void MeasureTscMultiplier(out long ctrPerTick, out long cofVid)
    {
        ctrPerTick = 0;
        cofVid = 0;
    }

    public bool HaveCstateResidencyInfo() => false;

    public byte[] ReadCstateResidency() => new byte[2];

    public uint ReadMiscCtl(int cpu, uint offset) => 0;

    public uint ReadSmu(uint offset) => 0;

    public bool ReadMsr(uint index, out uint eax, out uint edx)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public bool ReadMsr(uint index, out uint eax, out uint edx, GroupAffinity affinity)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public void Close() { }
}

/// <summary>MSRs and SMN registers on AMD Zen CPUs. Not available in this build.</summary>
public class AmdFamily17
{
    public bool IsLoaded => false;

    public uint ReadSmn(uint offset) => 0;

    public bool ReadMsr(uint index, out uint eax, out uint edx)
    {
        eax = 0;
        edx = 0;
        return false;
    }

    public bool ReadMsr(uint index, out ulong eaxedx)
    {
        eaxedx = 0;
        return false;
    }

    public void Close() { }
}

/// <summary>The Ryzen SMU (power management table). Not available in this build.</summary>
public class RyzenSmu
{
    public bool IsLoaded => false;

    public uint GetSmuVersion() => 0;

    public long GetCodeName() => 0;

    public long[] ReadPmTable(int size) => new long[size < 0 ? 0 : size];

    public void UpdatePmTable() { }

    public void ResolvePmTable(out uint version, out uint tableBase)
    {
        version = 0;
        tableBase = 0;
    }

    public void Close() { }
}

/// <summary>LPC Super I/O ports. Not available in this build.</summary>
internal class LpcIo
{
    public void SelectSlot(int slot) { }

    public void FindBars() { }

    public byte ReadPort(ushort port) => 0;

    public void WritePort(ushort port, byte value) { }

    public byte ReadByte(byte register) => 0;

    public ushort ReadWord(byte register) => 0;

    public void WriteByte(byte register, byte value) { }

    public void Close() { }
}

/// <summary>The ACPI embedded controller's ports. Not available in this build.</summary>
public class LpcAcpiEc
{
    public byte ReadPort(byte port) => 0;

    public void WritePort(byte port, byte value) { }

    public void Close() { }
}

/// <summary>The ChromeOS embedded controller. Not available in this build.</summary>
public class LpcCrOSEc
{
    public byte[] EcCommand(int version, int command, int outsize, int insize, byte[] data) => new byte[insize < 0 ? 0 : insize];

    public byte[] ReadMemmap(byte offset, byte bytes) => new byte[bytes];

    public void Close() { }
}

public enum MMIOState
{
    Unknown = -999,

    MMIO_Original = -1,
    MMIO_Disabled = 0,
    MMIO_Enabled2E = 1,
    MMIO_Enabled4E = 2,
    MMIO_EnabledBoth = 3
}

public struct MMIOMapping
{
    public int Index;
    public long BaseAddress;
    public long SuperIoSize;
    public long ChipId;
}

/// <summary>Super I/O memory-mapped access through the ISA bridge. Not available in this build.</summary>
public class IsaBridgeEc
{
    public bool FindSuperIoMMIO(out MMIOMapping firstMmio, out MMIOMapping secondMmio)
    {
        firstMmio = default;
        secondMmio = default;
        return false;
    }

    public bool ReadMmio(long superIoIndex, long offset, long size, out byte value)
    {
        value = 0;
        return false;
    }

    public bool WriteMmio(long superIoIndex, long offset, long size, byte value) => false;

    public bool Map() => false;

    public bool Unmap() => false;

    public bool GetOriginalState(out MMIOState state)
    {
        state = MMIOState.Unknown;
        return false;
    }

    public bool TryGetCurrentState(out MMIOState state)
    {
        state = MMIOState.Unknown;
        return false;
    }

    public bool TrySetState(MMIOState state) => false;

    public void Close() { }
}

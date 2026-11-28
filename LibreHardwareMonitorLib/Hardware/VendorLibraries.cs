// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at http://mozilla.org/MPL/2.0/.
// Copyright (C) LibreHardwareMonitor and Contributors.
// All Rights Reserved.

using System;
using System.Threading;

namespace LibreHardwareMonitor.Hardware;

/// <summary>
/// A native library that LibreHardwareMonitor calls into, in the host's own process.
/// </summary>
public enum VendorLibrary : byte
{
    /// <summary>Not a vendor library (the host's own steps).</summary>
    None = 0,

    /// <summary>NVIDIA NvAPI (nvapi64.dll / nvapi.dll).</summary>
    NvApi = 1,

    /// <summary>NVIDIA Management Library (nvml.dll).</summary>
    Nvml = 2,

    /// <summary>AMD Display Library (atiadlxx.dll).</summary>
    Adl = 3,

    /// <summary>Windows display adapter queries (D3DKMT in gdi32.dll, device lists in cfgmgr32.dll).</summary>
    D3dkmt = 4,

    /// <summary>CPU readers (CPUID and the per-CPU code paths; no vendor DLL).</summary>
    Cpu = 5,

    /// <summary>Intel Graphics Control Library (ControlLib.dll). Off by default: the DLL is not loaded unless enabled.</summary>
    Igcl = 6
}

/// <summary>
/// The kind of native step a <see cref="VendorLibraries.CallHandler" /> notification is about.
/// </summary>
public enum VendorStep : byte
{
    /// <summary>Loading and initializing the library.</summary>
    Init = 1,

    /// <summary>Listing the library's devices.</summary>
    Enumerate = 2,

    /// <summary>Opening one device (its constructor).</summary>
    Open = 3,

    /// <summary>Polling one device (its <see cref="IHardware.Update" />).</summary>
    Update = 4,

    /// <summary>Closing one device, or shutting the library down.</summary>
    Close = 5
}

/// <summary>
/// Raised right before (<paramref name="entering" /> = true) and right after (false) a native step.
/// </summary>
/// <param name="library">The library the step calls into.</param>
/// <param name="step">The kind of step.</param>
/// <param name="device">The library's own device index, or -1 for a library-wide step.</param>
/// <param name="entering">True before the step, false after it (also when it threw).</param>
public delegate void VendorCallHandler(VendorLibrary library, VendorStep step, int device, bool entering);

/// <summary>
/// Diagnostics and switches for the native vendor libraries LibreHardwareMonitor calls into.
/// <para>
/// <see cref="CallHandler" /> lets a host record which native step is running, for example to tell after a process
/// crash which library it died in. <see cref="SetEnabled" /> lets a host skip one library entirely, for example on a
/// machine where it is known to fail.
/// </para>
/// </summary>
public static class VendorLibraries
{
    private const int LibraryCount = 7;

    private static readonly bool[] _enabled = { true, true, true, true, true, true, false };

    private static VendorCallHandler _callHandler;

    /// <summary>
    /// Gets or sets the handler raised before and after each native step (library initialization, device enumeration,
    /// device open, device update, close). Steps nest: a device update may contain a nested display-adapter query.
    /// <para>
    /// The handler runs on the calling thread, inside LibreHardwareMonitor's own locks and the host's: it must not
    /// block, must not call back into LibreHardwareMonitor, and should not allocate. Exceptions it throws are
    /// swallowed. When it is null, each step costs one field read.
    /// </para>
    /// </summary>
    public static VendorCallHandler CallHandler
    {
        get => Volatile.Read(ref _callHandler);
        set => Volatile.Write(ref _callHandler, value);
    }

    /// <summary>
    /// Returns whether the library may be used. All libraries are enabled by default except <see cref="VendorLibrary.Igcl" />.
    /// </summary>
    public static bool IsEnabled(VendorLibrary library)
    {
        int i = (int)library;
        return i > 0 && i < LibraryCount && Volatile.Read(ref _enabled[i]);
    }

    /// <summary>
    /// Enables or disables a library. A disabled library is treated as absent: its devices are not listed and its DLL is
    /// not loaded, unless it already was. Set it before <see cref="Computer.Open" />; a change takes effect at the next
    /// open. <see cref="VendorLibrary.None" /> cannot be switched.
    /// </summary>
    public static void SetEnabled(VendorLibrary library, bool enabled)
    {
        int i = (int)library;
        if (i > 0 && i < LibraryCount)
            Volatile.Write(ref _enabled[i], enabled);
    }

    /// <summary>
    /// Marks the start of a native step; dispose the result (with <c>using</c>) to mark its end.
    /// </summary>
    internal static Scope Enter(VendorLibrary library, VendorStep step, int device = -1)
    {
        VendorCallHandler handler = Volatile.Read(ref _callHandler);
        if (handler == null)
            return default;

        Raise(handler, library, step, device, true);
        return new Scope(handler, library, step, device);
    }

    private static void Raise(VendorCallHandler handler, VendorLibrary library, VendorStep step, int device, bool entering)
    {
        try
        {
            handler(library, step, device, entering);
        }
        catch
        {
            // A diagnostics subscriber must never break a reading.
        }
    }

    /// <summary>
    /// The end of a native step, raised to the same handler that saw its start.
    /// </summary>
    internal readonly struct Scope : IDisposable
    {
        private readonly VendorCallHandler _handler;
        private readonly VendorLibrary _library;
        private readonly VendorStep _step;
        private readonly int _device;

        internal Scope(VendorCallHandler handler, VendorLibrary library, VendorStep step, int device)
        {
            _handler = handler;
            _library = library;
            _step = step;
            _device = device;
        }

        public void Dispose()
        {
            if (_handler != null)
                Raise(_handler, _library, _step, _device, false);
        }
    }
}

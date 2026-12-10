// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;

namespace LabMate;

sealed class RawKeys : NativeWindow, IDisposable
{
    static readonly Dictionary<int, DateTime> down = [];
    static readonly object gate = new();

        public static event Action<int>? Pressed;

        public static DateTime LastEvent { get; private set; }

    public RawKeys()
    {
        CreateHandle(new CreateParams { Parent = new IntPtr(-3) });
        Failed = !Listen(true);
    }

    public bool Failed { get; }

        public bool Listen(bool on)
    {
        var device = on
            ? new RawInputDevice { UsagePage = 0x01, Usage = 0x06, Flags = 0x100 , Target = Handle }
            : new RawInputDevice { UsagePage = 0x01, Usage = 0x06, Flags = 0x1 , Target = IntPtr.Zero };
        var done = RegisterRawInputDevices([device], 1, (uint)Marshal.SizeOf<RawInputDevice>());
        if (!on)
        {
            lock (gate)
            {
                down.Clear();
            }
        }
        return done;
    }

        public static bool IsDown(int vkey)
    {
        lock (gate)
        {

            bool Held(int k) => down.TryGetValue(k, out var at) && (DateTime.UtcNow - at).TotalSeconds < 1.5;
            return vkey switch
            {
                0x11 => Held(0x11) || Held(0xA2) || Held(0xA3),
                0x10 => Held(0x10) || Held(0xA0) || Held(0xA1),
                0x12 => Held(0x12) || Held(0xA4) || Held(0xA5),
                _ => Held(vkey),
            };
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x00FF)
        {
            uint size = 0;
            var header = (uint)Marshal.SizeOf<RawInputHeader>();
            _ = GetRawInputData(m.LParam, 0x10000003 , IntPtr.Zero, ref size, header);
            if (size > 0)
            {
                var buffer = Marshal.AllocHGlobal((int)size);
                try
                {
                    if (GetRawInputData(m.LParam, 0x10000003, buffer, ref size, header) == size)
                    {
                        var head = Marshal.PtrToStructure<RawInputHeader>(buffer);
                        if (head.Type == 1)
                        {
                            var key = Marshal.PtrToStructure<RawKeyboard>(buffer + (int)header);
                            var fresh = false;
                            lock (gate)
                            {
                                if ((key.Flags & 1) == 0)
                                {
                                    fresh = !down.ContainsKey(key.VKey);
                                    down[key.VKey] = DateTime.UtcNow;
                                }
                                else
                                {
                                    down.Remove(key.VKey);
                                }
                                LastEvent = DateTime.UtcNow;
                            }
                            if (fresh)
                            {
                                Pressed?.Invoke(key.VKey);
                            }
                        }
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                }
            }
        }
        base.WndProc(ref m);
    }

    public void Dispose() => DestroyHandle();

    [StructLayout(LayoutKind.Sequential)]
    struct RawInputDevice
    {
        public ushort UsagePage;
        public ushort Usage;
        public uint Flags;
        public IntPtr Target;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct RawInputHeader
    {
        public uint Type;
        public uint Size;
        public IntPtr Device;
        public IntPtr WParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct RawKeyboard
    {
        public ushort MakeCode;
        public ushort Flags;
        public ushort Reserved;
        public ushort VKey;
        public uint Message;
        public uint ExtraInformation;
    }

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint count, uint size);

    [DllImport("user32.dll")]
    static extern uint GetRawInputData(IntPtr rawInput, uint command, IntPtr data, ref uint size, uint headerSize);
}

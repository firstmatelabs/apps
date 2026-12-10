// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Threading;

namespace LabMate;

static class FmRawMouse
{
        public static event Action<string>? Act;

    public static bool Running { get; private set; }

    public static void Start()
    {
        if (Running)
        {
            return;
        }
        Running = true;
        var t = new Thread(() =>
        {
            using var w = new Sink();
            if (!w.Ok)
            {
                Running = false;
                return;
            }
            Application.Run();
        })
        { IsBackground = true, Name = "Mouse buttons (raw input)" };
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
    }

    sealed class Sink : NativeWindow, IDisposable
    {
        public bool Ok { get; }

        public Sink()
        {
            CreateHandle(new CreateParams { Parent = new IntPtr(-3) });
            var device = new RawInputDevice { UsagePage = 0x01, Usage = 0x02, Flags = 0x100 , Target = Handle };
            Ok = RegisterRawInputDevices([device], 1, (uint)Marshal.SizeOf<RawInputDevice>());
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x00FF)
            {
                try
                {
                    Read(m.LParam);
                }
                catch (Exception e) when (e is ArgumentException or InvalidOperationException)
                {
                }
            }
            base.WndProc(ref m);
        }

        static void Read(IntPtr handle)
        {
            uint size = 0;
            var header = (uint)Marshal.SizeOf<RawInputHeader>();
            _ = GetRawInputData(handle, 0x10000003 , IntPtr.Zero, ref size, header);
            if (size == 0)
            {
                return;
            }
            var buffer = Marshal.AllocHGlobal((int)size);
            try
            {
                if (GetRawInputData(handle, 0x10000003, buffer, ref size, header) != size)
                {
                    return;
                }
                var head = Marshal.PtrToStructure<RawInputHeader>(buffer);
                if (head.Type != 0)
                {
                    return;
                }

                var flags = (ushort)Marshal.ReadInt16(buffer + (int)header + 4);
                var data = Marshal.ReadInt16(buffer + (int)header + 6);
                if (flags == 0)
                {
                    return;
                }
                void Say(string what) => Act?.Invoke(what);
                if ((flags & 0x0001) != 0) Say("left down");
                if ((flags & 0x0002) != 0) Say("left up");
                if ((flags & 0x0004) != 0) Say("right down");
                if ((flags & 0x0008) != 0) Say("right up");
                if ((flags & 0x0010) != 0) Say("middle down");
                if ((flags & 0x0020) != 0) Say("middle up");
                if ((flags & 0x0040) != 0 || (flags & 0x0100) != 0) Say("x down");
                if ((flags & 0x0400) != 0) Say(data > 0 ? "wheel up" : "wheel down");
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        public void Dispose() => DestroyHandle();
    }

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

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint count, uint size);

    [DllImport("user32.dll")]
    static extern uint GetRawInputData(IntPtr rawInput, uint command, IntPtr data, ref uint size, uint headerSize);
}

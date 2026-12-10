// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

static class FmHdr
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    struct Header { public int Type; public int Size; public long Adapter; public uint Id; }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    struct Colour { public Header H; public uint Flags; public uint Encoding; public uint Bits; }

    [StructLayout(LayoutKind.Sequential, Pack = 4, CharSet = CharSet.Unicode)]
    struct Source { public Header H; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name; }

    [DllImport("user32.dll")] static extern int GetDisplayConfigBufferSizes(uint flags, out uint paths, out uint modes);
    [DllImport("user32.dll")] static extern int QueryDisplayConfig(uint flags, ref uint paths, byte[] path, ref uint modes, byte[] mode, IntPtr id);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo")] static extern int Ask(ref Colour c);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo")] static extern int Ask(ref Nits n);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo", CharSet = CharSet.Unicode)] static extern int Ask(ref Source s);

        public static List<(string Screen, bool On, int Nits)> Read()
    {
        const int PathSize = 72, ModeSize = 64, TargetAt = 20;
        var got = new List<(string, bool, int)>();
        if (GetDisplayConfigBufferSizes(2, out var np, out var nm) != 0)
        {
            return got;
        }
        var paths = new byte[np * PathSize];
        var modes = new byte[nm * ModeSize];
        if (QueryDisplayConfig(2, ref np, paths, ref nm, modes, IntPtr.Zero) != 0)
        {
            return got;
        }
        for (var i = 0; i < np; i++)
        {
            var at = i * PathSize;
            var src = new Source { H = new Header { Type = 1, Size = Marshal.SizeOf<Source>(), Adapter = BitConverter.ToInt64(paths, at), Id = BitConverter.ToUInt32(paths, at + 8) } };
            var name = Ask(ref src) == 0 ? src.Name : "?";
            var (adapter, id) = (BitConverter.ToInt64(paths, at + TargetAt), BitConverter.ToUInt32(paths, at + TargetAt + 8));
            var hdr = new Colour { H = new Header { Type = 9, Size = Marshal.SizeOf<Colour>(), Adapter = adapter, Id = id } };
            var on = Ask(ref hdr) == 0 && (hdr.Flags & 2) != 0;
            var white = new Nits { H = new Header { Type = 11, Size = Marshal.SizeOf<Nits>(), Adapter = adapter, Id = id } };
            got.Add((name, on, Ask(ref white) == 0 ? (int)(white.Level * 80 / 1000) : 0));
        }
        return got;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    struct Nits { public Header H; public uint Level; }

    public static string Say()
    {
        try
        {
            var l = Read();
            return l.Count == 0 ? "HDR: not known" : "HDR: " + string.Join("; ", l.Select(x => $"{x.Screen} {(x.On ? "ON" : "off")}{(x.Nits > 0 ? $", SDR brightness {x.Nits} nits" : "")}"));
        }
        catch (Exception e) when (e is ExternalException or ArgumentException or EntryPointNotFoundException)
        {
            return "HDR: not known (" + e.GetType().Name + ")";
        }
    }

        public static void Undo(Bitmap b, double gain) => Map(b, i => i < 225 ? Times(i, 1 / gain) : Times(225, 1 / gain) + ((255 - Times(225, 1 / gain)) * (i - 225) / 30.0));

        public static void Brighten(Bitmap b, double gain) => Map(b, i => Times(i, gain));

    static double Times(int i, double k)
    {
        var v = i / 255.0;
        var l = Math.Min(1, k * (v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4)));
        return 255 * (l <= 0.0031308 ? l * 12.92 : (1.055 * Math.Pow(l, 1 / 2.4)) - 0.055);
    }

    static void Map(Bitmap b, Func<int, double> to)
    {
        var lut = Enumerable.Range(0, 256).Select(i => (byte)Math.Round(to(i))).ToArray();
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        try
        {
            var row = new byte[b.Width * 3];
            for (var y = 0; y < b.Height; y++)
            {
                Marshal.Copy(d.Scan0 + (y * d.Stride), row, 0, row.Length);
                for (var x = 0; x < row.Length; x++)
                {
                    row[x] = lut[row[x]];
                }
                Marshal.Copy(row, 0, d.Scan0 + (y * d.Stride), row.Length);
            }
        }
        finally
        {
            b.UnlockBits(d);
        }
    }
}

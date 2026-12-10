// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

static unsafe class FmGrab
{
    [DllImport("dxgi.dll")] static extern int CreateDXGIFactory1(in Guid iid, out nint f);
    [DllImport("d3d11.dll")] static extern int D3D11CreateDevice(nint adapter, int type, nint sw, uint flags, nint levels, uint n, uint sdk, out nint dev, out int level, out nint ctx);

    [StructLayout(LayoutKind.Sequential)] struct TexDesc { public uint W, H, Mips, Layers, Format, Samples, Quality, Usage, Bind, Cpu, Misc; }
    [StructLayout(LayoutKind.Sequential)] struct Box3 { public uint L, T, F, R, B, K; }
    [StructLayout(LayoutKind.Sequential)] struct Mapped { public byte* P; public uint Row, Depth; }
    [StructLayout(LayoutKind.Sequential)] struct ChainDesc { public uint W, H, Format; public int Stereo; public uint Samples, Quality, Usage, Count, Scaling, Effect, Alpha, Flags; }

    static readonly Guid Factory2 = new("50c83a1c-e072-4c48-87b0-3630fa36a6d0"), Output1 = new("00cddea8-939b-4b83-a340-a685226666cc"), Texture = new("6f15aaf2-d208-4e89-9ab4-489535d34f9c");
    static readonly object Gate = new();
    static nint dev, ctx, outp;
    static Rectangle at;
    static uint turned;

    static void** V(nint o) => *(void***)o;

    static nint As(nint o, Guid g)
    {
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(o, in g, out var r));
        return r;
    }

    static void Free(ref nint o)
    {
        if (o != 0)
        {
            Marshal.Release(o);
            o = 0;
        }
    }

    static void Close()
    {
        Free(ref outp);
        Free(ref ctx);
        Free(ref dev);
    }

        static bool Open(Rectangle area)
    {
        if (outp != 0 && at.Contains(area))
        {
            return turned <= 1;
        }
        Close();
        nint fac = 0;
        try
        {
            Marshal.ThrowExceptionForHR(CreateDXGIFactory1(in Factory2, out fac));
            var desc = stackalloc byte[256];
            for (uint a = 0; ; a++)
            {
                nint ad = 0;
                if (((delegate* unmanaged<nint, uint, nint*, int>)V(fac)[7])(fac, a, &ad) < 0)
                {
                    return false;
                }
                try
                {
                    for (uint o = 0; ; o++)
                    {
                        nint ou = 0;
                        if (((delegate* unmanaged<nint, uint, nint*, int>)V(ad)[7])(ad, o, &ou) < 0)
                        {
                            break;
                        }
                        try
                        {

                            if (((delegate* unmanaged<nint, byte*, int>)V(ou)[7])(ou, desc) < 0)
                            {
                                continue;
                            }
                            var r = (int*)(desc + 64);
                            var place = Rectangle.FromLTRB(r[0], r[1], r[2], r[3]);
                            if (r[4] == 0 || !place.Contains(area))
                            {
                                continue;
                            }
                            Marshal.ThrowExceptionForHR(D3D11CreateDevice(ad, 0, 0, 0x20, 0, 0, 7, out dev, out _, out ctx));
                            outp = As(ou, Output1);
                            (at, turned) = (place, (uint)r[5]);
                            return turned <= 1;
                        }
                        finally
                        {
                            Free(ref ou);
                        }
                    }
                }
                finally
                {
                    Free(ref ad);
                }
            }
        }
        finally
        {
            Free(ref fac);
        }
    }

        public static List<Bitmap>? Take(IReadOnlyList<Rectangle> parts, out string why)
    {
        why = "";
        if (parts.Count == 0)
        {
            return [];
        }
        lock (Gate)
        {
            nint dup = 0, res = 0, tex = 0;
            var held = false;
            var tmp = new List<nint>();
            var got = new List<Bitmap>();
            try
            {
                var all = parts.Aggregate(Rectangle.Union);
                if (!Open(all))
                {
                    why = $"the area {all.Left},{all.Top} to {all.Right},{all.Bottom} isn't on one upright screen";
                    return null;
                }
                Marshal.ThrowExceptionForHR(((delegate* unmanaged<nint, nint, nint*, int>)V(outp)[22])(outp, dev, &dup));
                var info = stackalloc byte[64];
                for (var n = 0; ; n++)
                {
                    Marshal.ThrowExceptionForHR(((delegate* unmanaged<nint, uint, byte*, nint*, int>)V(dup)[8])(dup, 80, info, &res));
                    held = true;
                    if (*(long*)info != 0)
                    {
                        break;
                    }
                    Free(ref res);
                    _ = ((delegate* unmanaged<nint, int>)V(dup)[14])(dup);
                    held = false;
                    if (n >= 5)
                    {
                        why = "no frame came";
                        return null;
                    }
                }
                tex = As(res, Texture);
                TexDesc full;
                ((delegate* unmanaged<nint, TexDesc*, void>)V(tex)[10])(tex, &full);
                if (full.Format != 87 || full.W != at.Width || full.H != at.Height)
                {
                    why = $"a {full.W}x{full.H} frame of kind {full.Format}";
                    Close();
                    return null;
                }
                foreach (var b in parts)
                {
                    var d = new TexDesc { W = (uint)b.Width, H = (uint)b.Height, Mips = 1, Layers = 1, Format = 87, Samples = 1, Usage = 3, Cpu = 0x20000 };
                    nint s = 0;
                    Marshal.ThrowExceptionForHR(((delegate* unmanaged<nint, TexDesc*, nint, nint*, int>)V(dev)[5])(dev, &d, 0, &s));
                    tmp.Add(s);
                    var x = new Box3 { L = (uint)(b.X - at.X), T = (uint)(b.Y - at.Y), R = (uint)(b.Right - at.X), B = (uint)(b.Bottom - at.Y), K = 1 };
                    ((delegate* unmanaged<nint, nint, uint, uint, uint, uint, nint, uint, Box3*, void>)V(ctx)[46])(ctx, s, 0, 0, 0, 0, tex, 0, &x);
                }
                for (var i = 0; i < parts.Count; i++)
                {
                    Mapped m;
                    Marshal.ThrowExceptionForHR(((delegate* unmanaged<nint, nint, uint, uint, uint, Mapped*, int>)V(ctx)[14])(ctx, tmp[i], 0, 1, 0, &m));
                    try
                    {
                        got.Add(Copy(m, parts[i].Width, parts[i].Height));
                    }
                    finally
                    {
                        ((delegate* unmanaged<nint, nint, uint, void>)V(ctx)[15])(ctx, tmp[i], 0);
                    }
                }
                return got;
            }
            catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException or UnauthorizedAccessException or NotImplementedException or InvalidCastException or DllNotFoundException or EntryPointNotFoundException or OutOfMemoryException or TimeoutException or IOException)
            {
                why = $"{e.GetType().Name} {e.HResult:x}";
                got.ForEach(x => x.Dispose());
                Close();
                return null;
            }
            finally
            {
                foreach (var t in tmp)
                {
                    Marshal.Release(t);
                }
                Free(ref tex);
                Free(ref res);
                if (held)
                {
                    _ = ((delegate* unmanaged<nint, int>)V(dup)[14])(dup);
                }
                Free(ref dup);
                if (ctx != 0)
                {
                    ((delegate* unmanaged<nint, void>)V(ctx)[111])(ctx);
                }
            }
        }
    }

    static Bitmap Copy(Mapped m, int w, int h)
    {
        var pic = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        var d = pic.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
        for (var y = 0; y < h; y++)
        {
            var s = m.P + ((long)y * m.Row);
            var t = (byte*)d.Scan0 + ((long)y * d.Stride);
            for (var x = 0; x < w; x++, s += 4, t += 3)
            {
                *(ushort*)t = *(ushort*)s;
                t[2] = s[2];
            }
        }
        pic.UnlockBits(d);
        return pic;
    }

}

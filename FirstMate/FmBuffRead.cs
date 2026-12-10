// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

static class FmBuffRead
{
    const int H = 536, W = 60, Top = 36, Rows = 100, N = 31, X0 = 6;

    public static Rectangle Box(Rectangle g) => new(g.Left, g.Top + (int)Math.Round(Top * g.Height / (double)H), (int)Math.Ceiling(W * g.Height / (double)H), (int)Math.Ceiling(Rows * g.Height / (double)H));

        public static (double Two, double Three, string Why) Read(Bitmap b)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        byte[] px;
        int stride;
        try
        {
            stride = d.Stride;
            px = new byte[stride * b.Height];
            Marshal.Copy(d.Scan0, px, 0, px.Length);
        }
        finally
        {
            b.UnlockBits(d);
        }
        var c = new int[Rows, W, 3];
        double sx = b.Width / (double)W, sy = b.Height / (double)Rows;
        for (var y = 0; y < Rows; y++)
        {
            for (var x = 0; x < W; x++)
            {
                int x0 = (int)(x * sx), x1 = Math.Max(x0 + 1, (int)((x + 1) * sx)), y0 = (int)(y * sy), y1 = Math.Max(y0 + 1, (int)((y + 1) * sy)), n = 0, r = 0, g = 0, bl = 0;
                for (var yy = y0; yy < y1 && yy < b.Height; yy++)
                {
                    for (var xx = x0; xx < x1 && xx < b.Width; xx++, n++)
                    {
                        var i = (yy * stride) + (xx * 3);
                        bl += px[i];
                        g += px[i + 1];
                        r += px[i + 2];
                    }
                }
                n = Math.Max(1, n);
                (c[y, x, 0], c[y, x, 1], c[y, x, 2]) = (r / n, g / n, bl / n);
            }
        }
        var two = Slot(c, 46 - Top);
        var three = Slot(c, 90 - Top);
        return (two.S, three.S, $"row 2 {two.Why}, row 3 {three.Why}");
    }

    static bool Is(int kind, int[,,] c, int y, int x)
    {
        int r = c[y, x, 0], g = c[y, x, 1], b = c[y, x, 2];
        return kind switch
        {
            0 => r > 45 && r > (1.35 * Math.Max(g, b)) + 5,
            1 => r > 60 && b > 70 && g < 0.8 * Math.Min(r, b),
            _ => r > 90 && g > 80 && b < 0.72 * Math.Min(r, g),
        };
    }

    static (double S, string Why) Slot(int[,,] c, int at)
    {
        (double S, string Why) best = (0, "none");
        double Lum(int y, int x) => (c[y, x, 0] + c[y, x, 1] + c[y, x, 2]) / 3.0;
        for (var y = at - 1; y <= at + 2; y++)
        {
            if (y < 6 || y + N + 1 >= Rows)
            {
                continue;
            }

            var e = new double[4];
            for (var i = 3; i < N - 3; i++)
            {
                void Add(int k, double outside, double frame) => e[k] += Math.Abs(frame - outside) > 7 ? Math.Sign(frame - outside) : 0;
                Add(0, Lum(y - 2, X0 + i), Math.Max(Lum(y, X0 + i), Lum(y + 1, X0 + i)));
                Add(1, Lum(y + N + 1, X0 + i), Math.Max(Lum(y + N - 1, X0 + i), Lum(y + N - 2, X0 + i)));
                Add(2, Lum(y + i, X0 - 3), Math.Max(Lum(y + i, X0), Lum(y + i, X0 + 1)));
                Add(3, Lum(y + i, X0 + N + 2), Math.Max(Lum(y + i, X0 + N - 1), Lum(y + i, X0 + N)));
            }
            var edge = e.Select(v => Math.Abs(v) / (N - 6)).Order().ElementAt(1);
            if (edge < 0.62)
            {
                continue;
            }
            for (var kind = 0; kind < 3; kind++)
            {
                var s = new double[4];
                for (var i = 4; i < N - 4; i++)
                {
                    bool a0 = false, a1 = false, a2 = false, a3 = false;
                    for (var t = 0; t < 6; t++)
                    {
                        a0 |= Is(kind, c, y + t, X0 + i);
                        a1 |= Is(kind, c, y + N - 1 - t, X0 + i);
                        a2 |= Is(kind, c, y + i, X0 + t);
                        a3 |= Is(kind, c, y + i, X0 + N - 1 - t);
                    }
                    s[0] += a0 ? 1 : 0;
                    s[1] += a1 ? 1 : 0;
                    s[2] += a2 ? 1 : 0;
                    s[3] += a3 ? 1 : 0;
                }
                double right = 0, over = 0;
                for (var i = 3; i < N - 3; i++)
                {
                    for (var t = 0; t < 4; t++)
                    {
                        right += Is(kind, c, y + i, X0 + N + 2 + t) ? 1 : 0;
                        over += Is(kind, c, y - 6 + t, X0 + i) ? 1 : 0;
                    }
                }
                var v = s.Select(q => q / (N - 8)).Order().ToArray();
                var col = (v[1] * 0.7) + (v[0] * 0.3) - (Math.Max(right, over) / ((N - 6) * 4));
                if (col >= (kind == 2 ? 0.6 : 0.33) && col + edge > best.S)
                {
                    best = (col + edge, $"{(kind == 0 ? "red" : kind == 1 ? "purple" : "yellow")} {col:0.00}+{edge:0.00}");
                }
            }
        }
        return best;
    }
}

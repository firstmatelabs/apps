// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

static class FmPlus
{
    sealed record Pic(int W, int H, byte[] V);

    static readonly Pic Menu = new(67, 21, Convert.FromBase64String("OENqa2lfcHVyWzhHe4BqRmVjaVc1YGZsZl5eal5iWHJoXlxmY2liZ3FnYEM2VmlaLjZwX1Y4U2Zpb2BebGhiREFvZJeKV1VcWmJgXl1fYmlza2BsY1RkX11bVFVSXVeMxcLFsLCac09SYWtoW2ZdWF9OWVJNWE9OT1ZZVF5XXFx/kbPGxp2HTVF4f3yAfXt7fHuAdnV4enl9hn99enp5e3eAgoLKvquxe09wd3t/g35+fHyAgYSAgICBgYaGgYGAgH53gI55zsGGUHpyf4aDh4SCg4WGiISBhoaEhoiFgn9+fYF9f4ODbmVxWGGOgYaKjo+FhYSIjpGPh4eHiIiNjYiIh4eFfnF2hX5kbUlGSElQTVJOTlJXV1paV1tgWVZZUE9LSklLREJBQzx2hWRETUVGSU9UUFBNS09RVFBQUFFRVlZRUVBQTkdBPjA7i38/LSgvNzM4NTU7Q0JGSEZJT0U/Pzc1Mi8uMSsrKysvc6dRPDItKy40NS4uLS81Njk1NTU2Njs7NjY1NTMtLSwpLIByOTMxMTIyMjE5jMjLxcjHycrKyMOLOzMxMTExMC4tMmOrQjstKy4vMTIyMzIyMTEyNDphkYt3b3+OUzsxNDAuKS51ZDkxLzEyMjY5P7P+//v+/f////75szszMTExMTEyMzFnkjc5LSsuLjEyMjQ0NTU2ODxeznNYT0lYer9JODU2My8zgZs5MS8xMjI5Mz16srSusbCys7OxrHU+NTExMTExMjQ1ZIxTOS4rLi4xMjM1NjY4OUFDhOaZdGlrb7HSUjs1OjczNW6JSTQ4NTc3QDlATWFna2loa2lnYFZNQjUyMjIyNTUzU6aEhlUwLzU1NjY7PTs9QkpHT4fu+Ovh7vf1yFtEPD80QTauwn9HMzU3NzY3RX6rsLSzsrSzsq2ngEM7OTk5OTM0P2eWs3VPODA1NTY7Q0ZGZ6KPUEuKx7/c++TPzsJaTUpNQ0JUy6aJUj01NTU5P0qy+////////////rJLRDk3Nzc0PJ6HoZZiXy83PDw9QEmCy7iuz3tXhfvgw6ew2/fNXFtdWlWOpYp0QzM1NjU1NTo8isHHycbFx8PExcKKQjczMjEyMTEyXGdzWjwuMzc5QGmdi2BccsnMk7DV2tvTzs/Ytl9sqJxkZFFhYEQ1Ojo6OjhEQVJmbG5ramxqaWllXUg+ODY2NjY0Ly92dEg7NDs3QVidX2Buo+/7o2dtaYzY5vDy0I9ksv/+v2VUgatGMz4/Pz8/SEd9qrCyrq2xsLCwrHlLRz08PDw8OTU1ao9BQTpAS0qAmGd3xOj/64JuaG152t7XvYJfZrP//L1lVICfSTFBQkNDSkdRrevx8/Dv8vP08/CrTUdBPz8/Pz03N1yLQEc+RU9SkK654/Lz6plwcmyQ1uN8a2VZXF9z58lmb1hrUUc3SEhKS0tSXKjm7ujo5+rr7evooVdRSUlJSUlCOkBonEhNSUhOWGbd8/Hb7/PduMXc7PbIbWFhYV9YZHBlZlVOblVEPz1NVVVYWltqdXt3fHt9e3t5dmJaTU9PT09NRT0+frpVRk9UV2Feobune5/i7fHv6ui9fWRhYWFeXWFoaFxTQX9jbkdMV1pdYV1iZmpucGxsbm5vbWppYmJaW1tbVExDhK+YbmhSWGNiYm1rdnp3d4eOioF6cGlrZGJiYWBeXllPSYOZc2BCUWx2cXV1dX2CgoZ6gX+Dg4ODf3x1eHVxbGlYfYd/eGlXSWlobXqDh46Eg4GRiYaEiYuGhnx8e3x4cGVeU2F9Yk01UVFneHd2dnZ5dnmEio2Cg4ODg3p7e3h4e355poNLPzlAQkVBaWxxbnF1aHhvcnJzdnl2dHpzc3NzdHFqj6uKPzw0"));
    static readonly Pic Plus = new(20, 20, Convert.FromBase64String("ERcTExYXGBwfHCAcHh4eHoivIg0UFxUUFxgdJCgyKCYgHx8fkrUiEhUVFRUZGiBilKaVgygeHh6BpxoXGBgYGBscKETD9+JiKCAeGhwcGx4aGhoaHh8kKJXuuDooIyAeHR0dGx8fHx8iJCs0l+u4PzAoJSMiIiEdJiUvNSYtOTma47U8MjUyMTgnHx8mJjZ9Rzw9R53nv0tCOkhiZy0lHCYoP8jNxsW/3OPYysvDxNd1KyknJio20eLc5Obi4+Tb4ePk5nomKSUjKDO9j4ODfa/bxHyHfXbCdiUfHSMnMkg0MTg+htyvRzs7MD49JyQgIyctLi8uOTeG0qhEOC8vLzAvLCgrLi8vLy87P4jSpkg2MzMxMDEvLS4yMjMzMzk6iMycSjk3NzU0MzItMzc3ODg4Pl3AzL1+Qj09PDo5OS43Ozw8PDxDW25wdGNCQkJBQD4+MkNHS0tMTU5QUVNUVVNSUlJRTUg2SlJeX15cXVxcXF5gYGBhYWBaVENUYXN0dHR2dnZ4eHl7fH19cmhcRw=="));
    static readonly Pic Bar = new(20, 20, Convert.FromBase64String("Hh0aHB8cKCEkJCQkJBoaGhoaGxsdGxgZHB4xUV1dXV1HHxoXFxcXFhkXFxgcHErD7u7u7p0oJBgYGRkZHhkZGRkcKFDI+PrrUiQfHR0dHxkgHR0dHSMlMa7w8tEyIR4dHh8gGSMgICAgJCw4rfLzzzMmIiAhISEZISUlJSUpMjer6+7OOCsnIyEhIyIhJycnJykyN6jo6ss2KiUjISElJSonJycnKTI3peboyDgrJyMjIyckIScnJycpMjej4+bGOConISEhISsgISEhISMsMaDg4sMvKScgICAhIiAmJiYmKTI3nd3fwDEqKCUlJSUlMSoqKiotNTmZ2du8MiooKigoKiIwMDAwLzA2OoPUzpk6NTMxMTEwKjI1NTU0Njo8ZNDWdT45NTU1NTMuNjo6Ojk7P0FLt9BUQz46Ojo6OTI8PT4+PT9DRUWZvkpHQj4+Pj49NUNLTE1NTU1NVWBwT09PT09PT01BTVNXWVpaWlpZZWBdXV1dXV1dWkpTa3B1eHh3d3dxd3Z2dnZ2dnZqTQ=="));
    static readonly Pic One = new(12, 19, Convert.FromBase64String("FxgXEQYAAAAFEBUWHCAOCC1JWV4wBxocICIXI2yduMJdAB4gKB9Wl660tL9cAB8hLyc9VluCrbdXACImMzEaAABHo69TACYsNjY4LQNEmKtUAy00MDI4MAVDl65WAigtIyQnIQNGm7RZAB8gEggPFANLoLlbABQSDwkPEgJPqsJgABQSEREWFABTs8ljABcWDg0UFgBUtcpiABUVDQwUFABWt8RgARMTDQ0TEgBWucNhARIRDAwREQBVvNVpABEWDAwQEQQpWWc1BhISDQwQEQoCAAADDREODg4REgwOERAODAwQ"));
    static readonly Pic Two = new(16, 20, Convert.FromBase64String("JycoKCgmJCIiJSgrLzMzLA4SGCAnLDAsIhcPCg8XGxQRFiM/VGBfXlExFwcJDxMPIi1Ba4aQhIeCXTcaDg4SEzZObI+Yi253iYlqOw4GDhY8VGt9dWFMXoKji1MPAg4XOEZQTTwuL016rZtgEgIPFSksKRgMDyxTf6yZXxQFDxInKCMPAwouW4SjjVYTBhAUKSwpFgwTNmOHk3dFDwgSFigpJRURHkFrhn1ZLQsLFhQaGRUNGTVdfIRlPRkJDhUNDAkKDipReYd6SyMLDBETCAgJEiRHbYZ/YCsNBhUYFQwGEShHZnt8aEciDgsUGBYNECdJcYeLeWFKPDAkGRcWDzJSdpqsrp6PiI1+XjAdGBM2U3GLmJmPh4iWh2IvHBgVJThKWF5fW1hbaFxBHhMUEwcHCw0NDQ4MDQ8NCQQHDA0="));

        public static IEnumerable<Rectangle> Boxes(Rectangle g)
    {
        var h = g.Height;
        Rectangle At(double off) => Rectangle.Intersect(new Rectangle(g.Left + (int)(off + 0.28 * h), g.Top + (int)(0.88 * h), (int)(0.52 * h), (int)(0.082 * h)), g);
        yield return At(0);
        if (g.Width > 1.85 * h)
        {
            yield return At((g.Width - h * 16 / 9.0) / 2);
        }
    }

        public static (bool? On, int Digit, string Why) Read(Bitmap b, int h)
    {
        var k = h / 720.0;
        var s = Small(b, new RectangleF(0, 0, b.Width, b.Height), (int)Math.Round(b.Width / k), (int)Math.Round(b.Height / k));
        var menu = Best(s, Menu, 0, 3, s.W, 15);
        if (menu.S < 0.75)
        {
            return (null, 0, $"HUD not seen {menu.S:0.00}");
        }
        int x = menu.X + 135, y = menu.Y + 13;
        if (x + 23 > s.W)
        {
            return (null, 0, "cut off");
        }
        var plus = Best(s, Plus, x - 3, y - 3, x + 3, y + 3);
        var bar = Best(s, Bar, x - 3, y - 3, x + 3, y + 3);
        var why = $"menu {menu.S:0.00}, plus {plus.S:0.00}, other {bar.S:0.00}";
        if (plus.S < 0.8 || plus.S < bar.S + 0.15)
        {
            return (plus.S < 0.72 ? false : null, 0, why);
        }
        var d = Small(b, new RectangleF((float)((plus.X + 11) * k), (float)((plus.Y - 6) * k), (float)(11 * k), (float)(11 * k)), 33, 33);
        double one = Best(d, One, 0, 0, 33, 33).S, two = Best(d, Two, 0, 0, 33, 33).S;
        return (true, one >= 0.78 && one > two ? 1 : two >= 0.78 ? 2 : Math.Max(one, two) < 0.72 ? 3 : 0, why + $", 1 {one:0.00}, 2 {two:0.00}");
    }

        static Pic Small(Bitmap b, RectangleF from, int w, int h)
    {
        using var c = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(c))
        using (var edge = new ImageAttributes())
        {
            edge.SetWrapMode(WrapMode.TileFlipXY);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(b, [new PointF(0, 0), new PointF(w, 0), new PointF(0, h)], from, GraphicsUnit.Pixel, edge);
        }
        var d = c.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var raw = new byte[d.Stride * h];
        Marshal.Copy(d.Scan0, raw, 0, raw.Length);
        c.UnlockBits(d);
        var v = new byte[w * h];
        for (var y = 0; y < h; y++)
        {
            for (var x = 0; x < w; x++)
            {
                var i = y * d.Stride + x * 3;
                v[y * w + x] = Math.Max(raw[i], Math.Max(raw[i + 1], raw[i + 2]));
            }
        }
        return new(w, h, v);
    }

        static (double S, int X, int Y) Best(Pic a, Pic t, int x0, int y0, int x1, int y1)
    {
        var n = t.V.Length;
        double tm = t.V.Average(v => (double)v), tn = Math.Sqrt(t.V.Sum(v => (v - tm) * (v - tm)));
        (double S, int X, int Y) best = (-1, 0, 0);
        for (var y = Math.Max(0, y0); y <= Math.Min(y1, a.H - t.H); y++)
        {
            for (var x = Math.Max(0, x0); x <= Math.Min(x1, a.W - t.W); x++)
            {
                long sum = 0, sq = 0, both = 0;
                for (var j = 0; j < t.H; j++)
                {
                    int p = (y + j) * a.W + x, q = j * t.W;
                    for (var i = 0; i < t.W; i++)
                    {
                        int v = a.V[p + i];
                        sum += v;
                        sq += v * v;
                        both += v * t.V[q + i];
                    }
                }
                var norm = Math.Sqrt(Math.Max(0, sq - (double)sum * sum / n));
                var s = norm < 40 ? -1 : (both - sum * tm) / norm / tn;
                if (s > best.S)
                {
                    best = (s, x, y);
                }
            }
        }
        return best;
    }
}

// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

static class FmDesertRead
{
    const double H = 536;

    static readonly (int X, int Y, int W, int H, byte[] Art)[] Pieces =
    [
        (332, 48, 96, 96, Convert.FromBase64String("goJ4fn93bXN9dYBifpNmjlh8fGxmTXp1jIuBf3GEfn99g5NcepCDeWONd3eBf351kZKGh5CGjp91fnVhXnl1iWaKhIl+jY2GlZuIbY2QiLSdl3SZenWRj252kHFndX53kY6TbnmOnLLAenuAiV+Yfn1tY1F0jGdNjIKEgGWWpZ+Rkr5ti4KAZG1VYGeFhoF+kpWRhXB+oJSYs5VNXaOOZ2drcHd3mJB+hX59gLFyhKy0hJp7jotae3yHgGpuf3RXl5i3oZF+j5mc5dWw39qTb4VseqSJZFxpj4qW2LOhk6vP0suuwL2qj3yJdHRlZ3iAjYico5WmkPLwuMvg1qSzw4xqbV+AZIiQk5KEnLa0q+PkyNyyt8Opx5JnbVhNbW2Bcnx/lJOTi8u9x911p9Cat4aEg3RxaFxoo46EoHqCee3vwebX0cCy1qmCfnOOfJORlHGgsZKshM/utMnIvba51YCMfIR/i4+Kf2KFtsektKep7e251uK8hXZ4eoyvjo+LeYzDxcGXwJ+Iy+bJzd6imnppeH5+g32JkZymi7upnI6UiJ6Ug2aZlpBxcoOBjY2ClpOWkI2QfXyktKajgYGRfZaEaneEiZKSoJJ3WnZ4nrKosZGdeXCRtJmId2aSk42Tl5qYa4KRlpjNw6mQfbKgwpCQk3t0kZKQoaKTnqmXcJXVjpiRb66CqaaanZx4lJaTiJeglIx8lrSag5p+eo+nh56Ui5GXmpKKk314g4ljep2cg3lti6SknYCWm5eWk4Bw")),
        (320, 380, 120, 64, Convert.FromBase64String("V1leY2hwe391f3h1bXByfHZpdXNudGVoXV5fV05JUk5haHygqayeoq3AfKyuu7Olt7WooK6sdn1rYUVNQ2CNdqjE2sG2w8XYn7q7sta/vMKwqq+wfYuAY1FIXHSfeX2au4xqiJe2eJOkfaSHlpaUc2yLalpneFpIZoOgo8jRzMO2ys/Y1MHAwc/Av76+urS2qKKeg2lZeo2ohJaQmK+Os7CjopSQjZKYkaabgouQjICPlmxhg5ahmK24rLCwsr3Cv62jqKaXnaignp+ikJKHjnVlb5ClkZWikJedrafEvrGbl5ilgZCLn5eem4OMkHtigJWYb4mOhHKOk6KFl4+Gg5mdgJJ4jnh7m4uLoIZlepCKj4+Nh5mNnqKTipKch5iaj5Geo4OYm5eXlH5ie1VafWZqY3ZhbYxWWGF/XmZhal9pbVNebmNNY1ljaGVvg5CJioyMjYRyfH2JjJGMf3x/eHN/ioJ3d2pYamJmVGZaYV5gX11ZU2ZSXlhtYk9UZ1FYVE1VYl1RVVJZZG5iamNncnVsY2NkYmFmY2JjZ2FaZWFTWVJKQlVYXV1lZl9gcnh3bl1lZ2dqZl9mYmpMY1teXExJOTo/QURKUE1HRUhIR0NEQUZHSEZISElJRkE7Oz48")),
        (160, 224, 96, 96, Convert.FromBase64String("alVDUklIRj8+UUFCND4qPVh3aXxXMDMrY1JMT42no5FLT01CNjo3OUQ3dVwmOCwqX1JNWLCgpLxNU0pPclhDPDsyZ1koLjQ+X05BS5qSmZRJTW6kubFgSEE0WXlBNzRGXU1SWpx+dW5LS4ipkp1eYmZte3hBSThAUU9QXL9rUF5NUmmTknBRrq6os3ZOUjdgT0hVVKpXSWR5hG18VVVWrJ2mqHtdTmBbXT1bdbKrVlqDp6WdYFdCj4OGhGBhUl5PTVZzc6iaV1+eupitfmdMrXpRW1tyZFpQebK8q3pkRmKFl5uXaGRjq2Q8jl57bV5PjrGVqXNkQ1mKi4R7UkqHqKBMc2hqelpFeaeXeXRfQ1eilVeCWFhtl6JFcF9fb1M9hIRWbXSJi1+BmEN5b6KQh1hAg5qTbFY0dIlGZ2ybpG1xc2hrkZF9n2Y4hKCVaVI5ZJxEal+Oi2Zhs66JdH+PdmM/boNlZ0Y6ZJ8xanR4fFJilpp4cW5lXVtNZmxkSVc/iZg1T2h6dGV3iodyZHNIWFxUXmNZNUtIi5o6Zj5rcoB9goVlZnBQa2ZTV2BeMD06noRaaVBva2RffoJmXmpAaG5qWVxVMy8vf3dYWkJiYFVRdIFbXGJDXkA/QlNdPj46hXduWGRnZ3hQb3hSYGFDazw+X11qUz1KeniCdWdjY1NaZHF0X1pbbDs5RFhGRzxGfn2Eh35uOEJkaG5qRk5LSTY5PCc5OT9Mbnt7hXx+bk9ISDBKT1RRPkVOQDlANjdH")),
    ];

        static readonly Dictionary<string, (int X, int Y)> Wheels = new() { ["G2_5_1"] = (-43, 122), ["G2_4_1"] = (-269, 216), ["G2_13"] = (33, 142), ["G2_2"] = (-67, 333), ["G2_6"] = (-236, 317), ["G2_10_1"] = (-322, 300), ["G2_8"] = (214, 239), ["G2_12"] = (264, 490) };

        static readonly byte[] DesharWheel = Convert.FromBase64String("QkxUTFB4ZF55Tj5TWVZGQ0hUc4RscnKCVFBAPFRQWniMZ+C6bINwXU5JVWaJhWjecWDIZoF+WEdlhYJq6oa2vo/LcHh+YXyHaOKi4rC40qTCXH2AilbXfsi47eS2zWmkVXxvhrRdx5TMx6i+V5N+XJ1kkpigkMa9jLOPklG+eLBmoYSstL+8nqhSxq1PnLlijoFERIuwUca+wmaSlNRcjo6PqVHOuqSOZIVstqJfkaNIssSotqdqbnyBhphhTqZ0po6kkQ==");
    static readonly byte[] DesharBare = Convert.FromBase64String("PkpQRDQzQkErJjhJVlVKQz41NDQyOTQmMEw8PE9IR0E5MzI6PjgzPERIUllWRDA1PFBHNzBDOkhUREBSrphaXk42NT04OElHaIyOlX5gT09KSEhDPaSgndLUsbNrU09BQ0Zm07XUQX+7yrRPUjomLGCnkqi8zJSwbDVgUHdmXnq5n5SwpoQ/T4ermpNCf3+PmHCJVEhUxZ+tu1+OZahxaHVCTGO/sKuKXoplo1JeajpGa7iktaZqbHx5UkdeR1NGrImikw==");

    const int Up = 48, Down = 70;

    public static Point? At(Rectangle g, string to, int slid) => Wheels.TryGetValue(to, out var w) ? new Point(g.Left + (g.Width / 2) + (int)Math.Round(w.X * g.Height / H), g.Top + (int)Math.Round((w.Y + slid) * g.Height / H)) : null;

        public static string Clicked(Rectangle g, Point p, int slid) => Wheels.Keys.FirstOrDefault(k => At(g, k, slid) is { } w && Math.Max(Math.Abs(w.X - p.X), Math.Abs(w.Y - p.Y)) <= 13.0 * g.Height / H) ?? "";

        public static Rectangle? MarkerBox(Rectangle g, string to, int slid)
    {
        if (At(g, to, slid) is not { } p)
        {
            return null;
        }
        var k = g.Height / H;
        var r = Rectangle.Intersect(g, new Rectangle(p.X - (int)(12 * k), p.Y - (int)(34 * k), (int)(25 * k), (int)(36 * k)));
        return r.Height > 20 * k ? r : null;
    }

        public static bool Marker(Bitmap b)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var px = new byte[d.Stride * b.Height];
        Marshal.Copy(d.Scan0, px, 0, px.Length);
        b.UnlockBits(d);
        var n = 0;
        for (var y = 0; y < b.Height; y++)
        {
            for (var x = 0; x < b.Width; x++)
            {
                var i = (y * d.Stride) + (x * 3);
                n += px[i + 1] > 110 && px[i + 1] - px[i] > 60 && px[i + 1] - px[i + 2] > 8 ? 1 : 0;
            }
        }
        return n >= b.Width * b.Height * 0.02;
    }

        public static Rectangle[] Boxes(Rectangle g) => [.. Pieces.Select(p => new Rectangle(g.Left + (g.Width / 2) + (int)Math.Round(p.X * g.Height / H), g.Top + (int)Math.Round((p.Y - Up) * g.Height / H), (int)Math.Round(p.W * g.Height / H), (int)Math.Round((p.H + Up + Down) * g.Height / H)))];

        public static (bool Open, int Slid, bool? Deshar, string Why) Read(Bitmap?[] pics)
    {
        var u = Pieces.Select((p, i) => pics[i] is { } b ? Small(b, p.W, p.H + Up + Down) : null).ToArray();
        double Is(int i, int slid) => u[i] is { } a ? Like(a, Pieces[i].W, 0, Up + slid, Pieces[i].W / 4, Pieces[i].H / 4, 4, Pieces[i].Art) : 0;
        var slid = 0;
        var best = Is(0, 0);
        for (var d = -Up; d <= Down; d++)
        {
            if (Is(0, d) is var v && v > best + 0.001)
            {
                (best, slid) = (v, d);
            }
        }
        double words = Is(1, slid), towers = Is(2, slid);
        bool? deshar = null;
        double wheel = 0, bare = 0;
        if (best >= 0.8 && u[2] is { } t)
        {
            for (var dx = -2; dx <= 2; dx++)
            {
                for (var dy = -2; dy <= 2; dy++)
                {
                    int x = Wheels["G2_8"].X - 14 - Pieces[2].X + dx, y = Wheels["G2_8"].Y - 14 - Pieces[2].Y + Up + slid + dy;
                    wheel = Math.Max(wheel, Like(t, Pieces[2].W, x, y, 14, 14, 2, DesharWheel));
                    bare = Math.Max(bare, Like(t, Pieces[2].W, x, y, 14, 14, 2, DesharBare));
                }
            }
            deshar = wheel >= 0.8 && bare < 0.7 ? true : bare >= 0.85 && wheel < 0.7 ? false : null;
        }
        return (best >= 0.8 && Math.Max(words, towers) >= 0.8, slid, deshar, $"compass {best:0.00}, words {words:0.00}, towers {towers:0.00}, slid {slid}, Deshar's wheel {wheel:0.00}, bare {bare:0.00}");
    }

        internal static double[] Small(Bitmap b, int w, int h)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var px = new byte[d.Stride * b.Height];
        var stride = d.Stride;
        Marshal.Copy(d.Scan0, px, 0, px.Length);
        b.UnlockBits(d);
        var sum = new double[w * h];
        var n = new int[w * h];
        for (var y = 0; y < b.Height; y++)
        {
            for (var x = 0; x < b.Width; x++)
            {
                var c = (Math.Min(h - 1, y * h / b.Height) * w) + Math.Min(w - 1, x * w / b.Width);
                var i = (y * stride) + (x * 3);
                sum[c] += (0.114 * px[i]) + (0.587 * px[i + 1]) + (0.299 * px[i + 2]);
                n[c]++;
            }
        }
        for (var c = 0; c < sum.Length; c++)
        {
            sum[c] /= Math.Max(1, n[c]);
        }
        return sum;
    }

        internal static double Like(double[] pic, int wide, int x, int y, int w, int h, int k, byte[] art)
    {
        if (x < 0 || y < 0 || x + (w * k) > wide || (y + (h * k)) * wide > pic.Length)
        {
            return 0;
        }
        var sum = new double[w * h];
        for (var r = 0; r < h * k; r++)
        {
            for (var c = 0; c < w * k; c++)
            {
                sum[(r / k * w) + (c / k)] += pic[((y + r) * wide) + x + c];
            }
        }
        double ma = sum.Average(), mb = art.Average(v => (double)v), ab = 0, aa = 0, bb = 0;
        for (var c = 0; c < sum.Length; c++)
        {
            double p = sum[c] - ma, q = art[c] - mb;
            ab += p * q;
            aa += p * p;
            bb += q * q;
        }
        return aa < 1 ? 0 : ab / Math.Sqrt(aa * bb);
    }
}

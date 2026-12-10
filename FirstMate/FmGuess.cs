// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;

namespace LabMate;

sealed class FmGuess(byte[] bits, int bw, int bh, int step)
{
    const int M = 150;
    const double Far = 130, Near = 22, Squash = 0.798;
    readonly Random rnd = new(7);
    readonly double[] x = new double[M], y = new double[M], sp = new double[M], bias = new double[M], stall = new double[M], slow = new double[M], dir = new double[M];
    readonly bool[] votes = new bool[M];
    double left, sample, spareA;
    bool spareOn;
    (double X, double Y)[] path = [];

    public bool Ready { get; private set; }
        public double Agree { get; private set; }
        public double Way { get; private set; }
    public double X { get; private set; }
    public double Y { get; private set; }
    public double Spread { get; private set; }
    public double OffLine { get; private set; }
        public double Speed { get; set; } = 35;
        public double Walked { get; private set; }

    bool Floor(double px, double py)
    {
        int cx = (int)Math.Round(px / step), cy = (int)Math.Round(py / step);
        if ((uint)cx >= (uint)bw || (uint)cy >= (uint)bh)
        {
            return false;
        }
        var i = (cy * bw) + cx;
        return (bits[i >> 3] >> (i & 7) & 1) == 1;
    }

    double Normal()
    {
        if (spareOn)
        {
            spareOn = false;
            return spareA;
        }
        double r = Math.Sqrt(-2 * Math.Log(1 - rnd.NextDouble())), a = 2 * Math.PI * rnd.NextDouble();
        spareOn = true;
        spareA = r * Math.Sin(a);
        return r * Math.Cos(a);
    }

        public void Put(double px, double py, bool mouse, double wide = 2)
    {
        for (var i = 0; i < M; i++)
        {
            x[i] = px + (i == 0 ? 0 : Normal() * wide);
            y[i] = py + (i == 0 ? 0 : Normal() * wide);
            if (!Floor(x[i], y[i]))
            {
                (x[i], y[i]) = (px, py);
            }
            sp[i] = 1 + (Normal() * 0.06);
            bias[i] = mouse ? Normal() * 0.105 : 0;
            slow[i] = 0.4 + (0.6 * rnd.NextDouble());
            stall[i] = 0;
        }
        Ready = true;
        Walked = left = sample = 0;
        Sum();
    }

    public void Lose() => Ready = false;

        public void Line((double X, double Y)[] p)
    {
        path = p;
        if (Ready)
        {
            Sum();
        }
    }

        public void Roll(double a)
    {
        for (var i = 0; Ready && i < M; i++)
        {
            var far = 6 + (10 * rnd.NextDouble());
            for (var k = 0; k < 4; k++)
            {
                Move(i, a, far / 4);
            }
        }
    }

    void Move(int i, double a, double s)
    {
        var free = !Floor(x[i], y[i]);
        foreach (var (off, k) in Slides)
        {
            double nx = x[i] + (Math.Cos(a + off) * s * k), ny = y[i] + (Math.Sin(a + off) * s * k);
            if (free || Floor(nx, ny))
            {
                (x[i], y[i]) = (nx, ny);
                return;
            }
        }
    }

    static readonly (double Off, double K)[] Slides = [(0, 1), (0.6, 0.8), (-0.6, 0.8), (1.2, 0.4), (-1.2, 0.4)];

        public void Tick(double dt, double? way, bool busy)
    {
        if (!Ready || way is not { } a)
        {
            left = 0;
            return;
        }
        left += dt;
        var moved = false;
        while (left >= 0.1)
        {
            left -= 0.1;
            sample += 0.1;
            moved = true;
            Walked += Speed * 0.1;
            for (var i = 0; i < M; i++)
            {
                if (stall[i] > 0)
                {
                    stall[i] -= 0.1;
                    continue;
                }
                if (rnd.NextDouble() < 0.1 / 12)
                {
                    stall[i] = 0.3 + (1.2 * rnd.NextDouble());
                }
                Move(i, a + bias[i] + (Normal() * 0.05), Speed * sp[i] * 0.1 * (busy ? slow[i] : 1));
            }
        }
        if (!moved)
        {
            return;
        }
        Sum();
        if (sample < 0.3 || path.Length < 2)
        {
            return;
        }

        sample = 0;
        var w = new double[M];
        double all = 0;
        for (var i = 0; i < M; i++)
        {
            w[i] = Math.Exp(0.6 * ((votes[i] ? Math.Cos(dir[i] - a) : -0.5) - 1));
            all += w[i];
        }
        double[] ox = [.. x], oy = [.. y], os = [.. sp], ob = [.. bias], ot = [.. stall], ow = [.. slow];
        double at = rnd.NextDouble() * all / M, run = w[0];
        for (int i = 0, k = 0; i < M; i++, at += all / M)
        {
            while (run < at && k < M - 1)
            {
                run += w[++k];
            }
            (x[i], y[i], sp[i], bias[i], stall[i], slow[i]) = (ox[k], oy[k], os[k], ob[k], ot[k], ow[k]);
        }
    }

    void Sum()
    {
        double c = 0, s = 0, mx = 0, my = 0, v = 0;
        for (var i = 0; i < M; i++)
        {
            mx += x[i] / M;
            my += y[i] / M;
            var d = Dir(x[i], y[i], out _);
            votes[i] = d is not null;
            if (d is { } a)
            {
                dir[i] = a;
                c += Math.Cos(a) / M;
                s += Math.Sin(a) / M;
            }
        }
        for (var i = 0; i < M; i++)
        {
            v += (Math.Pow(x[i] - mx, 2) + Math.Pow(y[i] - my, 2)) / M;
        }
        (X, Y, Spread) = (mx, my, Math.Sqrt(v));
        (Agree, Way) = (Math.Sqrt((c * c) + (s * s)), Math.Atan2(s, c));
        _ = Dir(mx, my, out var off);
        OffLine = off;
    }

        public double? Dir(double ax, double ay, out double off)
    {
        off = double.PositiveInfinity;
        if (path.Length < 2)
        {
            return null;
        }
        var i0 = 0;
        for (var i = 0; i < path.Length; i++)
        {
            var d = Math.Sqrt(Math.Pow(path[i].X - ax, 2) + Math.Pow(path[i].Y - ay, 2));
            if (d < off)
            {
                (off, i0) = (d, i);
            }
            if (i > 80 && off < 20)
            {
                break;
            }
        }
        if (off > 60)
        {
            return null;
        }
        double run = 0;
        (double X, double Y)? to = null;
        for (var i = i0 + 1; i < path.Length && run < Far; i++)
        {
            run += Math.Sqrt(Math.Pow(path[i].X - path[i - 1].X, 2) + Math.Pow(path[i].Y - path[i - 1].Y, 2));
            if (run < Near || to is null || Clear(ax, ay, path[i]))
            {
                to = path[i];
            }
        }
        return to is { } t && Math.Sqrt(Math.Pow(t.X - ax, 2) + Math.Pow(t.Y - ay, 2)) >= 6 ? Math.Atan2(t.Y - ay, t.X - ax) : null;
    }

    bool Clear(double ax, double ay, (double X, double Y) b)
    {
        double len = Math.Sqrt(Math.Pow(b.X - ax, 2) + Math.Pow(b.Y - ay, 2)), each = step * 0.7;
        int n = (int)Math.Ceiling(len / each), miss = 0;
        for (var k = 1; k <= n; k++)
        {
            var f = k / (double)n;
            if (Floor(ax + ((b.X - ax) * f), ay + ((b.Y - ay) * f)) || k * each < 12)
            {
                miss = 0;
            }
            else if (++miss > 1)
            {
                return false;
            }
        }
        return true;
    }

        public static double OnScreen(double a) => Math.Atan2(-(Math.Cos(a) + Math.Sin(a)) * Squash, Math.Cos(a) - Math.Sin(a)) * 180 / Math.PI;

        public static double OnFloor(double right, double down)
    {
        var up = -down / Squash;
        return Math.Atan2(up - right, up + right);
    }
}

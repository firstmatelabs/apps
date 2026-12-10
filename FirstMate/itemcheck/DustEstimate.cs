// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace FirstMate.Core;

public sealed record DustSample(int ItemLevel, IReadOnlyList<int> Tiers, int Influences, double Dust);

public sealed class DustModel
{
        public const int MinSamples = 10;

    private const int CentreLevel = 75;
    private const double Ridge = 0.05;

    public int Count { get; private init; }
    public double Intercept { get; private init; }
    public double PerLevel { get; private init; }
    public double PerMod { get; private init; }
    public double PerInfluence { get; private init; }

        public double Spread { get; private init; }

        public double MissFactor => Math.Exp(Spread);

        public double LevelGain => Math.Exp(PerLevel) - 1;

        public double ModGain(int tier) => tier < 1 ? 0 : Math.Exp(PerMod / tier) - 1;

    public double InfluenceGain => Math.Exp(PerInfluence) - 1;

    private static double[] Features(int itemLevel, IReadOnlyList<int> tiers, int influences)
        => new[] { 1.0, itemLevel - CentreLevel, tiers.Where(t => t > 0).Sum(t => 1.0 / t), influences };

        public static DustModel? Fit(IReadOnlyList<DustSample> samples)
    {
        var s = samples.Where(x => x.Dust > 0 && x.ItemLevel > 0).ToList();
        if (s.Count < MinSamples) return null;
        const int p = 4;
        var a = new double[p, p + 1];
        foreach (var x in s)
        {
            var f = Features(x.ItemLevel, x.Tiers, x.Influences);
            var y = Math.Log(x.Dust);
            for (var i = 0; i < p; i++)
            {
                for (var j = 0; j < p; j++) a[i, j] += f[i] * f[j];
                a[i, p] += f[i] * y;
            }
        }
        for (var i = 1; i < p; i++) a[i, i] += Ridge;
        var b = Solve(a, p);
        if (b is null) return null;
        var ss = 0.0;
        foreach (var x in s)
        {
            var f = Features(x.ItemLevel, x.Tiers, x.Influences);
            var e = Math.Log(x.Dust) - (b[0] * f[0] + b[1] * f[1] + b[2] * f[2] + b[3] * f[3]);
            ss += e * e;
        }
        var dof = Math.Max(1, s.Count - p);
        return new DustModel { Count = s.Count, Intercept = b[0], PerLevel = b[1], PerMod = b[2], PerInfluence = b[3], Spread = Math.Sqrt(ss / dof) };
    }

        public (double Mid, double Low, double High) Estimate(int itemLevel, IReadOnlyList<int> tiers, int influences)
    {
        var f = Features(itemLevel, tiers, influences);
        var mid = Math.Exp(Intercept * f[0] + PerLevel * f[1] + PerMod * f[2] + PerInfluence * f[3]);
        return (mid, mid / MissFactor, mid * MissFactor);
    }

        private static double[]? Solve(double[,] a, int n)
    {
        for (var c = 0; c < n; c++)
        {
            var piv = c;
            for (var r = c + 1; r < n; r++) if (Math.Abs(a[r, c]) > Math.Abs(a[piv, c])) piv = r;
            if (Math.Abs(a[piv, c]) < 1e-12) return null;
            if (piv != c) for (var k = 0; k <= n; k++) (a[c, k], a[piv, k]) = (a[piv, k], a[c, k]);
            for (var r = 0; r < n; r++)
            {
                if (r == c) continue;
                var m = a[r, c] / a[c, c];
                for (var k = c; k <= n; k++) a[r, k] -= m * a[c, k];
            }
        }
        var x = new double[n];
        for (var i = 0; i < n; i++) x[i] = a[i, n] / a[i, i];
        return x;
    }
}

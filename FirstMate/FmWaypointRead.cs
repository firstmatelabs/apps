// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace LabMate;

static class FmWaypointRead
{
    const double H = 536;
    const int Up = 40, Down = 64;

    static readonly (int X, int Y, int W, int H, byte[] Art)[] Act1 =
    [
        (60, 324, 96, 72, Convert.FromBase64String("NisqKCkcIB4kMTtALkNLORMdHCIcFyM0VTMxIxkbJCsmKC0wHjNAPy0lMjgwNEw6Tz00JCEeJBsiLzg8GB43MjE2QUA8KTkwXlRJSkA0JCgpMDA1GiUxLSEzViYzKSYsUVBcYFlCSDwnKh0jHCMuLR8vNyImGhIQS0ZYV1dZY0kvMS4qICUnLBguLisiFiIkSVBPUFhnZ2tUQzQgMSQeIRwyOihAMR8rO0VIW1xNYGBjR087NSYlKjg5NSYtKi8qMDk8SEtIVWFhW0xeTzo9Lys7LB8cKTMwNztAQVFbX11cUkZjak42OCMqHhwSIDM8TzY+OzxPT05WSjpJVEBSMzklISkiMDkxV1hVSkBFQ0FKSE1PW1FZXUEtLy0tMy0iV1VIS0c9UE5XXVJVX2NkYVg2STQzNU0dUl9PS1A3OzBASU1eZlpbSElEODg7JysaW0tKWVdEMzdBQEBcV0xPSTY1NzpCNx8uVFxRWVhVSj5IMTM3Pz5JPDM5Rjw6NysyTkxZWFRYQEpOYkMxNTo1OjlLU0hMTj9YREZGXFRWW0xPWVA0NkFDS1NRWVpYWUxS")),
        (-164, 286, 96, 72, Convert.FromBase64String("UjE/MiMWJ0tAPjw+K1QzLiJBOyJNLyFEQTExLBgRHDgqHzEvKEkyIys2IiJGJxhMQC8uPC8fISYhNj04KT0oSzA9Lyo1Hx5XV0IdLjBAKiocKDcsLTk2ND4rHCo6LhgkQDwrPzk5JCIfKixKLjEoHi4hFChOKxUyNywVMT01MEklLy0yNEAmDSMoLTY+OCEqHRkkKzI1KTk9PTofMTgpME00IiImSTciNj44NTAtLz46PkI0GSQkOUAuESouOS4jOzstNTQjNzYzOTY+MS8hKS0iFSsoLycmKyQlMTg/PC8yMCo2Q0okHhMUJikkMikWNy4tOCwzQTQ7NSc2RkRCKCcnMB8iLCcgLychKzg4ODQyOjtLTjRFHCw4JygfHB8gKCgYFzswQT01NjI9SDZSLzglHCMlNjQzJSEhITg7Pz4xMDEyRUBKMkQyEA8yRy46ISMbITQ0OUM9MS1DRz48IjUsRjAVHx5PKi0rND8yO0E5MTc2PUMpGxoeLC0fICY2QUQ4NTc/SjsxOkcvMkQ1MyYbFDMyMjQlREw6MjREQTM7L0IxHzQjPjkxJig3Oiky")),
        (-436, 300, 96, 96, Convert.FromBase64String("Jyw3SC8cQj9hMytBFy4mLysfH0FBST01Ni83Yj5MTCouXS88JDhlVDodLEc3RFRmYmRMZldiQ0NHZnJbNElQJ0AjKTopOGhDYGhQRThGRGJOS0lBLlxuVFgWHjUwL04qVFlZTD88SVVSY0Y9LzoyNTxFKhYsPmQuVFdNVEctM0s6QD9AOU9EP01TRzUmMjxERkpCU1BHO1VPSkBKOD1ASUlIQFJVKyghUmJdWVZaWDtLWS9fPk4zOkY8YWdgUjYXWmFYS1dZWVIxR05eQkk5QiZGWl9YWlRHX0hETkRDQD1fLWJfRzVPJDg0RT1RTnBocmpbWVJZTUYuYmZjTkgxQzYqPzxSSV1QZWxfUUZFQUVYVGdrcVQ8KS4wTFdcWGNmOTAuMTU1NUZNW05vYHhHOTEuKycoLzJHVGdWU1VYTEU+Wk1lfFpHRT4xR09kYlRQUmNkVFRGP0pcPlhdYU9HKDA0VltqalFSVlxdVkhSYj4tbjxWUEsjRD9UT0RUW1xcXmthUFxeWDJYR1I/UjpHIT5VYE5RWE9gV2dbXWBQOVJUN1I4SzY8STZDWl1oUkxHVlZMWVpJSlBbSVg/QU87SUg0OUZgdFhMVmJTVktEPlNLVWA/QmFQSkVYQEZhZGJkU11SV0xZT0lPV19AQm5gTGJbZWRZWl5yQEhNTlVRWmBaaVE3SmVfV1xUVFhaXlhZPi4yRjtAU09VRkMpS19bXFVXRENPV11aSUpHVUpSV11dYFlDS1ldXFtdW11iW11Z")),
    ];

        static readonly (int X, int Y, int W, int H, byte[] Art) Buttons =
        (-44, 26, 88, 18, Convert.FromBase64String("ISEmJCYmKSwuMDAyMjU2Nzk5Ozk+Pj88PTo6ODY1NTUzLi4wLCYkJCUlHhwnKCU3TEpOTExOTUxOTlJRT05SUzkyMjxQTlJRT05NUFBOUE1LTEpJNSUeHiYlJD1bWFhZWFVYVlhWV1dYWFdaOigoPl5XV1ZWVVlWVVdWV1hYWFo+KSYfKSkpOU5NTlVcWGFtcnlUTYVMTU8uJCY0TU1SW1VbYWt1d1lLcWBNTDgpLicvLSk0RUNDhpmJPUA8fEE9hUZCQykjKjFEREOJkIo9REdwNkddVUZBMCoxKTIuMTA5ODpsgH1sTjqEMjWTNjo5KCQrKzY6QW5+gWdPRXozQ5dOOzktKSsrNjg3KSwuKycnJiUpJCcmKigoLCslJjIpKy8oKiklIygqJSsqKSctKygwNjBAQD0sJSYnKSUoJioqJiUoJiYmJyYzQywsJigmIycmJCUlKCglJionKDhFO0tKR0hHQT5BRUpRUVFRTEdITUpHRk9TWE1KR0tISUpLR0ROTEdFRkE9QEdN"));

        static readonly Dictionary<string, (int X, int Y)> Spots = new()
    {
        ["G1_town"] = (35, 428), ["G1_2"] = (9, 389), ["G1_5"] = (299, 350), ["G1_4"] = (392, 291), ["G1_7"] = (186, 157), ["G1_12"] = (37, 242), ["G1_11"] = (-12, 110), ["G1_13_1"] = (-123, 130), ["G1_14"] = (-286, 164),
        ["G2_6"] = (-214, 341), ["G2_4_1"] = (-244, 255), ["G2_10_1"] = (-352, 271), ["G2_1"] = (-364, 158), ["G2_5_1"] = (-120, 124), ["G2_5_2"] = (-142, 86), ["G2_3"] = (13, 306),
    };

    static Rectangle At(Rectangle g, double x, double y, double w, double h) => new(g.Left + (g.Width / 2) + (int)Math.Round(x * g.Height / H), g.Top + (int)Math.Round(y * g.Height / H), (int)Math.Round(w * g.Height / H), (int)Math.Round(h * g.Height / H));

    public static Rectangle[] Plate(Rectangle g) => [At(g, -128, 2, 28, 14), At(g, 100, 2, 28, 14)];

    public static Rectangle[] Boxes(Rectangle g) => [.. Act1.Select(p => At(g, p.X, p.Y - Up, p.W, p.H + Up + Down)), At(g, Buttons.X, Buttons.Y, Buttons.W, Buttons.H)];

        public static bool Blue(Bitmap?[] ends) => ends.All(b => b is not null && BlueOver(b) >= 10);

    static double BlueOver(Bitmap b)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var px = new byte[d.Stride * b.Height];
        Marshal.Copy(d.Scan0, px, 0, px.Length);
        double sum = 0;
        for (var y = 0; y < b.Height; y++)
        {
            for (var x = 0; x < b.Width; x++)
            {
                sum += px[(y * d.Stride) + (x * 3)] - px[(y * d.Stride) + (x * 3) + 2];
            }
        }
        b.UnlockBits(d);
        return sum / (b.Width * b.Height);
    }

        public static (bool Open, int Slid, bool Buttons, string Why) Read(Bitmap?[] pics)
    {
        var u = Act1.Select((p, i) => pics[i] is { } b ? FmDesertRead.Small(b, p.W, p.H + Up + Down) : null).ToArray();
        var best = Act1.Select((p, i) =>
        {
            var top = (S: 0.0, D: 0);
            for (var d = -Up; u[i] is { } a && d <= Down; d++)
            {
                if (FmDesertRead.Like(a, p.W, 0, Up + d, p.W / 4, p.H / 4, 4, p.Art) is var v && v > top.S)
                {
                    top = (v, d);
                }
            }
            return top;
        }).ToArray();
        var ok = best.Where(x => x.S >= 0.8).OrderByDescending(x => x.S).ToArray();
        var b2 = pics[3] is { } q ? FmDesertRead.Like(FmDesertRead.Small(q, Buttons.W, Buttons.H), Buttons.W, 0, 0, Buttons.W / 2, Buttons.H / 2, 2, Buttons.Art) : 0;
        return (ok.Length >= 2 && Math.Abs(ok[0].D - ok[1].D) <= 2, ok.Length > 0 ? ok[0].D : 0, b2 >= 0.65, "Act 1 " + string.Join(" ", best.Select(x => $"{x.S:0.00}")) + $", buttons {b2:0.00}");
    }

        static readonly (int X, int W, byte[] Art)[][] Plates =
    [
        [(-132, 32, Convert.FromBase64String("CxANDhsiJj1AWEM7MSxOShgWJSUiLCgSHTZzfiwvSlQWHiAiGx0SGBcoOlyDXVpsIhwiJCQUICIfMjI+RnCReBsgKzsTFR4mISZCSj5KUIYnHhQUGyIfJiIpMj4/NTBRICIVGhkeKSojKzIxQ1EqLA==")), (100, 32, Convert.FromBase64String("MyxfT3gnFxUXChwXDAwNBDJQYT4oKygdHBNPMiIZFQaGXDQnFiZwNh4mLC0xKBoOLB8aFh0XVS8fHSYuJR8QECohGhodHiE0KCAkKGtqUjwmHxwkOSYdHB4jIKg1HThGJBwgJCogMT0kG1AxWDZxOA=="))],
        [(-96, 28, Convert.FromBase64String("IBwaHR0bGxseHR0cGyQ9KB0jKS9APD8xNjUtJ2A5KTlGWG52bmJTQjc1dEU2UFhpbX+IelVNWjOOTklcaFZvhoFeRC8wHo9UVWxmOVRvXy4fFj5slFJVdnAuRUVHNTQuXGI=")), (68, 28, Convert.FromBase64String("ICIeIiIgIiQcFhQUCw4oNj9ASkxIQioeKCYYCzolPWN4gHheMytYVxsRPnpHNElLSkYmIGh7SjEdPDgoLTo+PDQtoo5zaGoxFCQ2RkZFRG+PJSI6eFw0RVdbQjUzaB9qRGY="))]
    ];

    const int StripX = -134, StripW = 268, StripH = 14;

    public static Rectangle Strip(Rectangle g) => At(g, StripX, 0, StripW, StripH);

        public static double Plate(Bitmap strip)
    {
        var u = FmDesertRead.Small(strip, StripW, StripH);
        return Plates.Max(p => p.Min(e => Enumerable.Range(-1, 3).Max(d => FmDesertRead.Like(u, StripW, e.X - StripX + d, 0, e.W / 2, StripH / 2, 2, e.Art))));
    }

    public static int ActOf(string to) => to.StartsWith("G1_", StringComparison.Ordinal) ? 1 : to.StartsWith("G2_", StringComparison.Ordinal) ? 2 : 0;

        public static (Point P, double R)? Circle(Rectangle g, string to, int act, int slid, bool buttons)
    {
        if (ActOf(to) is var a && a == act && Spots.TryGetValue(to, out var s))
        {
            return (At(g, s.X, s.Y + slid, 0, 0).Location, 0.034);
        }
        return a > 0 && a != act && buttons ? (At(g, a == 1 ? -20 : 20, 35, 0, 0).Location, 0.036) : null;
    }
}

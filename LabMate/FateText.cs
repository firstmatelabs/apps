// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace LabMate;

static class FateText
{
    static readonly OcrEngine? Engine = Make();

    static OcrEngine? Make()
    {
        try
        {
            return OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US")) ?? OcrEngine.TryCreateFromUserProfileLanguages();
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            return null;
        }
    }

        public static bool Ready => Engine is not null;

    public sealed record Line(string Text, Rectangle Box);

        public static List<Line> Read(Bitmap picture, Rectangle area, double zoom = 1)
    {
        var lines = new List<Line>();
        area.Intersect(new Rectangle(0, 0, picture.Width, picture.Height));
        if (Engine is null || area.Width < 8 || area.Height < 8)
        {
            return lines;
        }
        var max = Math.Min((int)OcrEngine.MaxImageDimension, 2600);

        var pieceW = (int)(max / zoom);
        var pieceH = (int)Math.Min(area.Height, max / zoom);
        const int Overlap = 360;
        for (var y = area.Top; y < area.Bottom; y += pieceH)
        {
            for (var x = area.Left; ; x += pieceW - Overlap)
            {
                var piece = Rectangle.Intersect(new Rectangle(x, y, pieceW, pieceH), area);
                foreach (var l in ReadPiece(picture, piece, zoom))
                {
                    if (!lines.Any(o => o.Text == l.Text && Math.Abs(o.Box.X - l.Box.X) < 12 && Math.Abs(o.Box.Y - l.Box.Y) < 12))
                    {
                        lines.Add(l);
                    }
                }
                if (piece.Right >= area.Right)
                {
                    break;
                }
            }
        }
        return lines;
    }

    static List<Line> ReadPiece(Bitmap picture, Rectangle piece, double zoom)
    {
        var lines = new List<Line>();
        if (piece.Width < 8 || piece.Height < 8)
        {
            return lines;
        }
        int w = Math.Max(8, (int)(piece.Width * zoom)), h = Math.Max(8, (int)(piece.Height * zoom));
        using var cut = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(cut))
        {
            g.InterpolationMode = zoom == 1 ? System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor : System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(picture, new Rectangle(0, 0, w, h), piece, GraphicsUnit.Pixel);
        }
        using var stream = new MemoryStream();
        cut.Save(stream, ImageFormat.Bmp);
        stream.Position = 0;
        var decoder = BitmapDecoder.CreateAsync(stream.AsRandomAccessStream()).AsTask().GetAwaiter().GetResult();
        using var soft = decoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied).AsTask().GetAwaiter().GetResult();
        var result = Engine!.RecognizeAsync(soft).AsTask().GetAwaiter().GetResult();
        foreach (var l in result.Lines)
        {
            if (l.Words.Count == 0)
            {
                continue;
            }
            double x0 = l.Words.Min(o => o.BoundingRect.X), y0 = l.Words.Min(o => o.BoundingRect.Y);
            double x1 = l.Words.Max(o => o.BoundingRect.X + o.BoundingRect.Width), y1 = l.Words.Max(o => o.BoundingRect.Y + o.BoundingRect.Height);
            lines.Add(new Line(l.Text, Rectangle.FromLTRB(piece.X + (int)(x0 / zoom), piece.Y + (int)(y0 / zoom), piece.X + (int)(x1 / zoom), piece.Y + (int)(y1 / zoom))));
        }
        return lines;
    }

    static readonly Regex DivineLine = new(@"divine\s*[o0]rb(s)?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly Regex AnnulLine = new(@"[o0]rb(s)?\s*[o0]f\s*annul", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static string? Wording(IEnumerable<Line> lines, string icon)
    {
        var rx = icon == "DivineOrb" ? DivineLine : icon == "AnnulmentOrb" ? AnnulLine : null;
        if (rx is null)
        {
            return null;
        }
        bool one = false, many = false;
        foreach (var l in lines)
        {
            foreach (Match m in rx.Matches(l.Text))
            {

                if (m.Groups[1].Success)
                {
                    many = true;
                }
                else
                {
                    one = true;
                }
            }
        }
        return one == many ? null : icon == "DivineOrb" ? (one ? FateValues.DivineOne : FateValues.DivineMany) : (one ? FateValues.AnnulOne : FateValues.AnnulMany);
    }

    static string Norm(string s) => new([.. s.ToUpperInvariant().Where(char.IsLetterOrDigit)]);

    static int Distance(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (var i = 0; i <= a.Length; i++)
        {
            d[i, 0] = i;
        }
        for (var j = 0; j <= b.Length; j++)
        {
            d[0, j] = j;
        }
        for (var i = 1; i <= a.Length; i++)
        {
            for (var j = 1; j <= b.Length; j++)
            {
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            }
        }
        return d[a.Length, b.Length];
    }

        public static bool Like(string read, string name)
    {
        string r = Norm(read), n = Norm(name);
        return n.Length > 0 && Math.Abs(r.Length - n.Length) <= 2 && Distance(r, n) <= Math.Max(1, n.Length / 6);
    }
}

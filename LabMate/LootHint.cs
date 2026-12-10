// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed class LootHint : Form
{
    static readonly Color Clear = Color.FromArgb(1, 2, 3);
    string text = "";
    bool busy, strong;

        public void Busy(bool on)
    {
        if (busy == on)
        {
            return;
        }
        busy = on;
        if (on)
        {
            text = I18n.T("ov.loot.reading");
        }
        Invalidate();
        Update();
    }

    public LootHint()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        BackColor = Clear;
        TransparencyKey = Clear;
        TopMost = true;
        DoubleBuffered = true;
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x8000000 | 0x8;
            return p;
        }
    }

    protected override bool ShowWithoutActivation => true;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        CaptureGuard.Register(Handle);
    }

        public void ShowOver(Rectangle game, string words, bool loud = false)
    {
        var k = Math.Max(0.6, game.Height / 1440.0);
        using var font = new Font(I18n.Family("Segoe UI Semibold"), (float)(21 * k), GraphicsUnit.Pixel);
        var size = TextRenderer.MeasureText(words, font);
        var w = size.Width + (int)(56 * k);
        var h = (int)(46 * k);
        var bounds = new Rectangle(game.Left + ((game.Width - w) / 2), game.Top + (int)(game.Height * 0.79), w, h);
        if (busy || (words == text && loud == strong && Bounds == bounds && Visible))
        {
            return;
        }
        text = words;
        strong = loud;
        Bounds = bounds;
        Invalidate();
        if (!Visible)
        {
            Show();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        var k = Math.Max(0.6, Height / 46.0);
        var r = new RectangleF(1, 1, Width - 3, Height - 3);
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        var d = r.Height;
        path.AddArc(r.X, r.Y, d, d, 90, 180);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
        path.CloseFigure();
        using var fill = new SolidBrush(strong && !busy ? Color.FromArgb(240, 60, 46, 12) : Color.FromArgb(232, 14, 17, 22));
        using var edge = new Pen(busy ? Color.FromArgb(79, 195, 138) : Color.FromArgb(242, 193, 78), (float)((strong ? 2.6 : 1.6) * k));
        g.FillPath(fill, path);
        g.DrawPath(edge, path);
        using var font = new Font(I18n.Family("Segoe UI Semibold"), (float)(21 * k), GraphicsUnit.Pixel);
        using var ink = new SolidBrush(busy ? Color.FromArgb(150, 235, 185) : Color.FromArgb(242, 220, 160));
        using var centre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(text, font, ink, r, centre);
    }
}

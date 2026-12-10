// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;

namespace LabMate;

sealed class FateButton : Form
{
    readonly Action pressed;
    readonly Action<double[]> moved;
    Rectangle game;
    Point downAt, downLocation;
    bool down, dragging;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public double[]? Spot { get; set; }

    public FateButton(Action pressed, Action<double[]> moved)
    {
        this.pressed = pressed;
        this.moved = moved;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.FromArgb(0x0E, 0x11, 0x16);
        Size = new Size(150, 44);
        Cursor = Cursors.Hand;
        DoubleBuffered = true;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x08000000 | 0x00000080 | 0x00000008;
            return p;
        }
    }

    const int WmMouseActivate = 0x0021, MaNoActivate = 3;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmMouseActivate)
        {
            m.Result = MaNoActivate;
            return;
        }
        base.WndProc(ref m);
    }

        public void Place(Rectangle game)
    {
        this.game = game;
        if (dragging)
        {
            return;
        }
        var k = Math.Clamp(game.Height / 1440.0, 0.6, 1.6);
        var size = new Size((int)(150 * k), (int)(44 * k));
        var at = Spot is [var fx, var fy]
            ? new Point(game.Left + (int)(Math.Clamp(fx, 0, 1) * (game.Width - size.Width)), game.Top + (int)(Math.Clamp(fy, 0, 1) * (game.Height - size.Height)))
            : new Point(game.Right - size.Width - (int)(24 * k), game.Top + (int)(game.Height * 0.38));
        if (Size != size)
        {
            Size = size;
            using var path = Rounded(new Rectangle(Point.Empty, size), size.Height / 2);
            Region = new Region(path);
            Invalidate();
        }
        if (Location != at)
        {
            Location = at;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var box = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Rounded(box, Height / 2);
        using var fill = new SolidBrush(Color.FromArgb(0x16, 0x1B, 0x24));
        using var edge = new Pen(Color.FromArgb(0xF2, 0xC1, 0x4E), Math.Max(1.5f, Height / 22f));
        g.FillPath(fill, path);
        g.DrawPath(edge, path);
        using var font = new Font(I18n.Family("Segoe UI"), Height * 0.34f, FontStyle.Bold, GraphicsUnit.Pixel);
        using var ink = new SolidBrush(Color.FromArgb(0xF2, 0xC1, 0x4E));
        using var centred = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(I18n.T("ov.fate.button"), font, ink, box, centred);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            down = true;
            dragging = false;
            downAt = Cursor.Position;
            downLocation = Location;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!down)
        {
            return;
        }
        var now = Cursor.Position;
        if (!dragging && Math.Abs(now.X - downAt.X) + Math.Abs(now.Y - downAt.Y) > 6)
        {
            dragging = true;
        }
        if (dragging)
        {
            Location = new Point(downLocation.X + now.X - downAt.X, downLocation.Y + now.Y - downAt.Y);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left || !down)
        {
            return;
        }
        down = false;
        if (!dragging)
        {
            pressed();
            return;
        }
        dragging = false;
        if (game.Width > Width && game.Height > Height)
        {
            Spot = [Math.Clamp((Left - game.Left) / (double)(game.Width - Width), 0, 1), Math.Clamp((Top - game.Top) / (double)(game.Height - Height), 0, 1)];
            moved(Spot);
        }
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (down && !Capture)
        {
            down = false;
            dragging = false;
        }
    }

    static GraphicsPath Rounded(Rectangle r, int radius)
    {
        var d = Math.Max(2, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

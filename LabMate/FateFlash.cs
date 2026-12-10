// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed class FateFlash : Form
{
    static FateFlash? one;
    readonly System.Windows.Forms.Timer fade = new() { Interval = 15 };
    DateTime started;

    FateFlash()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        BackColor = Color.White;
        Opacity = 0;
        fade.Tick += (_, _) =>
        {
            var t = (DateTime.UtcNow - started).TotalMilliseconds;
            if (t >= 220)
            {
                fade.Stop();
                Hide();
                return;
            }
            Opacity = 0.32 * (1 - (t / 220.0));
        };
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x8000000 | 0x8;
            return p;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _ = CaptureGuard.Register(Handle);
    }

    static System.Media.SoundPlayer? shutter;

        public static void Shutter()
    {
        try
        {
            shutter ??= new System.Media.SoundPlayer(Path.Combine(AppContext.BaseDirectory, "wwwroot", "art", "shutter.wav"));
            shutter.Play();
        }
        catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
        }
    }

    public static void Run(Rectangle window)
    {
        if (window.Width <= 0 || window.Height <= 0)
        {
            return;
        }
        one ??= new FateFlash();
        one.Bounds = window;
        one.started = DateTime.UtcNow;
        one.Opacity = 0.32;
        if (!one.Visible)
        {
            one.Show();
        }
        one.fade.Start();
    }
}

// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace LabMate;

static class CaptureGuard
{
    const uint Shown = 0, LeftOut = 0x11;

    [DllImport("user32.dll")]
    static extern bool SetWindowDisplayAffinity(IntPtr window, uint affinity);

    static readonly ConcurrentDictionary<IntPtr, bool> Windows = new();

    static readonly ConcurrentDictionary<IntPtr, bool> KeptOut = new();

    static uint Resting(IntPtr window) => !NoHide && (KeptOut.ContainsKey(window) || Over.ContainsKey(window)) ? LeftOut : Shown;

        public static volatile bool NoHide = false;

        public static bool Covered(params Rectangle[] areas)
    {
        foreach (var w in Windows.Keys)
        {
            if (IsWindowVisible(w) && GetWindowRect(w, out var r) && areas.Any(a => a.IntersectsWith(Rectangle.FromLTRB(r.L, r.T, r.R, r.B))))
            {
                return true;
            }
        }
        return false;
    }

        public static List<Rectangle> OverlaysOver(Rectangle area)
    {
        var out_ = new List<Rectangle>();
        foreach (var w in Windows.Keys)
        {
            if (IsWindowVisible(w) && GetWindowRect(w, out var r))
            {
                var rr = Rectangle.FromLTRB(r.L, r.T, r.R, r.B);
                if (rr.IntersectsWith(area))
                {
                    out_.Add(Rectangle.Intersect(rr, area));
                }
            }
        }
        return out_;
    }

        public static bool AnyOverlayIs(IntPtr w) => Windows.ContainsKey(w);

        public static bool AnyOverlayAt(Rectangle area)
    {
        foreach (var w in Windows.Keys)
        {
            if (GetWindowRect(w, out var r) && r.R > r.L && Rectangle.FromLTRB(r.L, r.T, r.R, r.B).IntersectsWith(area))
            {
                return true;
            }
        }
        return false;
    }

    static readonly ConcurrentDictionary<IntPtr, int> Over = new();

    [StructLayout(LayoutKind.Sequential)]
    struct Rect { public int L, T, R, B; }

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr window, out Rect r);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr window);

        public static ICollection<IntPtr> Registered => Windows.Keys;

        public static void KeepOut(IntPtr window, bool on)
    {
        lock (Gate)
        {
            if (on)
            {
                KeptOut[window] = true;
            }
            else
            {
                KeptOut.TryRemove(window, out _);
            }
            if (Enabled && depth == 0 && Windows.ContainsKey(window))
            {
                _ = SetWindowDisplayAffinity(window, Resting(window));
            }
        }
    }
    static readonly object Gate = new();
    static int depth;

    static bool enabled;

    public static bool Enabled
    {
        get => enabled;
        set
        {
            enabled = value;
            if (value)
            {
                foreach (var w in Windows.Keys)
                {
                    _ = SetWindowDisplayAffinity(w, Resting(w));
                }
            }
        }
    }

        public static bool Register(IntPtr window)
    {
        Windows[window] = true;
        if (Enabled)
        {
            _ = SetWindowDisplayAffinity(window, Resting(window));
        }
        return Enabled;
    }

    public static void Forget(IntPtr window)
    {
        Windows.TryRemove(window, out _);
        KeptOut.TryRemove(window, out _);
    }

    sealed class Done : IDisposable
    {
        int over;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref over, 1) == 1)
            {
                return;
            }
            lock (Gate)
            {
                if (--depth == 0)
                {
                    foreach (var w in Windows.Keys)
                    {
                        _ = SetWindowDisplayAffinity(w, Resting(w));
                    }
                }
            }
        }
    }

    sealed class Nothing : IDisposable
    {
        public void Dispose()
        {
        }
    }

    sealed class DoneOver(List<IntPtr> windows) : IDisposable
    {
        int over;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref over, 1) == 1)
            {
                return;
            }
            lock (Gate)
            {
                foreach (var w in windows)
                {
                    if (Over.AddOrUpdate(w, 0, (_, n) => n - 1) <= 0)
                    {
                        Over.TryRemove(w, out _);
                    }
                    if (depth == 0 && Windows.ContainsKey(w))
                    {
                        _ = SetWindowDisplayAffinity(w, Resting(w));
                    }
                }
            }
        }
    }

        public static IDisposable HideOver(params Rectangle[] areas)
    {
        if (NoHide || !Enabled || Windows.IsEmpty)
        {
            return new Nothing();
        }
        var hit = new List<IntPtr>();
        var changed = false;
        lock (Gate)
        {
            foreach (var w in Windows.Keys)
            {
                if (!IsWindowVisible(w) || !GetWindowRect(w, out var r))
                {
                    continue;
                }
                var wr = Rectangle.FromLTRB(r.L, r.T, r.R, r.B);
                if (!areas.Any(a => a.IntersectsWith(wr)))
                {
                    continue;
                }
                hit.Add(w);
                if (Over.AddOrUpdate(w, 1, (_, n) => n + 1) == 1 && depth == 0 && !KeptOut.ContainsKey(w))
                {
                    _ = SetWindowDisplayAffinity(w, LeftOut);
                    changed = true;
                }
            }
        }
        if (changed)
        {
            Thread.Sleep(40);
        }
        return hit.Count == 0 ? new Nothing() : new DoneOver(hit);
    }

        public static IDisposable Hide()
    {
        if (NoHide || !Enabled || Windows.IsEmpty)
        {
            return new Nothing();
        }
        bool first;
        lock (Gate)
        {
            first = depth++ == 0;
            if (first)
            {
                foreach (var w in Windows.Keys)
                {
                    _ = SetWindowDisplayAffinity(w, LeftOut);
                }
            }
        }
        if (first)
        {
            Thread.Sleep(40);
        }
        return new Done();
    }
}

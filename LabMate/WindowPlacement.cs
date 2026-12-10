// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing;

namespace LabMate;

public static class WindowPlacement
{
    public const int MinWidth = 720;
    public const int MinHeight = 480;

        public static Rectangle? Restore(WindowBounds? saved, IEnumerable<Rectangle> screens)
    {
        if (saved is null || saved.Width < MinWidth || saved.Height < MinHeight)
        {
            return null;
        }
        var rect = new Rectangle(saved.X, saved.Y, saved.Width, saved.Height);
        foreach (var screen in screens)
        {
            var visible = Rectangle.Intersect(rect, screen);
            if (visible.Width >= 200 && visible.Height >= 100)
            {
                return rect;
            }
        }
        return null;
    }
}

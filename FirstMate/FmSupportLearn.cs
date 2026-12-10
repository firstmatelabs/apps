// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    Point supportClickAt;
    DateTime supportLearnAt;
    Point supportTipAt;
    string? supportTipWaits;

    string SupportLearnedFile => Path.Combine(Path.GetDirectoryName(settingsFile) ?? ".", "support-sigs-learned.json");

        Rectangle SupportTipBox(Rectangle g)
    {
        var h = g.Height;
        var k = Math.Max(1, UiTipFactor);
        var tip = Rectangle.FromLTRB(g.Left, supportTipAt.Y - (int)(0.62 * h * k), supportTipAt.X + (int)(0.45 * h * k), supportTipAt.Y + (int)(0.30 * h * k));
        return Rectangle.Intersect(Rectangle.Union(tip, FmSkillSockets.PanelBox(g)), g);
    }

    void SupportLearnCheck(Bitmap pic, int h, List<FmSkillSockets.Row> rows, string why)
    {
        if (!why.Contains("left down", StringComparison.Ordinal) || skillSigs is null)
        {
            return;
        }
        var at = supportClickAt;
        if (FmSkillSockets.SocketAt(rows, h, at.X - skillBox.Left, at.Y - skillBox.Top) is not { } hit)
        {
            return;
        }
        var sock = hit.Row.Sockets[hit.Slot];

        if (sock.Kind is not (FmSkillSockets.Kind.Filled or FmSkillSockets.Kind.Unknown) || sock.Names is not null)
        {
            return;
        }
        if ((DateTime.UtcNow - supportLearnAt).TotalSeconds < 2)
        {
            return;
        }
        supportLearnAt = DateTime.UtcNow;
        var say = $"slot {hit.Slot + 1}, {sock.Guess ?? "no guess"}";
        try
        {
            BeginInvoke(() =>
            {
                if (supportTipWaits is { } old)
                {
                    log.Write($"Skills sockets: the tooltip look for {old} never came: still unknown");
                }
                supportTipAt = at;
                supportTipWaits = say;
                log.Write($"Skills sockets: a click on an unknown support ({say}): reading the game's tooltip for its name in a moment");
                LookAsk(LookKind.SupportTip, "a support's tooltip", 450);
            });
        }
        catch (InvalidOperationException)
        {

        }
    }

        void SupportTipLook()
    {
        if (supportTipWaits is not { } say || skillSigs is not { } sigs || !ScreenGame(out var g))
        {
            return;
        }
        supportTipWaits = null;
        var h = g.Height;
        var at = supportTipAt;
        var box = SupportTipBox(g);
        var panel = FmSkillSockets.PanelBox(g);
        void Say(string t) => log.Write($"Skills sockets: {say}: {t}");
        var now = Cursor.Position;
        if (Math.Pow(now.X - at.X, 2) + Math.Pow(now.Y - at.Y, 2) > Math.Pow(0.025 * h, 2))
        {
            Say("the mouse has left the socket, so the tooltip may be another gem's: still unknown");
            return;
        }
        if (CaptureGuard.NoHide && CaptureGuard.Covered(box))
        {
            Say("an overlay covers the tooltip: still unknown");
            return;
        }
        if (LookCut(box, raw: true) is not { } grab)
        {
            Say("no picture of the tooltip: still unknown");
            return;
        }
        ScreenReadPic(grab, async b =>
        {
            using var list = FmScreenRead.Cut(b, new Rectangle(panel.X - box.X, panel.Y - box.Y, panel.Width, panel.Height));
            var hit = FmSkillSockets.SocketAt(FmSkillSockets.Read(list, h, sigs), h, at.X - panel.X, at.Y - panel.Y);
            var sock = hit is { } x ? x.Row.Sockets[x.Slot] : null;
            var fp = hit is { } y && sock is { Kind: FmSkillSockets.Kind.Filled, Names: null } ? FmSkillSockets.FpAt(list, h, y.Slot, y.Row.Y, sigs.N) : null;
            return (Sock: sock, Fp: fp, Lines: fp is null ? [] : (await FmScreenRead.Lines(b)).Select(l => l.Text).ToList());
        }, r =>
        {
            if (r.Fp is not { } fp)
            {
                Say(r.Sock is null ? "the socket is covered: still unknown" : "the socket now reads " + FmSkillSockets.Say(r.Sock) + ": nothing to learn");
                return;
            }
            if (FmSkillSockets.NameIn(r.Lines, sigs) is not { } found)
            {
                Say($"no support's name in the tooltip ({r.Lines.Count} lines: {ScreenWords(string.Join(" / ", r.Lines.Take(6)))}): still unknown");
                return;
            }
            lock (sigs.Icons)
            {
                sigs.Icons.Add((found, fp));
            }
            var kept = "";
            try
            {
                var file = SupportLearnedFile;
                var all = File.Exists(file) ? JsonSerializer.Deserialize<List<JsonElement>>(File.ReadAllText(file)) ?? [] : [];
                all.Add(JsonSerializer.SerializeToElement(new { names = found, fp, at = DateTime.Now.ToString("s"), was = r.Sock?.Guess }));
                File.WriteAllText(file, JsonSerializer.Serialize(all));
            }
            catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
            {
                kept = " (not saved: " + e.GetType().Name + ")";
            }
            Say($"learned {FmSkillSockets.FamilyName(found)}'s icon from the tooltip; known from the next read on{kept}");
            skillLastSig = null;
        });
    }
}

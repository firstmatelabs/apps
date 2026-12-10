// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    JsonObject? ReportArrow()
    {
        var r = arrowEnd is { } end
            ? new JsonObject { ["at"] = end.Name, ["x"] = Math.Round(end.X), ["y"] = Math.Round(end.Y), ["shown"] = arrowShown, ["degrees"] = Math.Round(arrowDeg), ["he"] = mapGuess is { Ready: true } q ? FormattableString.Invariant($"{q.X:0},{q.Y:0}") : "not known" }
            : new JsonObject { ["at"] = "", ["shown"] = false };
        if (!arrowShown)
        {
            r["hidden"] = arrowHid.Length > 0 ? arrowHid : "no reason given";
            r["hiddenFor"] = Math.Round((DateTime.UtcNow - arrowHidAt).TotalSeconds);
            r["windows"] = string.Join(", ", asideOpen);
            r["page"] = arrowWhy;
        }
        return r;
    }

        internal static JsonArray ReportPresses(string log) => new([.. log.Split('\n').Where(l => Regex.IsMatch(l, @"^\S+ \S+ (Press|Look): ")).TakeLast(8).Select(l => (JsonNode?)JsonValue.Create(l.Length > 240 ? l[..240] : l))]);

        internal static int ReportSame(IEnumerable<string> lines, string step, string choice) => step.Length == 0 || choice is "" or "Other" ? 0 : lines.Count(l => l.Split(" | ") is { Length: > 4 } p && p[3] == step && p[4] == choice);

        async Task<string> ReportHeard(string wav)
    {
        if (!File.Exists(wav)) { return ""; }
        if (WhisperFolder() is null) { await Task.WhenAny(FetchWhisper(), Task.Delay(90000)); }
        if (WhisperFolder() is not { } folder) { return ""; }
        try
        {
            var info = new ProcessStartInfo(Path.Combine(folder, "whisper-cli.exe")) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = folder, StandardOutputEncoding = Encoding.UTF8 };
            foreach (var a in new[] { "-m", WhisperModel, "-f", Path.GetFullPath(wav), "-l", "en", "-nt", "-np", "-t", "2", "--prompt", "Path of Exile, First Mate, the guide, the arrow, the step, the overlay, waypoint, checkpoint, Skill Gem, Support Gem, Spirit Gem." }) { info.ArgumentList.Add(a); }
            if (File.Exists(Path.Combine(folder, VadModel))) { info.ArgumentList.Add("--vad"); info.ArgumentList.Add("-vm"); info.ArgumentList.Add(VadModel); }
            using var p = Process.Start(info);
            if (p is null) { return ""; }
            try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            var read = p.StandardOutput.ReadToEndAsync();
            _ = p.StandardError.ReadToEndAsync();
            if (await Task.WhenAny(read, Task.Delay(60000)) != read)
            {
                try { p.Kill(); } catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception) { }
                return "";
            }
            return string.Join(" ", (await read).Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && l[0] is not ('[' or '(')));
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or IOException or InvalidOperationException)
        {
            log.Write("Report a Problem: the voice note as words, " + e.Message);
            return "";
        }
    }
}

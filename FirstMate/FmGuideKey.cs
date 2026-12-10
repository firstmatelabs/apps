// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    int guideVk;
    string guideKeyName = "";
    bool guideKeyDown;
    System.Windows.Forms.Timer? guideKeys;

    string GuideKeyFile => Path.Combine(root, "guide-key.json");

    void GuideKeyStart()
    {
        try
        {
            if (File.Exists(GuideKeyFile))
            {
                var k = JsonDocument.Parse(File.ReadAllText(GuideKeyFile)).RootElement;
                guideVk = k.TryGetProperty("vk", out var vk) && vk.ValueKind == JsonValueKind.Number ? Math.Clamp(vk.GetInt32(), 0, 254) : 0;
                guideKeyName = guideVk == 0 ? "" : k.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            log.Write("Guide key: " + e.Message);
        }
        GuideKeyWatch();
    }

        void GuideKeyWatch()
    {
        if (guideVk > 0 && guideKeys is null)
        {
            guideKeys = new System.Windows.Forms.Timer { Interval = 40 };
            guideKeys.Tick += (_, _) => GuideKeyTick();
            guideKeys.Start();
        }
        else if (guideVk <= 0 && guideKeys is not null)
        {
            guideKeys.Stop();
            guideKeys.Dispose();
            guideKeys = null;
            guideKeyDown = false;
        }
    }

    void GuideKeyTick()
    {
        if (guideVk <= 0)
        {
            return;
        }
        var down = (GetAsyncKeyState(guideVk) & 0x8000) != 0;
        if (down && !guideKeyDown && FateGame(out _))
        {
            Post(new { type = "fmguidedone" });
        }
        guideKeyDown = down;
    }

    void GuideKeyTell() => Post(new { type = "fmguidekey", vk = guideVk, name = guideKeyName });

    bool GuideKeyMessage(string type, JsonElement message)
    {
        switch (type)
        {
            case "guidekeyget":
                GuideKeyTell();
                return true;
            case "guidekeyset":
                guideVk = message.TryGetProperty("vk", out var vk) && vk.ValueKind == JsonValueKind.Number ? Math.Clamp(vk.GetInt32(), 0, 254) : 0;
                var name = guideVk == 0 ? "" : message.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                guideKeyName = name.Length > 24 ? name[..24] : name;
                try
                {
                    File.WriteAllText(GuideKeyFile, JsonSerializer.Serialize(new { vk = guideVk, name = guideKeyName }));
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    log.Write("Guide key: " + e.Message);
                }
                GuideKeyWatch();
                GuideKeyTell();
                return true;
            case "guidesave":
                GuideSave(message);
                return true;
            case "guideload":
                GuideLoad(message);
                return true;
            case "guidewrong":
                Post(new { type = "fmguidewrong", id = message.TryGetProperty("id", out var wid) && wid.ValueKind == JsonValueKind.String ? wid.GetString() : "", ok = GuideWrong(message) });
                return true;
        }
        return false;
    }

    string GuideStateDir => Path.Combine(root, "guide-state");

    static string GuideStateName(JsonElement message)
    {
        var key = message.TryGetProperty("key", out var k) && k.ValueKind == JsonValueKind.String ? k.GetString() ?? "" : "";
        if (key.Length == 0 || key.Length > 80)
        {
            return "";
        }

        var mark = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(System.Text.Encoding.UTF8.GetBytes(key)))[..8];
        return string.Concat(key.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '_')) + "_" + mark + ".json";
    }

    void GuideSave(JsonElement message)
    {
        var name = GuideStateName(message);
        var state = message.TryGetProperty("state", out var s) && s.ValueKind == JsonValueKind.String ? s.GetString() ?? "" : "";
        if (name.Length == 0 || state.Length < 2 || state.Length > 200_000)
        {
            return;
        }
        try
        {
            Directory.CreateDirectory(GuideStateDir);
            var file = Path.Combine(GuideStateDir, name);
            File.WriteAllText(file + ".tmp", state);
            File.Move(file + ".tmp", file, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Guide progress could not be saved to its file: " + e.Message);
        }
    }

    void GuideLoad(JsonElement message)
    {
        var name = GuideStateName(message);
        var key = message.TryGetProperty("key", out var k) && k.ValueKind == JsonValueKind.String ? k.GetString() ?? "" : "";
        string? state = null;
        try
        {
            var file = name.Length > 0 ? Path.Combine(GuideStateDir, name) : "";
            if (file.Length > 0 && File.Exists(file) && new FileInfo(file).Length <= 200_000)
            {
                state = File.ReadAllText(file);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Guide progress could not be read from its file: " + e.Message);
        }
        Post(new { type = "fmguidestate", key, state });
    }

        bool GuideWrong(JsonElement message)
    {
        if (!FmSharing)
        {
            return false;
        }
        static string Text(JsonElement m, string name, int max)
        {
            var s = m.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "").Trim() : "";
            return s.Length > max ? s[..max] : s;
        }
        var id = Text(message, "id", 80);
        if (id.Length == 0)
        {
            return false;
        }
        var marks = message.TryGetProperty("marks", out var ms) && ms.ValueKind == JsonValueKind.Array
            ? ms.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Take(40).Select(x => { var s = x.GetString() ?? ""; return s.Length > 60 ? s[..60] : s; }).ToArray()
            : [];
        var z = zoneEntry;
        ReportProblem("fm-guide-step", "Guide step is wrong: " + id, new
        {
            step = id,
            text = Text(message, "text", 160),
            zone = Text(message, "zone", 40),
            here = Text(message, "here", 40),
            seed = z?.Seed ?? hereSeed,
            game = z is null ? zoneGame : zoneEntryGame,
            words = Text(message, "words", 200),
            marks,
        }, "guide|" + id + "|" + Text(message, "words", 200));
        log.Write("Guide step flagged as wrong: " + id);
        return true;
    }
}

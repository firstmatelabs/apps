// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;

namespace LabMate;

public sealed record SetupCheck(string Id, string Name, string State, string Text)
{
        public string? PageName { get; init; }
    public string? PageText { get; init; }

        public static SetupCheck Of(string id, string nameKey, string state, string textKey, params (string Name, object? Value)[] vars) =>
        new(id, I18n.En(nameKey), state, I18n.En(textKey, vars)) { PageName = I18n.T(nameKey), PageText = I18n.T(textKey, vars) };
}

public sealed class GameSetup
{
    readonly string file;
    DateTime stamp;
    readonly Dictionary<string, string> values = new(StringComparer.OrdinalIgnoreCase);

    public GameSetup()
    {
        file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games", "Path of Exile", "production_Config.ini");
    }

    public bool Found { get; private set; }

        public void Refresh()
    {
        try
        {
            var info = new FileInfo(file);
            if (!info.Exists)
            {
                Found = false;
                values.Clear();
                return;
            }
            if (Found && info.LastWriteTimeUtc == stamp)
            {
                return;
            }
            stamp = info.LastWriteTimeUtc;
            values.Clear();
            var section = "";
            using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            while (reader.ReadLine() is { } line)
            {
                line = line.Trim().TrimStart('﻿');
                if (line.StartsWith('[') && line.EndsWith(']'))
                {
                    section = line[1..^1];
                    continue;
                }
                if (section is not ("DISPLAY" or "UI" or "ACTION_KEYS"))
                {
                    continue;
                }
                var at = line.IndexOf('=', StringComparison.Ordinal);
                if (at > 0)
                {
                    values[line[..at].Trim()] = line[(at + 1)..].Trim();
                }
            }
            Found = true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Found = false;
        }
    }

    string? Text(string key) => values.TryGetValue(key, out var v) ? v : null;
    bool? Flag(string key) => Text(key) is { } v ? v.Equals("true", StringComparison.OrdinalIgnoreCase) : null;
    double? Number(string key) => Text(key) is { } v && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var n) ? n : null;

        public string? Option(string key) => Text(key);

    public bool? TrueFullScreen => Flag("fullscreen");
    public int? Width => (int?)Number("resolution_width");
    public int? Height => (int?)Number("resolution_height");
        public bool HighlightIsAlt => Text("highlight") is { } v && v.Split(' ')[0] == "18";

        public IEnumerable<SetupCheck> Checks()
    {
        if (!Found)
        {
            yield return SetupCheck.Of("options", "app.check.options.name", "warn", "app.check.options.unread");
            yield break;
        }
        yield return TrueFullScreen == true
            ? SetupCheck.Of("window", "app.check.window.name", "fail", "app.check.window.fullscreen")
            : Width is { } w && Height is { } h ? SetupCheck.Of("window", "app.check.window.name", "ok", "app.check.window.size", ("w", w), ("h", h))
            : SetupCheck.Of("window", "app.check.window.name", "ok", "app.check.window.ok");
    }
}

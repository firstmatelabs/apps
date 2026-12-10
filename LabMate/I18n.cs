// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;

namespace LabMate;

public static class I18n
{
        public static readonly (string Code, string Name)[] Languages =
    [
        ("en", "English"), ("ko", "한국어"), ("th", "ไทย"), ("ru", "Русский"), ("pt", "Português"), ("es", "Español"),
        ("de", "Deutsch"), ("fr", "Français"), ("ja", "日本語"), ("zh", "繁體中文"),
    ];

    static readonly Lock gate = new();
    static Dictionary<string, string> english = [];
    static Dictionary<string, string> current = [];
    static bool loaded;

        public static string Lang { get; private set; } = "en";

        public static int Version { get; private set; }

    static string Folder => Path.Combine(AppContext.BaseDirectory, "wwwroot", "i18n");

    static Dictionary<string, string> Load(string code)
    {
        try
        {
            var file = Path.Combine(Folder, code + ".json");
            if (File.Exists(file) && JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(file)) is { } all)
            {
                return all.Where(p => p.Value.ValueKind == JsonValueKind.String && !p.Key.StartsWith('_'))
                    .ToDictionary(p => p.Key, p => p.Value.GetString() ?? "", StringComparer.Ordinal);
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }
        return [];
    }

    static void EnsureLoaded()
    {
        if (loaded)
        {
            return;
        }
        lock (gate)
        {
            if (!loaded)
            {
                english = Load("en");
                current = english;
                loaded = true;
            }
        }
    }

        public static void SetLanguage(string code)
    {
        EnsureLoaded();
        code = Languages.Any(l => l.Code == code) ? code : "en";
        if (code == Lang)
        {
            return;
        }
        var next = code == "en" ? english : Load(code);
        lock (gate)
        {
            current = next;
            Lang = code;
            Version++;
        }
    }

        public static string T(string key, params (string Name, object? Value)[] vars)
    {
        EnsureLoaded();
        var table = current;
        if (!table.TryGetValue(key, out var s) && !english.TryGetValue(key, out s))
        {
            s = key;
        }
        return Fill(s, vars);
    }

        public static string Or(string key, string fallback, params (string Name, object? Value)[] vars)
    {
        EnsureLoaded();
        return current.TryGetValue(key, out var s) || english.TryGetValue(key, out s) ? Fill(s, vars) : fallback;
    }

        public static string En(string key, params (string Name, object? Value)[] vars)
    {
        EnsureLoaded();
        return Fill(english.TryGetValue(key, out var s) ? s : key, vars);
    }

    static string Fill(string s, (string Name, object? Value)[] vars)
    {
        foreach (var (name, value) in vars)
        {
            s = s.Replace("{" + name + "}", Convert.ToString(value, CultureInfo.InvariantCulture) ?? "", StringComparison.Ordinal);
        }
        return s;
    }

        public static string Resolve(string? setting, string? gameLanguage)
    {
        if (!string.IsNullOrEmpty(setting) && setting != "auto" && Languages.Any(l => l.Code == setting))
        {
            return setting;
        }
        if (!string.IsNullOrEmpty(gameLanguage) && Languages.Any(l => l.Code == gameLanguage))
        {
            return gameLanguage;
        }
        var windows = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return Languages.Any(l => l.Code == windows) ? windows : "en";
    }

        public static CultureInfo Culture => Lang switch
    {
        "en" => CultureInfo.InvariantCulture,
        "zh" => CultureInfo.GetCultureInfo("zh-TW"),
        _ => CultureInfo.GetCultureInfo(Lang),
    };

        public static string FontFamily => Lang switch
    {
        "ko" => "Malgun Gothic",
        "th" => "Leelawadee UI",
        "ja" => "Yu Gothic UI",
        "zh" => "Microsoft JhengHei UI",
        _ => "Segoe UI",
    };

        public static string Family(string latin) => Lang is "ko" or "th" or "ja" or "zh" ? FontFamily : latin;
}

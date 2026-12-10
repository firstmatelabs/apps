// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    const int PlannerMaxFiles = 200;
    const long PlannerMaxBytes = 1_000_000;
    static string? plannerTestFolder;
    static readonly HashSet<string> plannerUnnamed = new(StringComparer.Ordinal), plannerUnnamedLogged = new(StringComparer.Ordinal);

    static string PlannerStarters => Path.Combine(AppContext.BaseDirectory, "starters");

    static string PlannerFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games", "Path of Exile 2", "BuildPlanner");
    string PlannerPickFile => Path.Combine(root, "planner-poe2.txt");

    [GeneratedRegex(@"(?:Level|Lvl)\s*(\d+)(?:\s*-\s*(\d+))?(\+)?", RegexOptions.IgnoreCase)]
    private static partial Regex PlannerLevelRe();

    bool PlannerMessage(string type, JsonElement message)
    {
        if (type is not ("fmplannerget" or "fmplannerpick"))
        {
            return false;
        }
        if (type == "fmplannerpick")
        {
            var key = message.TryGetProperty("build", out var b) && b.ValueKind == JsonValueKind.String ? (b.GetString() ?? "") : "";
            try
            {
                if (key.Length == 0)
                {

                    File.WriteAllText(PlannerPickFile, "-");
                }
                else
                {
                    File.WriteAllText(PlannerPickFile, key);
                }
                log.Write("Build Planner: " + (key.Length == 0 ? "no build followed" : "following a build"));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                log.Write("Build Planner: the pick couldn't be saved (" + e.Message + ")");
            }
        }
        PlannerPost();
        return true;
    }

    FileSystemWatcher? plannerWatch;

        void PlannerWatchStart()
    {
        if (plannerWatch is not null)
        {
            return;
        }
        var dir = Path.GetDirectoryName(PlannerFolder);
        if (dir is null || !Directory.Exists(dir))
        {
            return;
        }
        try
        {
            plannerWatch = new FileSystemWatcher(dir, "*.build") { IncludeSubdirectories = true, NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite };
            void Seen(object? _, FileSystemEventArgs e)
            {
                try
                {
                    BeginInvoke(() =>
                    {

                        log.Write("Build Planner: a .build file " + e.ChangeType.ToString().ToLowerInvariant() + ", the list is read again");
                        PlannerGameSeen();
                    });
                }
                catch (InvalidOperationException)
                {

                }
            }
            plannerWatch.Created += Seen;
            plannerWatch.Renamed += (o, e) => Seen(o, e);
            plannerWatch.Deleted += Seen;
            plannerWatch.EnableRaisingEvents = true;
            FormClosed += (_, _) => plannerWatch?.Dispose();
            log.Write("Build Planner: watching for new .build files");
        }
        catch (Exception e) when (e is IOException or ArgumentException or UnauthorizedAccessException)
        {
            log.Write("Build Planner: new files can't be watched (" + e.Message + ")");
        }
    }

    void PlannerPost()
    {
        PlannerWatchStart();
        string picked = "";
        try
        {
            picked = File.Exists(PlannerPickFile) ? File.ReadAllText(PlannerPickFile).Trim() : "";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            picked = "";
        }
        var declined = picked == "-";
        plannerTestFolder = null;
        var builds = PlannerRead();
        lock (plannerUnnamed)
        {
            var fresh = plannerUnnamed.Where(x => plannerUnnamedLogged.Add(x)).ToList();
            if (fresh.Count > 0)
            {
                log.Write("Build Planner: no game name for gem ids " + string.Join(", ", fresh) + " (shown from the id)");
            }
        }
        if (picked.Length > 0 && !builds.Any(x => x.Key == picked))
        {
            picked = "";
        }

        var fromGame = false;
        var several = false;
        if (picked.Length == 0 && !declined && plannerGameFiles.Count > 0)
        {

            DateTime GameWritten(PlannerBuild b) => b.Files.Where(plannerGameFiles.Contains).Select(f => Path.Combine(PlannerFolder, f))
                .Where(File.Exists).Select(File.GetLastWriteTimeUtc).DefaultIfEmpty(DateTime.MinValue).Max();
            var loaded = builds.Where(b => b.Files.Any(plannerGameFiles.Contains)).Select(b => (b, at: GameWritten(b))).Where(x => x.at > DateTime.MinValue)
                .OrderByDescending(x => x.at).Select(x => x.b).ToList();
            if (loaded.Count > 0)
            {
                picked = loaded[0].Key;
                fromGame = true;
                several = loaded.Count > 1;
            }
        }
        Post(new
        {
            type = "fmplanner",
            folder = PlannerFolder,
            picked,
            fromGame,
            several,
            declined,
            builds = builds.Select(x => new
            {
                key = x.Key,
                name = x.Name,
                author = x.Author,
                link = x.Link,
                ascendancy = x.Ascendancy,
                cut = x.Cut,
                inGame = x.Files.Any(plannerGameFiles.Contains),
                stages = x.Stages.Select(s => new
                {
                    name = s.Name,
                    from = s.From,
                    to = s.To,
                    passives = s.Passives,
                    order = s.Order,
                    skills = s.Skills.Select(k => new { name = k.Name, from = k.From, to = k.To, supports = k.Supports, gem = k.Gem, colour = PlannerColour(k.Name), supportColours = k.Supports.Select(PlannerColour) }),
                    gear = s.Gear.Select(g => new { slot = g.Slot, item = g.Item, mods = g.Mods, from = g.From, to = g.To }),
                }),
            }),
        });
    }

        sealed record PlannerSkill(string Name, int From, int To, List<string> Supports, bool Gem = true);
    sealed record PlannerGear(string Slot, string Item, List<string> Mods, int From, int To);
        sealed record PlannerStage(string Name, int From, int To, int Passives, List<string> Order, List<PlannerSkill> Skills, List<PlannerGear> Gear);
        sealed record PlannerBuild(string Key, string Name, string Author, string Link, string Ascendancy, List<PlannerStage> Stages, List<string> Files, DateTime Written, bool Cut = false);
    const int PlannerTitleMax = 40;

    [GeneratedRegex(@"\[BuildPlanner\] Successfully loaded build 'file:(?<path>.+)'\s*$")]
    private static partial Regex PlannerLoadedRe();

    readonly HashSet<string> plannerGameFiles = new(StringComparer.OrdinalIgnoreCase);
    System.Windows.Forms.Timer? plannerGameTimer;

    bool PlannerGameFile(string line)
    {
        if (!line.Contains("[BuildPlanner] Successfully loaded build '", StringComparison.Ordinal) || PlannerLoadedRe().Match(line) is not { Success: true } m)
        {
            return false;
        }
        var path = m.Groups["path"].Value;
        var name = path[(path.LastIndexOfAny(['/', '\\']) + 1)..];
        return name.Length is > 0 and <= 200 && plannerGameFiles.Count < PlannerMaxFiles && plannerGameFiles.Add(name);
    }

        void PlannerGameSeen()
    {
        if (plannerGameTimer is null)
        {
            plannerGameTimer = new System.Windows.Forms.Timer { Interval = 1500 };
            plannerGameTimer.Tick += (_, _) =>
            {
                plannerGameTimer.Stop();
                PlannerPost();
            };
            FormClosed += (_, _) => plannerGameTimer?.Dispose();
        }
        plannerGameTimer.Stop();
        plannerGameTimer.Start();
    }

        void PlannerLogLine(string line)
    {
        if (PlannerGameFile(line))
        {
            PlannerGameSeen();
        }
    }

        void Planner2FromTail(string[] lines)
    {
        var any = false;
        foreach (var l in lines)
        {
            any |= PlannerGameFile(l.TrimEnd('\r'));
        }
        if (any)
        {
            PlannerGameSeen();
        }
    }

        static List<PlannerBuild> PlannerRead()
    {
        var found = new List<(string Key, string Part, string Author, string Link, string Asc, PlannerStage Stage, string File, DateTime Written, bool Cut)>();
        try
        {

            var folders = new[] { PlannerFolder, plannerTestFolder ?? "" }.Where(f => f.Length > 0 && Directory.Exists(f)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            var files = folders.SelectMany(f => Directory.EnumerateFiles(f, "*.build", new EnumerationOptions { RecurseSubdirectories = true, MaxRecursionDepth = 1, IgnoreInaccessible = true }))
                .Take(PlannerMaxFiles).Concat(Directory.Exists(PlannerStarters) ? Directory.EnumerateFiles(PlannerStarters, "*.build") : []);
            foreach (var path in files)
            {

                if (Path.GetFileName(Path.GetDirectoryName(path) ?? "").StartsWith('_'))
                {
                    continue;
                }
                try
                {
                    if (new FileInfo(path).Length > PlannerMaxBytes)
                    {
                        continue;
                    }
                    using var doc = JsonDocument.Parse(File.ReadAllText(path));
                    var r = doc.RootElement;
                    string S(string n) => r.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "").Trim() : "";
                    var title = S("name");

                    var cut = r.TryGetProperty("name", out var rawName) && rawName.ValueKind == JsonValueKind.String && (rawName.GetString() ?? "").Length >= PlannerTitleMax;
                    if (title.Length == 0)
                    {
                        title = Path.GetFileNameWithoutExtension(path);
                    }
                    var dash = title.IndexOf(" - ", StringComparison.Ordinal);
                    var stageName = dash > 0 ? title[..dash].Trim() : title;
                    var part = dash > 0 ? title[(dash + 3)..].Trim() : "";
                    var link = S("link");
                    var author = S("author");

                    var key = link.Length > 0 ? link : part.Length > 0 ? part : Path.GetFileName(path);

                    if (plannerTestFolder is { Length: > 0 } tf && path.StartsWith(tf, StringComparison.OrdinalIgnoreCase))
                    {
                        key = "test:" + key;
                        part = (part.Length > 0 ? part : stageName) + " (Test)";
                    }
                    if (path.StartsWith(PlannerStarters, StringComparison.OrdinalIgnoreCase))
                    {
                        key = "starter:" + part;
                        part += " (Not Tested)";
                        cut = false;
                    }
                    var lv = PlannerLevelRe().Match(stageName);
                    int from = 1, to = 100;
                    if (lv.Success)
                    {
                        from = int.Parse(lv.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                        to = lv.Groups[2].Success ? int.Parse(lv.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture) : lv.Groups[3].Success ? 100 : from;
                    }
                    var skills = new List<PlannerSkill>();
                    if (r.TryGetProperty("skills", out var sk) && sk.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var s in sk.EnumerateArray())
                        {

                            if (s.TryGetProperty("id", out var pid) && (pid.GetString() ?? "").Contains("PlayerDefault", StringComparison.Ordinal))
                            {
                                continue;
                            }
                            var (a, z) = PlannerInterval(s);
                            var sup = s.TryGetProperty("support_skills", out var ss) && ss.ValueKind == JsonValueKind.Array
                                ? ss.EnumerateArray().Select(x => PlannerGemName(x.TryGetProperty("id", out var i) ? i.GetString() : null)).Where(x => x.Length > 0).ToList() : [];
                            var name = PlannerGemName(s.TryGetProperty("id", out var id) ? id.GetString() : null);

                            if (PlannerDjinn.FirstOrDefault(d => name.StartsWith(d.Split(',')[0] + "'s ", StringComparison.Ordinal)) is { } djinn)
                            {
                                name = djinn;
                            }
                            if (PlannerDjinn.Contains(name) && skills.FindIndex(x => x.Name == name) is var had and >= 0)
                            {
                                var h = skills[had];
                                skills[had] = h with { From = Math.Min(h.From, a), To = Math.Max(h.To, z), Supports = [.. h.Supports.Union(sup)] };
                                continue;
                            }
                            if (name.Length > 0)
                            {
                                skills.Add(new PlannerSkill(name, a, z, sup, PlannerGemNames.Value.Count == 0 || PlannerGemNames.Value.ContainsKey(PlannerLetters(name))));
                            }
                        }
                    }
                    var gear = new List<PlannerGear>();
                    if (r.TryGetProperty("inventory_slots", out var inv) && inv.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var g in inv.EnumerateArray())
                        {
                            var text = g.TryGetProperty("additional_text", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() ?? "" : "";
                            var lines = text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                            if (lines.Length == 0)
                            {
                                continue;
                            }
                            var slotId = g.TryGetProperty("inventory_id", out var si) && si.ValueKind == JsonValueKind.String ? si.GetString() ?? "" : "";
                            var x = g.TryGetProperty("slot_x", out var sx) && sx.ValueKind == JsonValueKind.Number ? sx.GetInt32() : 0;
                            var (a, z) = PlannerInterval(g);
                            var mods = lines.Skip(1).Select(m => Regex.Replace(m, @"^\d+\.\s*", "")).Take(8).ToList();
                            gear.Add(new PlannerGear(PlannerSlot(slotId, x), lines[0], mods, a, z));
                        }
                    }
                    var order = r.TryGetProperty("passives", out var p) && p.ValueKind == JsonValueKind.Array
                        ? p.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Object && x.TryGetProperty("id", out var i) && i.ValueKind == JsonValueKind.String ? i.GetString() ?? "" : "")
                            .Where(x => x.Length is > 0 and <= 80).Distinct().ToList() : [];
                    var passives = order.Count;
                    found.Add((key, part, author, link, PlannerAscendancy(S("ascendancy")), new PlannerStage(stageName, from, to, passives, order.Take(200).ToList(), skills, gear), Path.GetFileName(path), File.GetLastWriteTimeUtc(path), cut));
                }
                catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or InvalidOperationException or FormatException or OverflowException)
                {

                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return [];
        }
        return found.GroupBy(x => x.Key).Select(g =>
        {
            var longest = g.OrderByDescending(x => x.Part.Length).First();
            var name = longest.Part;
            if (name.Length == 0)
            {
                name = g.First().Stage.Name;
            }
            var stages = g.Select(x => x.Stage).OrderBy(x => x.From).ThenBy(x => x.To).ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList();
            return new PlannerBuild(g.Key, name, g.First().Author, g.First().Link, g.Select(x => x.Asc).FirstOrDefault(x => x.Length > 0) ?? "", stages, g.Select(x => x.File).ToList(), g.Max(x => x.Written), longest.Cut);
        }).OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

        static readonly Lazy<Dictionary<string, string>> PlannerColours = new(() =>
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-gem-colours.json")));
            foreach (var p in doc.RootElement.GetProperty("colours").EnumerateObject())
            {
                d[p.Name] = p.Value.GetString() ?? "";
                d.TryAdd("~" + PlannerLetters(p.Name), p.Value.GetString() ?? "");
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {

        }
        return d;
    });

    static string PlannerColour(string name)
    {
        var n = name.Replace(" (ascendancy skill)", "", StringComparison.Ordinal);
        return PlannerColours.Value.TryGetValue(n, out var c) || PlannerColours.Value.TryGetValue("~" + PlannerLetters(n), out c) ? c : "";
    }

    static (int From, int To) PlannerInterval(JsonElement e)
    {
        if (e.TryGetProperty("level_interval", out var li) && li.ValueKind == JsonValueKind.Array && li.GetArrayLength() == 2
            && li[0].ValueKind == JsonValueKind.Number && li[1].ValueKind == JsonValueKind.Number)
        {
            return (li[0].GetInt32(), li[1].GetInt32());
        }
        return (1, 100);
    }

        static readonly Dictionary<string, string> PlannerGemAlias = new(StringComparer.OrdinalIgnoreCase)
    {
        ["WolfPounce"] = "Pounce",
    };

        static readonly Lazy<Dictionary<string, string>> PlannerGemNames = new(() =>
    {
        var out_ = new Dictionary<string, string>(StringComparer.Ordinal);
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-skill-tiers.json")));
            foreach (var p in doc.RootElement.GetProperty("tiers").EnumerateObject())
            {
                out_.TryAdd(PlannerLetters(p.Name), p.Name);
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {

        }
        return out_;
    });

    static readonly string[] PlannerDjinn = ["Kelari, the Tainted Sands (ascendancy skill)", "Ruzhan, the Blazing Sword (ascendancy skill)", "Navira, the Last Mirage (ascendancy skill)"];

    static string PlannerLetters(string s) => Regex.Replace(s, "[^A-Za-z0-9]", "").ToLowerInvariant();

        static readonly HashSet<string> PlannerSmallWords = new(StringComparer.Ordinal) { "Of", "The", "And", "In", "To", "A", "On", "For", "With" };

        static readonly Lazy<Dictionary<string, string>> PlannerGemIds = new(() =>
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-gem-ids.json")));
            foreach (var p in doc.RootElement.GetProperty("ids").EnumerateObject())
            {
                d[p.Name] = p.Value.GetString() ?? "";
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {

        }
        return d;
    });

        static string PlannerGemName(string? id)
    {
        var last = (id ?? "").Split('/').LastOrDefault() ?? "";
        if (PlannerGemIds.Value.TryGetValue(last, out var real) && real.Length > 0)
        {
            return real + (last.Contains("Ascendancy", StringComparison.Ordinal) ? " (ascendancy skill)" : "");
        }
        if (last.Length > 0 && PlannerGemIds.Value.Count > 0)
        {
            lock (plannerUnnamed)
            {
                plannerUnnamed.Add(last);
            }
        }
        last = Regex.Replace(last, "^(SkillGem|SupportGem|Gem)", "");
        var asc = last.StartsWith("Ascendancy", StringComparison.Ordinal);
        last = Regex.Replace(last, "^Ascendancy", "");
        if (last.Length == 0)
        {
            return "";
        }
        if (PlannerGemAlias.TryGetValue(last, out var renamed))
        {
            return renamed + (asc ? " (ascendancy skill)" : "");
        }
        if (!asc && PlannerGemNames.Value.TryGetValue(PlannerLetters(last), out var known))
        {
            return known;
        }
        var words = Regex.Replace(last, "(?<=[a-z0-9])(?=[A-Z])", " ").Trim().Split(' ').ToList();
        for (var i = 1; i < words.Count; i++)
        {
            if (PlannerSmallWords.Contains(words[i]))
            {
                words[i] = words[i].ToLowerInvariant();
            }
        }
        if (words.Count > 1)
        {
            var roman = words[^1] switch { "Two" => "II", "Three" => "III", "Four" => "IV", _ => null };
            if (roman is not null)
            {
                words[^1] = roman;
            }
        }
        return string.Join(' ', words) + (asc ? " (ascendancy skill)" : "");
    }

    static string PlannerSlot(string id, int x) => Regex.Replace(id, @"\d+$", "") switch
    {
        "Weapon" => id.EndsWith('2') ? "Weapon set 2" : "Weapon",
        "Offhand" => id.EndsWith('2') ? "Off hand set 2" : "Off hand",
        "Helm" => "Helmet",
        "BodyArmour" => "Body armour",
        "Gloves" => "Gloves",
        "Boots" => "Boots",
        "Amulet" => "Amulet",
        "Belt" => "Belt",
        "Ring" => id.EndsWith('2') ? "Right ring" : "Left ring",
        "Flask" => x == 0 ? "Life flask" : "Mana flask",
        "Charm" => "Charm " + (x + 1),
        var other => other,
    };

        static string PlannerAscendancy(string a) => a switch
    {
        "Sorceress3" => "Disciple of Varashta",
        _ => Regex.Replace(a, @"\d+$", ""),
    };
}

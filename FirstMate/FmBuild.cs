// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LabMate;

sealed partial class MainForm
{
    const int BuildMaxCode = 400_000;
    const int BuildMaxXml = 8_000_000;
    Dictionary<string, string[]>? tree1Names;
    Dictionary<string, int>? poe2SkillTiers;

    string BuildFile(string game) => Path.Combine(root, "build-" + (game == "poe2" ? "poe2" : "poe1") + ".txt");

    bool BuildMessage(string type, JsonElement message)
    {
        if (type is not ("fmbuildget" or "fmbuildset" or "fmbuildclear"))
        {
            return false;
        }
        var game = message.TryGetProperty("game", out var g) && g.ValueKind == JsonValueKind.String && g.GetString() == "poe2" ? "poe2" : "poe1";
        var problem = "";
        try
        {
            if (type == "fmbuildset")
            {
                var code = message.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.String ? (c.GetString() ?? "").Trim() : "";

                if (Regex.Match(code, @"^(?:https?://)?(?:www\.)?pobb\.in/(?:u/[\w-]+/)?(?<id>[\w-]{4,40})/?(?:raw)?$", RegexOptions.IgnoreCase) is { Success: true } pobb)
                {
                    var id = pobb.Groups["id"].Value;
                    _ = Task.Run(async () =>
                    {
                        string? fetched = null;
                        try
                        {
                            using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(15) };
                            http.DefaultRequestHeaders.UserAgent.ParseAdd("FirstMate/" + Version);
                            fetched = (await http.GetStringAsync("https://pobb.in/" + id + "/raw")).Trim();
                        }
                        catch (Exception e) when (e is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException)
                        {
                        }
                        BeginInvoke(() =>
                        {
                            var why = "";
                            if (fetched is null)
                            {
                                why = "pobb.in couldn't be reached. Try again, or paste the build code itself";
                            }
                            else if (fetched.Length > BuildMaxCode || PobXml(fetched) is not { } x2 || BuildView(x2, game) is null)
                            {
                                why = "That pobb.in page has no Path of Building code we can read";
                            }
                            else
                            {
                                try
                                {
                                    File.WriteAllText(BuildFile(game), fetched);
                                    log.Write("Build: a build was saved for " + game + " from pobb.in");
                                }
                                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                                {
                                    why = "The build couldn't be saved on this PC";
                                }
                            }
                            if (why.Length > 0)
                            {
                                log.Write("Build: pobb.in link not imported (" + why + ")");
                            }
                            Post(new { type = "fmbuild", game, build = LoadBuild(game), imported = BuildImported(game), problem = why });
                        });
                    });
                    return true;
                }
                if (Regex.IsMatch(code, @"^https?://", RegexOptions.IgnoreCase))
                {
                    problem = "That's a link. Open it, copy the build code itself and paste that here";
                }
                else if (code.Length > BuildMaxCode || PobXml(code) is not { } xml || BuildView(xml, game) is null)
                {
                    problem = "That isn't a Path of Building code. In Path of Building press Import/Export Build, then Copy, and paste it here";
                }
                else
                {
                    File.WriteAllText(BuildFile(game), code);
                    log.Write("Build: a build was saved for " + game);
                }
            }
            else if (type == "fmbuildclear")
            {
                File.Delete(BuildFile(game));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            problem = "The build couldn't be saved on this PC";
        }
        Post(new { type = "fmbuild", game, build = LoadBuild(game), imported = BuildImported(game), problem });
        if (type != "fmbuildget" && game == "poe1")
        {
        }
        return true;
    }

        string? BuildImported(string game)
    {
        try
        {
            var path = BuildFile(game);
            return File.Exists(path) ? File.GetLastWriteTime(path).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

        object? LoadBuild(string game)
    {
        try
        {
            var path = BuildFile(game);
            return File.Exists(path) && PobXml(File.ReadAllText(path)) is { } xml ? BuildView(xml, game) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

        static string? PobXml(string? code)
    {
        var t = (code ?? "").Trim();
        if (t.Length < 40)
        {
            return null;
        }
        try
        {
            var b64 = t.Replace('-', '+').Replace('_', '/');
            b64 = b64.PadRight(b64.Length + (4 - b64.Length % 4) % 4, '=');
            using var input = new MemoryStream(Convert.FromBase64String(b64));
            using var z = new ZLibStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();
            var buffer = new byte[81920];
            int n;
            while ((n = z.Read(buffer, 0, buffer.Length)) > 0)
            {
                output.Write(buffer, 0, n);
                if (output.Length > BuildMaxXml)
                {
                    return null;
                }
            }
            return Encoding.UTF8.GetString(output.ToArray());
        }
        catch (Exception ex) when (ex is FormatException or InvalidDataException or IOException)
        {
            return null;
        }
    }

    sealed record BuildGem(string Name, int Level, bool Support);
    sealed record BuildGroup(string Label, string Slot, bool Main, List<BuildGem> Gems);

        static List<BuildGroup> BuildGroups(XElement root)
    {
        var build = root.Element("Build");
        var main = (int?)build?.Attribute("mainSocketGroup") ?? 0;
        var skills = root.Element("Skills");
        var set = skills?.Elements("SkillSet").FirstOrDefault(s => (string?)s.Attribute("id") == (string?)skills.Attribute("activeSkillSet")) ?? skills?.Elements("SkillSet").FirstOrDefault() ?? skills;
        var groups = new List<BuildGroup>();
        if (set is null)
        {
            return groups;
        }
        var index = 0;
        foreach (var skill in set.Elements("Skill"))
        {
            index++;
            if ((string?)skill.Attribute("enabled") == "false")
            {
                continue;
            }
            var gems = skill.Elements("Gem").Where(x => (string?)x.Attribute("enabled") != "false").Select(x =>
            {
                var name = (string?)x.Attribute("nameSpec") is { Length: > 0 } ns ? ns : (string?)x.Attribute("skillId") ?? "?";
                var id = ((string?)x.Attribute("gemId") ?? "") + "|" + ((string?)x.Attribute("skillId") ?? "");
                var support = id.Contains("Support", StringComparison.OrdinalIgnoreCase);
                return new BuildGem(name.Length > 60 ? name[..60] : name, (int?)x.Attribute("level") ?? 0, support);
            }).ToList();
            if (gems.Count == 0)
            {
                continue;
            }

            gems = gems.OrderBy(x => x.Support).ToList();
            groups.Add(new BuildGroup(((string?)skill.Attribute("label") ?? "").Trim(), ((string?)skill.Attribute("slot") ?? "").Trim(), index == main, gems));
        }
        return groups;
    }

        static XElement? BuildXmlRoot(string xml)
    {
        using var text = new StringReader(xml);
        using var reader = System.Xml.XmlReader.Create(text, new System.Xml.XmlReaderSettings { DtdProcessing = System.Xml.DtdProcessing.Prohibit, XmlResolver = null });
        return XDocument.Load(reader).Root;
    }

    object? BuildView(string xml, string game)
    {
        XElement? root;
        try
        {
            root = BuildXmlRoot(xml);
        }
        catch (System.Xml.XmlException)
        {
            return null;
        }
        if (root is null || !root.Name.LocalName.Equals("PathOfBuilding", StringComparison.OrdinalIgnoreCase) && !root.Name.LocalName.StartsWith("PathOfBuilding", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        var build = root.Element("Build");
        var cls = (string?)build?.Attribute("className") ?? "";
        var asc = (string?)build?.Attribute("ascendClassName") ?? "";
        if (asc == "None")
        {
            asc = "";
        }
        var tree = root.Element("Tree");
        var spec = (int.TryParse((string?)tree?.Attribute("activeSpec"), out var a) && a >= 1 ? tree!.Elements("Spec").Skip(a - 1).FirstOrDefault() : null)
            ?? tree?.Elements("Spec").FirstOrDefault();
        var nodes = ((string?)spec?.Attribute("nodes") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        List<string>? keystones = null, notables = null;
        if (game == "poe1" && Tree1Names() is { } names)
        {
            keystones = [];
            notables = [];
            foreach (var id in nodes)
            {
                if (names.TryGetValue(id, out var n) && n.Length == 2)
                {
                    (n[0] == "K" ? keystones : notables).Add(n[1]);
                }
            }
        }
        var groups = BuildGroups(root);

        var over = spec?.Descendants("AttributeOverride").FirstOrDefault();
        int Count(string name) => ((string?)over?.Attribute(name) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length;
        var attrs = over is null ? null : new { str = Count("strNodes"), dex = Count("dexNodes"), @int = Count("intNodes") };
        return new
        {
            attrs,
            className = cls,
            ascendancy = asc,
            level = (int?)build?.Attribute("level") ?? 0,
            groups = groups.Select(x => new { label = x.Label, slot = x.Slot, main = x.Main, gems = x.Gems.Select(m => new { name = m.Name, level = m.Level, support = m.Support }) }),
            nodes = nodes.Length,
            keystones,
            notables,
        };
    }

        Dictionary<string, string[]>? Tree1Names()
    {
        if (tree1Names is null)
        {
            try
            {
                tree1Names = JsonSerializer.Deserialize<Dictionary<string, string[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "tree1-notables.json")));
            }
            catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
            {
                log.Write("Build: the passive names could not be read (" + e.Message + ")");
            }
        }
        return tree1Names;
    }

    Dictionary<string, int>? Poe2SkillTiers()
    {
        if (poe2SkillTiers is null)
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "gamedata", "poe2-skill-tiers.json")));
                poe2SkillTiers = doc.RootElement.GetProperty("tiers").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetInt32(), StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException)
            {
                log.Write("Build: the gem tiers could not be read (" + e.Message + ")");
            }
        }
        return poe2SkillTiers;
    }

        List<(string Text, Color Color)>? UncutGemLines(string text)
    {
        var m = Regex.Match(text, @"Uncut (Skill|Support|Spirit) Gem(?:\s*\(Level (\d+)\))?");
        if (!m.Success)
        {
            return null;
        }
        var kind = m.Groups[1].Value;
        var level = m.Groups[2].Success ? int.Parse(m.Groups[2].Value) : Regex.Match(text, @"(?m)^Level: (\d+)") is { Success: true } lv ? int.Parse(lv.Groups[1].Value) : 0;
        var white = FmLook.Main;
        var grey = FmLook.Second;
        var gold = FmLook.Head;
        var green = FmLook.Green;
        var lines = new List<(string, Color)> { ($"Uncut {kind} Gem" + (level > 0 ? $" (Level {level})" : ""), gold) };
        string? xml = null;
        try
        {
            var path = BuildFile("poe2");
            xml = File.Exists(path) ? PobXml(File.ReadAllText(path)) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            xml = null;
        }
        XElement? rootEl = null;
        try
        {
            rootEl = xml is null ? null : BuildXmlRoot(xml);
        }
        catch (System.Xml.XmlException)
        {
            rootEl = null;
        }
        if (rootEl is null)
        {
            lines.Add(("Import your build on the Build page to see what to cut", grey));
            return lines;
        }
        var gems = BuildGroups(rootEl).SelectMany(x => x.Gems).GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase).Select(x => x.OrderByDescending(y => y.Level).First()).ToList();
        var tiers = Poe2SkillTiers() ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (kind == "Skill")
        {
            var skills = gems.Where(x => !x.Support && tiers.ContainsKey(x.Name)).OrderBy(x => tiers[x.Name]).ToList();
            var can = skills.Where(x => level == 0 || tiers[x.Name] <= level).ToList();
            var later = skills.Where(x => level > 0 && tiers[x.Name] > level).ToList();
            lines.Add((can.Count > 0 ? "Your build can cut this into" : "None of your build's skills can be cut from this level", white));
            lines.AddRange(can.Take(8).Select(x => ("✓ " + x.Name + (x.Level > 0 ? $" (your build has it at level {x.Level})" : ""), green)));
            lines.AddRange(later.Take(4).Select(x => ($"· {x.Name} needs a level {tiers[x.Name]} uncut gem", grey)));
        }
        else
        {

            var list = kind == "Support" ? gems.Where(x => x.Support).ToList() : gems.Where(x => !x.Support && !tiers.ContainsKey(x.Name)).ToList();
            lines.Add((list.Count > 0 ? (kind == "Support" ? "Supports in your build" : "Spirit and other skills in your build") : "Your build has none of these", white));
            lines.AddRange(list.Take(10).Select(x => ("· " + x.Name + (x.Level > 0 ? $" (level {x.Level})" : ""), green)));
        }
        return lines;
    }
}

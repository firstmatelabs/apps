// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
        const string FmAtlasLeagueStart = "2026/11/13";

    static readonly Regex FmAtlasLine = new(@"^(\d{4}/\d\d/\d\d \d\d:\d\d:\d\d) .*Successfully (allocated|unallocated) passive skill id: ((?i:atlas)\S*?), name: (.*)$", RegexOptions.Compiled);
    readonly Dictionary<int, HashSet<string>> fmAtlasTrees = [];
    readonly List<object> fmAtlasRecent = [];
    bool fmAtlasRead, fmAtlasReading;
    string fmAtlasLast = "";

    string FmAtlasTreesFile => Path.Combine(root, "atlas-trees.json");

    sealed record FmAtlasSwitch(string At, int Tree);

        List<FmAtlasSwitch> FmAtlasSwitches()
    {
        try
        {
            if (File.Exists(FmAtlasTreesFile) && JsonSerializer.Deserialize<List<FmAtlasSwitch>>(File.ReadAllText(FmAtlasTreesFile)) is { Count: > 0 } list)
            {
                return list;
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }
        return [new(FmAtlasLeagueStart, 1)];
    }

    static int FmAtlasTreeAt(List<FmAtlasSwitch> switches, string when)
    {
        var tree = 1;
        foreach (var s in switches)
        {
            if (string.CompareOrdinal(when, s.At) >= 0)
            {
                tree = s.Tree;
            }
        }
        return tree;
    }

    int FmAtlasCurrentTree => FmAtlasTreeAt(FmAtlasSwitches(), "9999");

    static void FmAtlasApply(string line, HashSet<string> have, List<object> recent, ref string last)
    {
        var m = FmAtlasLine.Match(line);
        if (!m.Success)
        {
            return;
        }
        var on = m.Groups[2].Value == "allocated";
        if (on)
        {
            have.Add(m.Groups[3].Value);
        }
        else
        {
            have.Remove(m.Groups[3].Value);
        }
        last = m.Groups[1].Value;
        recent.Add(new { when = m.Groups[1].Value, on, name = m.Groups[4].Value.Trim() });
        if (recent.Count > 40)
        {
            recent.RemoveAt(0);
        }
    }

        void FmAtlasReadAll()
    {
        if (fmAtlasRead || fmAtlasReading)
        {
            FmAtlasSend();
            return;
        }
        fmAtlasReading = true;
        var path = LogPath;
        var switches = FmAtlasSwitches();
        _ = Task.Run(() =>
        {
            var trees = new Dictionary<int, HashSet<string>>();
            var recent = new List<object>();
            var last = "";
            try
            {
                using var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var r = new StreamReader(f);
                string? line;
                while ((line = r.ReadLine()) is not null)
                {
                    if (line.Length < 19 || string.CompareOrdinal(line, 0, FmAtlasLeagueStart, 0, FmAtlasLeagueStart.Length) < 0
                        || !line.Contains("passive skill id: atlas", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    var tree = FmAtlasTreeAt(switches, line[..19]);
                    if (!trees.TryGetValue(tree, out var set))
                    {
                        trees[tree] = set = [];
                    }
                    FmAtlasApply(line, set, recent, ref last);
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {

            }
            BeginInvoke(() =>
            {
                foreach (var (tree, set) in trees)
                {
                    fmAtlasTrees[tree] = set;
                }
                fmAtlasRecent.AddRange(recent);
                fmAtlasLast = last;
                fmAtlasRead = true;
                fmAtlasReading = false;
                FmAtlasSend();
            });
        });
    }

        void FmAtlasLogLine(string line)
    {
        if (catchingUp || !fmAtlasRead || !line.Contains("passive skill id: atlas", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }
        var tree = FmAtlasCurrentTree;
        if (!fmAtlasTrees.TryGetValue(tree, out var set))
        {
            fmAtlasTrees[tree] = set = [];
        }
        FmAtlasApply(line, set, fmAtlasRecent, ref fmAtlasLast);
        FmAtlasSend();
    }

    void FmAtlasSend()
    {
        var tree = FmAtlasCurrentTree;
        var ids = fmAtlasTrees.TryGetValue(tree, out var set) ? set.ToArray() : [];
        Post(new { type = "fmatlaspassives", ready = fmAtlasRead, ids, last = fmAtlasLast, recent = fmAtlasRecent.AsEnumerable().Reverse().Take(12).ToArray(), tree });
    }

    bool FmAtlasMessage(string type, JsonElement message)
    {
        if (type == "fmatlasget")
        {
            FmAtlasReadAll();
            return true;
        }
        if (type != "fmatlastree")
        {
            return false;
        }
        var tree = message.TryGetProperty("tree", out var t) && t.TryGetInt32(out var n) && n is >= 1 and <= 3 ? n : 1;
        if (tree != FmAtlasCurrentTree)
        {
            var list = FmAtlasSwitches();
            list.Add(new(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture), tree));
            try
            {
                File.WriteAllText(FmAtlasTreesFile, JsonSerializer.Serialize(list));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
            log.Write("Atlas: now on tree " + tree);
        }
        FmAtlasSend();
        return true;
    }
}

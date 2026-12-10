// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

static class FmCharNames
{
        public static string Loose(string n) => new([.. (n ?? "").Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant)]);

        public static string Clean(string read) => new([.. (read ?? "").Trim().Where(c => char.IsLetterOrDigit(c) || c == '_')]);

        public static string FromScreen(string read, IReadOnlyCollection<string> logNames, IReadOnlyCollection<string> others, string? current)
    {
        var clean = Clean(read);
        var key = Loose(clean);
        if (key.Length == 0)
        {
            return clean;
        }
        var cur = current is { Length: > 0 } ? current : null;
        string? Among(IEnumerable<string> names)
        {
            var hits = names.Where(n => Loose(n) == key).Distinct(StringComparer.Ordinal).ToList();
            if (hits.Count == 0)
            {
                return null;
            }
            if (hits.Count == 1)
            {
                return hits[0];
            }

            if (cur is not null && hits.Contains(cur, StringComparer.Ordinal))
            {
                return cur;
            }
            return hits.FirstOrDefault(h => string.Equals(h, clean, StringComparison.OrdinalIgnoreCase))
                ?? hits.OrderBy(h => Dist(h.ToLowerInvariant(), clean.ToLowerInvariant())).ThenBy(h => h, StringComparer.Ordinal).First();
        }
        var logHit = Among(logNames);
        if (logHit is not null)
        {
            return logHit;
        }
        var seen = Among(others.Concat(cur is not null ? [cur] : Array.Empty<string>()));
        if (seen is not null)
        {
            return seen;
        }
        return clean.Length > 1 ? clean[0] + clean[1..].ToLowerInvariant() : clean;
    }

        public static string Canon(string name, IReadOnlyCollection<string> logNames)
    {
        if (string.IsNullOrEmpty(name) || logNames.Contains(name, StringComparer.Ordinal))
        {
            return name;
        }
        var key = Loose(name);
        var hits = logNames.Where(n => Loose(n) == key).Distinct(StringComparer.Ordinal).ToList();
        return hits.Count == 1 && IsLostSpelling(name, hits[0]) ? hits[0] : name;
    }

        static bool IsLostSpelling(string name, string logName)
        => name.All(char.IsLetterOrDigit) && !string.Equals(name, logName, StringComparison.Ordinal)
           && string.Equals(name, new string([.. logName.Where(char.IsLetterOrDigit)]), StringComparison.OrdinalIgnoreCase);

    static int Dist(string a, string b)
    {
        var d = new int[b.Length + 1];
        for (var j = 0; j <= b.Length; j++) d[j] = j;
        for (var i = 1; i <= a.Length; i++)
        {
            var prev = d[0];
            d[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var t = d[j];
                d[j] = Math.Min(Math.Min(d[j] + 1, d[j - 1] + 1), prev + (a[i - 1] == b[j - 1] ? 0 : 1));
                prev = t;
            }
        }
        return d[b.Length];
    }
}

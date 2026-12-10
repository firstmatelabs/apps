// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.RegularExpressions;

namespace LabMate;

public static partial class PathScrub
{
    public const string Neutral = "%USERPROFILE%";

    static readonly string Profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        public static string Clean(string text) => Clean(text, Profile, Environment.UserName);

    public static string Clean(string text, string profile, string userName)
    {
        var clean = OwnFolder(text, profile);
        clean = AnyUserFolder().Replace(clean, Neutral);
        foreach (var n in names)
        {
            clean = NoName(clean, n);
        }
        return userName.Length < 2 ? clean : Regex.Replace(clean, @"(?<![\p{L}\p{N}_])" + Regex.Escape(userName) + @"(?![\p{L}\p{N}_])", "user", RegexOptions.IgnoreCase);
    }

    static volatile string[] names = [];
    static readonly object NamesLock = new();

    public static void Name(string? name)
    {
        if (name is not { Length: > 1 } || name.ToLowerInvariant() is "true" or "false" or "null")
        {
            return;
        }
        lock (NamesLock)
        {
            if (!names.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                names = [.. names, name];
            }
        }
    }

    static string NoName(string text, string name) => text.Contains(name, StringComparison.OrdinalIgnoreCase)
        ? Regex.Replace(text, @"(?<![\p{L}\p{N}_])" + Regex.Escape(name) + @"(?![\p{L}\p{N}_])", "(name)", RegexOptions.IgnoreCase) : text;

        public static string ToPage(string json) => OwnFolder(json, Profile);

        public static string FromPage(string json) => FromPage(json, Profile);

    public static string ToPage(string json, string profile) => OwnFolder(json, profile);

    public static string FromPage(string json, string profile) => profile.Length == 0 ? json : json.Replace(Neutral, profile.Replace(@"\", @"\\"), StringComparison.OrdinalIgnoreCase);

    static string OwnFolder(string text, string profile)
    {
        if (profile.Length == 0)
        {
            return text;
        }
        foreach (var form in new[] { profile.Replace(@"\", @"\\"), profile, profile.Replace('\\', '/') })
        {
            text = text.Replace(form, Neutral, StringComparison.OrdinalIgnoreCase);
        }
        return text;
    }

    [GeneratedRegex(@"\b[A-Za-z]:[\\/]{1,2}Users[\\/]{1,2}[^\\/""'\r\n:*?<>| ]+", RegexOptions.IgnoreCase)]
    private static partial Regex AnyUserFolder();
}

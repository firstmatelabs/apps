// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LabMate;

public sealed class WindowBounds
{
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("width")] public int Width { get; set; }
    [JsonPropertyName("height")] public int Height { get; set; }
    [JsonPropertyName("maximized")] public bool Maximized { get; set; }
}

public sealed class AppSettings
{
    [JsonPropertyName("window")] public WindowBounds? Window { get; set; }
    [JsonPropertyName("shrineRoute")] public bool ShrineRoute { get; set; }
        [JsonPropertyName("exactRooms")] public bool ExactRooms { get; set; }
    [JsonPropertyName("roomNumbers")] public bool RoomNumbers { get; set; } = true;
    [JsonPropertyName("hiddenDoors")] public bool HiddenDoors { get; set; } = true;
        [JsonPropertyName("labTimer")] public bool LabTimer { get; set; }
        [JsonPropertyName("lastRunSeconds")] public int LastRunSeconds { get; set; }
        [JsonPropertyName("fontSkip")] public bool FontSkip { get; set; }
        [JsonPropertyName("lootReminders")] public bool LootReminders { get; set; } = true;

        [JsonPropertyName("fateFlash")] public bool FateFlash { get; set; } = true;

        [JsonPropertyName("fateShutter")] public bool FateShutter { get; set; }

        [JsonPropertyName("fateShutterDefaulted")] public bool FateShutterDefaulted { get; set; }

        [JsonPropertyName("fateShutterOff102")] public bool FateShutterOff102 { get; set; }
        [JsonPropertyName("missedLootMaps")] public int MissedLootMaps { get; set; }
        [JsonPropertyName("requestsTold")] public HashSet<string> RequestsTold { get; set; } = [];

        [JsonPropertyName("labExtras")] public bool LabExtras { get; set; }
    [JsonPropertyName("labExtrasOff")] public List<string> LabExtrasOff { get; set; } = [];
    [JsonPropertyName("planner")] public bool Planner { get; set; } = true;
        [JsonPropertyName("overlay")] public bool Overlay { get; set; } = true;
    [JsonPropertyName("overlayGuide")] public bool OverlayGuide { get; set; } = true;
    [JsonPropertyName("overlayLeft")] public bool OverlayLeft { get; set; }
        [JsonPropertyName("fateButtonAt")] public double[]? FateButtonAt { get; set; }
    [JsonPropertyName("voice")] public bool Voice { get; set; } = true;
        [JsonPropertyName("fates")] public bool Fates { get; set; } = true;
        [JsonPropertyName("fateKey")] public string FateKey { get; set; } = "ControlKey";

        [JsonPropertyName("fateTrade")] public bool FateTrade { get; set; }

        [JsonPropertyName("fateSsfCurrency")] public bool FateSsfCurrency { get; set; }
    [JsonPropertyName("fateGold")] public bool FateGold { get; set; }

        [JsonPropertyName("fateTradeDefaulted")] public bool FateTradeDefaulted { get; set; }
        [JsonPropertyName("fateProfile")] public string? FateProfile { get; set; }
        [JsonPropertyName("fateProfileRules")] public int FateProfileRules { get; set; }
        [JsonPropertyName("fateSlots")] public int FateSlots { get; set; } = 2;
        [JsonPropertyName("hideFromRecordings")] public bool HideFromRecordings { get; set; } = true;
        [JsonPropertyName("overlayPlaces")] public Dictionary<string, OverlayPlace> OverlayPlaces { get; set; } = [];
        [JsonPropertyName("overlaySpotSize")] [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? OverlaySpotSize { get; set; }
    [JsonPropertyName("overlaySpotSets")] [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string, Dictionary<string, OverlayPlace>>? OverlaySpotSets { get; set; }
        [JsonPropertyName("pageCacheFor")] [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? PageCacheFor { get; set; }
        [JsonPropertyName("welcomed")] public bool Welcomed { get; set; }
        [JsonPropertyName("welcomeCurrent")] public bool WelcomeCurrent { get; set; }
        [JsonPropertyName("downloadReported")] public bool DownloadReported { get; set; }
        [JsonPropertyName("startWithWindows")] public bool StartWithWindows { get; set; } = true;
        [JsonPropertyName("traySetUp")] public bool TraySetUp { get; set; }
        [JsonPropertyName("installId")] public string? InstallId { get; set; }

        [JsonPropertyName("overlayTaught")] public bool OverlayTaught { get; set; }
        [JsonPropertyName("labRuns")] public int LabRuns { get; set; }
        [JsonPropertyName("runsFinished")] public int RunsFinished { get; set; }
    [JsonPropertyName("runAskedAt")] public DateTime? RunAskedAt { get; set; }
    [JsonPropertyName("discordAsked")] public bool DiscordAsked { get; set; }
    [JsonPropertyName("discordJoined")] public bool DiscordJoined { get; set; }
        [JsonPropertyName("helpAsked")] public bool HelpAsked { get; set; }
        [JsonPropertyName("firstMateBannerClosed")] public bool FirstMateBannerClosed { get; set; }
    [JsonPropertyName("seenFirstMateCard")] public bool SeenFirstMateCard { get; set; }
    [JsonPropertyName("seenWhatsNew")] public string? SeenWhatsNew { get; set; }
        [JsonPropertyName("fateTeachSeen")] public bool FateTeachSeen { get; set; }
        [JsonPropertyName("fateUsed")] public bool FateUsed { get; set; }
        [JsonPropertyName("fateZoneSeen")] public bool FateZoneSeen { get; set; }
    [JsonPropertyName("startCounted")] public bool StartCounted { get; set; }

        [JsonPropertyName("firstMarkKind")] public string? FirstMarkKind { get; set; }
        [JsonPropertyName("sentDownloadIds")] public List<string> SentDownloadIds { get; set; } = [];
        [JsonPropertyName("language")] public string Language { get; set; } = "auto";
        [JsonPropertyName("gameLanguage")] public string? GameLanguage { get; set; }
    [JsonPropertyName("gameFolder")] public string GameFolder { get; set; } = @"C:\Program Files (x86)\Steam\steamapps\common\Path of Exile";

    static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static AppSettings Load(string file)
    {
        try
        {
            if (File.Exists(file) && JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(file)) is { } s)
            {
                return s;
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }
        return new AppSettings();
    }

    public void Save(string file)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file + ".tmp", JsonSerializer.Serialize(this, Options));
            File.Move(file + ".tmp", file, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }
}

public sealed class AppLog(string path)
{
    readonly Lock gate = new();

    public string File => path;

    public void Write(string text)
    {
        lock (gate)
        {
            try
            {
                var info = new FileInfo(path);
                if (info.Exists && info.Length > 1_000_000)
                {
                    var all = System.IO.File.ReadAllLines(path);
                    System.IO.File.WriteAllLines(path, all[(all.Length / 2)..]);
                }
                System.IO.File.AppendAllText(path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {PathScrub.Clean(text)}{Environment.NewLine}");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        }
    }

        public string[] Tail(int lines)
    {
        lock (gate)
        {
            try
            {
                var all = System.IO.File.ReadAllLines(path);
                return all[Math.Max(0, all.Length - lines)..];
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return [];
            }
        }
    }
}

// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{

    readonly System.Collections.Concurrent.ConcurrentDictionary<string, DateTime> fmVoiceAsked = new(StringComparer.Ordinal);
    readonly object fmVoiceFiles = new();
    bool fmVoiceSynced;

    static bool FmVoiceKeyOk(string? clip) => clip is { Length: 24 } && clip.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');

    void FmVoiceLater(string key) => fmVoiceAsked[key] = DateTime.UtcNow.AddMinutes(5);

        void FmVoiceFetch(string text)
    {
        var key = ClipWords(text);
        if (key.Length == 0 || (fmVoiceAsked.TryGetValue(key, out var until) && DateTime.UtcNow < until))
        {
            return;
        }
        fmVoiceAsked[key] = DateTime.MaxValue;
        var asked = DateTime.UtcNow;
        _ = Task.Run(async () =>
        {
            try
            {
                var answer = await FmPost("fm/voice", new { install = InstallId(), text });
                using var doc = answer is null ? null : JsonDocument.Parse(answer);
                if (doc is null || !doc.RootElement.TryGetProperty("key", out var k) || k.GetString() is not { } clip || !FmVoiceKeyOk(clip))
                {
                    log.Write("Voice: asked labmate.gg for \"" + text + "\": " + (answer is null ? "no answer" : answer.Length > 120 ? answer[..120] : answer));
                    FmVoiceLater(key);
                    return;
                }
                log.Write("Voice: asked labmate.gg for \"" + text + "\": " + (doc.RootElement.TryGetProperty("status", out var s) ? s.GetString() : "?"));
                for (var i = 0; i < 30; i++)
                {
                    if (await FmVoiceDownload(key, clip))
                    {
                        var late = (DateTime.UtcNow - asked).TotalSeconds;
                        log.Write($"Voice: \"{text}\" made and kept ({late:0.0} s)");
                        if (late <= 20)
                        {
                            BeginInvoke(() => NaturalSay(text));
                        }
                        return;
                    }
                    await Task.Delay(2000);
                }
                log.Write("Voice: \"" + text + "\" not made within a minute; asked again next time");
                FmVoiceLater(key);
            }
            catch (Exception e)
            {
                log.Write("Voice: asking for \"" + text + "\" failed: " + e.Message);
                FmVoiceLater(key);
            }
        });
    }

        async Task<bool> FmVoiceDownload(string words, string clip)
    {
        if (!FmVoiceKeyOk(clip) || words.Length is 0 or > 200)
        {
            return false;
        }
        using var answer = await FmHttp.GetAsync(feed.Api + "fm/voice/clip/" + clip + ".wav");
        if (!answer.IsSuccessStatusCode)
        {
            return false;
        }
        var bytes = await answer.Content.ReadAsByteArrayAsync();
        if (bytes.Length < 100 || bytes.Length > 2 * 1024 * 1024 || System.Text.Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" || System.Text.Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
        {
            return false;
        }
        lock (fmVoiceFiles)
        {
            Directory.CreateDirectory(ClipFolder);
            var name = "s" + clip + ".wav";
            File.WriteAllBytes(Path.Combine(ClipFolder, name), bytes);
            var file = Path.Combine(ClipFolder, "index.json");
            var index = File.Exists(file) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? [] : [];
            index[words] = name;
            var temp = file + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(index));
            File.Move(temp, file, true);
        }
        return true;
    }

        void FmVoiceSync()
    {
        if (fmVoiceSynced || !File.Exists(Path.Combine(ClipFolder, "index.json")))
        {
            return;
        }
        fmVoiceSynced = true;
        _ = Task.Run(async () =>
        {
            try
            {
                var text = await FmHttp.GetStringAsync(feed.Api + "fm/voice/index");
                using var doc = JsonDocument.Parse(text);
                if (!doc.RootElement.TryGetProperty("clips", out var clips) || clips.ValueKind != JsonValueKind.Object || clips.EnumerateObject().Count() > 20000)
                {
                    return;
                }
                var have = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(ClipFolder, "index.json"))) ?? [];
                var got = 0;
                foreach (var c in clips.EnumerateObject())
                {
                    if (!have.ContainsKey(c.Name) && c.Value.ValueKind == JsonValueKind.String && c.Value.GetString() is { } clip && FmVoiceKeyOk(clip) && await FmVoiceDownload(c.Name, clip))
                    {
                        got++;
                    }
                }
                log.Write($"Voice: shared clips checked, {got} new of {clips.EnumerateObject().Count()}");
            }
            catch (Exception e) when (e is JsonException or HttpRequestException or TaskCanceledException or IOException or InvalidOperationException)
            {
                log.Write("Voice: shared clips not checked: " + e.Message);
            }
        });
    }
}

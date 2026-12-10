// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    string voiceHome = Feed.Home;
    bool voiceFetching;
    string voicePackNote = "";
#if FIRSTMATE_BETA
    DateTime fmVoiceTried = DateTime.MinValue;
#endif

    string VoicePackFolder => Path.Combine(root, "voice-pack");

        string? FindPiper()
    {
        var places = new List<string> { Path.Combine(VoicePackFolder, "piper"), Path.Combine(AppContext.BaseDirectory, "voice", "piper") };
        string? dev = null;
        if (!string.IsNullOrEmpty(dev))
        {
            places.Add(dev);
        }
        return places.FirstOrDefault(p => File.Exists(Path.Combine(p, "piper.exe")));
    }

    void StartVoicePack(string home)
    {
        voiceHome = home.EndsWith('/') ? home : home + "/";
        PiperFolder = FindPiper() ?? Path.Combine(VoicePackFolder, "piper");
    }

    bool VoiceThere => File.Exists(Path.Combine(PiperFolder, "piper.exe"));

        void VoiceWanted()
    {

        if (!settings.Voice || (VoiceThere && File.Exists(Path.Combine(PiperFolder, "clips", "index.json"))) || voiceFetching)
        {
            return;
        }
        voiceFetching = true;
        _ = FetchVoice();
    }

    string voicePackKey = "";
    (string Name, object? Value)[] voicePackVars = [];

        string VoiceNotePage => voicePackKey.Length == 0 ? "" : I18n.T(voicePackKey, voicePackVars);

    void VoiceNote(string key, params (string Name, object? Value)[] vars)
    {
        voicePackKey = key;
        voicePackVars = vars;
        voicePackNote = I18n.En(key, vars);
        Post(new { type = "voicepack", text = VoiceNotePage, ready = VoiceThere });
    }

        const string VoiceSha = "9f085e9d0be5f914d80d1e42d037242d02b0b060670e3e004ea0506e41558491";

    async Task FetchVoice()
    {
        var part = Path.Combine(root, "voice-pack.part");
        var fresh = Path.Combine(root, "voice-pack.new");
        try
        {
            using var http = FastConnect.Client(TimeSpan.FromMinutes(30));
            using var list = JsonDocument.Parse(await http.GetStringAsync(new Uri(voiceHome + "voice/index-3.json")));
            var file = list.RootElement.GetProperty("file").GetString() ?? "";
            var sha = list.RootElement.GetProperty("sha256").GetString() ?? "";
            var size = list.RootElement.GetProperty("size").GetInt64();
            var name = list.RootElement.TryGetProperty("name", out var n) ? n.GetString() : null;
            if (file.Length == 0 || file.Contains('/') || file.Contains('\\') || file.Contains(".."))
            {
                throw new InvalidDataException("the site's voice list names no file");
            }
            var mb = Math.Max(1, (int)Math.Round(size / 1e6));
            log.Write($"Voice: downloading the natural voice ({mb} MB)");
#if FIRSTMATE_BETA
            VoiceNote("app.voice.fmdownloading", ("mb", mb));
#else
            VoiceNote("app.voice.downloading", ("mb", mb));
#endif
            using (var response = await http.GetAsync(new Uri(voiceHome + "voice/" + file), HttpCompletionOption.ResponseHeadersRead))
            {
                _ = response.EnsureSuccessStatusCode();
                await using var from = await response.Content.ReadAsStreamAsync();
                await using var to = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None);
                var buffer = new byte[1 << 16];
                long done = 0;
                var said = DateTime.UtcNow;
                int got;
                while ((got = await from.ReadAsync(buffer)) > 0)
                {
                    await to.WriteAsync(buffer.AsMemory(0, got));
                    done += got;
                    if ((DateTime.UtcNow - said).TotalSeconds >= 1)
                    {
                        said = DateTime.UtcNow;
                        VoiceNote("app.voice.progress", ("pct", Math.Min(99, done * 100 / Math.Max(1, size))), ("mb", mb));
                    }
                }
            }
            string hash;
            await using (var check = File.OpenRead(part))
            {
                hash = Convert.ToHexString(await SHA256.HashDataAsync(check));
            }

            if (new FileInfo(part).Length != size || !hash.Equals(sha, StringComparison.OrdinalIgnoreCase) || !hash.Equals(VoiceSha, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("the downloaded file does not match the site's list");
            }
            VoiceNote("app.voice.unpacking");
            if (Directory.Exists(fresh))
            {
                Directory.Delete(fresh, true);
            }
            await Task.Run(() => ZipFile.ExtractToDirectory(part, fresh));
            if (!File.Exists(Path.Combine(fresh, "piper", "piper.exe")))
            {
                throw new InvalidDataException("the voice file does not hold the voice program");
            }
            lock (piperLock)
            {
                try { if (piper is { HasExited: false }) { piper.Kill(); _ = piper.WaitForExit(3000); } } catch (InvalidOperationException) { }
                piper = null;
            }
            speaking?.Stop();

            var old = VoicePackFolder + ".old";
            try { if (Directory.Exists(old)) { Directory.Delete(old, true); } } catch (IOException) { } catch (UnauthorizedAccessException) { }
            if (Directory.Exists(VoicePackFolder))
            {
                Directory.Move(VoicePackFolder, Directory.Exists(old) ? old + DateTime.UtcNow.Ticks : old);
            }
            Directory.Move(fresh, VoicePackFolder);
            File.Delete(part);
            PiperFolder = Path.Combine(VoicePackFolder, "piper");
            piperBroken = false;
            LoadVoice();
            if (name is { Length: > 0 } && !VoiceNames().Contains(voiceName))
            {
                voiceName = name;
                SaveVoice();
            }
            log.Write("Voice: the natural voice is ready");
            VoiceNote("app.voice.ready");
            Post(new { type = "voices", list = VoiceNames(), pick = voiceName, volume = voiceVolume });
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException or JsonException or InvalidDataException or KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
        {
            log.Write("Voice: the natural voice could not be fetched: " + e.Message);
#if FIRSTMATE_BETA
            VoiceNote("app.voice.fmfailed");
#else
            VoiceNote("app.voice.failed");
#endif
            try { File.Delete(part); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { }
        }
        finally
        {
            voiceFetching = false;
        }
    }
}

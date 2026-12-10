// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    static extern int mciSendString(string command, StringBuilder? answer, int length, IntPtr callback);

        const string WhisperSha = "fe9582f4e2cda8f9600fd84343d8e10cce8803c61995268eb58835ebd2fe50e0";
    const string WhisperModel = "ggml-base.en-q5_1.bin";
    const string VadModel = "ggml-silero-v5.1.2.bin";

    bool micOn, micBusy, micStarting, whisperFetching;
    System.Windows.Forms.Timer? micLimit, micQuiet;

    MicRecorder? recorder;
    DateTime micStarted;
    bool micSilent;
    string MicFile => Path.Combine(root, "mic.wav");
    string WhisperPackFolder => Path.Combine(root, "whisper-pack");

    string? WhisperFolder()
    {
        string? dev = null;
        foreach (var place in new[] { dev, WhisperPackFolder })
        {
            if (!string.IsNullOrEmpty(place) && File.Exists(Path.Combine(place, "whisper-cli.exe")) && File.Exists(Path.Combine(place, WhisperModel)))
            {
                return place;
            }
        }
        return null;
    }

        void Listen(bool on)
    {
        if (micBusy)
        {
            return;
        }
        if (micStarting)
        {
            micStopPending = !on;
            return;
        }
        if (on && !micOn)
        {
            _ = StartMic();
            return;
        }
        if (!on && micOn)
        {
            StopMic("button");
        }
    }

    bool micStopPending;

    async Task StartMic()
    {
        if (WhisperFolder() is null)
        {
            Post(new { type = "helpmic", on = false, error = I18n.T("app.mic.preparing") });
            _ = FetchWhisper();
            return;
        }

        if (!File.Exists(Path.Combine(WhisperFolder()!, VadModel)) && WhisperFolder() == WhisperPackFolder)
        {
            _ = FetchWhisper();
        }
        micStarting = true;
        micStopPending = false;
        var ok = false;
        try
        {
            try
            {
                File.Delete(MicFile);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
            recorder = new MicRecorder();
            ok = await recorder.Start();
            if (!ok)
            {
                log.Write("Help chat: the microphone could not start (" + recorder.Error + ")");
            }
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            log.Write("Help chat: the microphone could not start (" + e.Message + ")");
            ok = false;
        }
        finally
        {
            micStarting = false;
        }
        if (!ok)
        {
            recorder?.Dispose();
            recorder = null;
            Post(new { type = "helpmic", on = false, error = I18n.T("app.mic.none") });
            return;
        }
        micOn = true;
        micSilent = false;
        micStarted = DateTime.UtcNow;
        log.Write("Help chat: microphone on (Windows' audio engine)");
        if (micQuiet is null)
        {
            micQuiet = new System.Windows.Forms.Timer { Interval = 100 };
            micQuiet.Tick += (_, _) => MicQuietTick();
        }
        micQuiet.Start();
        Post(new { type = "helpmic", on = true });
        if (micLimit is null)
        {
            micLimit = new System.Windows.Forms.Timer { Interval = 30000 };
            micLimit.Tick += (_, _) => { micLimit.Stop(); StopMic("30 seconds"); };
        }
        micLimit.Start();
        if (micStopPending)
        {
            micStopPending = false;
            StopMic("button");
        }
    }

    void StopMic(string why)
    {
        if (!micOn || recorder is null)
        {
            return;
        }
        micLimit?.Stop();
        micQuiet?.Stop();
        micOn = false;
        var r = recorder;
        recorder = null;
        var ms = (DateTime.UtcNow - micStarted).TotalMilliseconds;
        log.Write($"Help chat: microphone stopped after {ms / 1000:0.0} s ({why}; quiet {r.Floor:0.0000}, loudest {r.Loudest:0.0000}, voice {r.VoiceMs} ms)");
        micSilent = r.VoiceMs < 200;
        var saved = r.StopAndSave(MicFile);
        micSilent |= !saved;
        micBusy = true;
        Post(new { type = "helpmic", on = false, busy = true });
        _ = WriteDown();
    }

        void MicQuietTick()
    {
        if (!micOn || recorder is null)
        {
            micQuiet?.Stop();
            return;
        }
        var now = DateTime.UtcNow;
        recorder.Update(now, 0);

        var cur = recorder.Current;
        var shown = cur <= 0.0003 ? 0 : Math.Clamp(Math.Log10(cur / 0.0003) / Math.Log10(0.15 / 0.0003), 0, 1);
        Post(new { type = "helpmic", on = true, level = Math.Round(shown, 2) });
        var ms = (now - micStarted).TotalMilliseconds;
        if (ms >= 2000 && recorder.VoiceMs >= 500 && (now - recorder.LastVoice).TotalMilliseconds > 2000)
        {
            StopMic("you stopped talking");
        }
        else if (recorder.VoiceMs < 200 && ms > 12000)
        {
            StopMic("no voice heard");
        }
    }

        async Task WriteDown()
    {
        var words = "";
        try
        {
            var folder = WhisperFolder();
            if (micSilent)
            {
                Post(new { type = "helpmic", on = false, busy = false, error = I18n.T("app.mic.silent") });
                micBusy = false;
                try { File.Delete(MicFile); } catch (IOException) { }
                return;
            }
            if (folder is not null && File.Exists(MicFile))
            {
                var info = new ProcessStartInfo(Path.Combine(folder, "whisper-cli.exe"))
                {
                    UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
                    WorkingDirectory = folder, StandardOutputEncoding = Encoding.UTF8,
                };
                foreach (var a in new[] { "-m", WhisperModel, "-f", MicFile, "-l", "en", "-nt", "-np", "-t", Math.Clamp(Environment.ProcessorCount / 2, 2, 8).ToString(System.Globalization.CultureInfo.InvariantCulture),
                    "--prompt", "Path of Exile, Lab Mate, Fate Cards, Izaro, dark shrine, Argus, Divine Orb, chaos, overlay, Ctrl." })
                {
                    info.ArgumentList.Add(a);
                }

                if (File.Exists(Path.Combine(folder, VadModel)))
                {
                    foreach (var a in new[] { "--vad", "-vm", VadModel })
                    {
                        info.ArgumentList.Add(a);
                    }
                }
                using var p = Process.Start(info);
                if (p is not null)
                {
                    try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch (InvalidOperationException) { }
                    var read = p.StandardOutput.ReadToEndAsync();
                    _ = p.StandardError.ReadToEndAsync();
                    var done = await Task.WhenAny(read, Task.Delay(30000));
                    if (done == read)
                    {
                        words = string.Join(" ", (await read).Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith('[') && !l.StartsWith('(')));
                    }
                    else
                    {
                        try { p.Kill(); } catch (InvalidOperationException) { }
                    }
                }
            }
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or IOException or InvalidOperationException)
        {
            log.Write("Help chat: speech-to-text failed: " + e.Message);
        }
        finally
        {
            micBusy = false;
            try { File.Delete(MicFile); } catch (IOException) { }
        }
        Post(new { type = "helpmic", on = false, busy = false, error = words.Length == 0 ? I18n.T("app.mic.missed") : null });
        if (words.Length > 0)
        {
            Post(new { type = "helpheard", text = words, final = true });
        }
    }

        async Task FetchWhisper()
    {
        if (whisperFetching || WhisperSha.Length == 0)
        {
            return;
        }
        whisperFetching = true;
        var part = Path.Combine(root, "whisper-pack.part");
        try
        {
            using var http = FastConnect.Client(TimeSpan.FromMinutes(20));
            using var list = JsonDocument.Parse(await http.GetStringAsync(new Uri(voiceHome + "voice/whisper-index-2.json")));
            var file = list.RootElement.GetProperty("file").GetString() ?? "";
            if (file.Length == 0 || file.Contains('/') || file.Contains('\\') || file.Contains(".."))
            {
                throw new InvalidDataException("the site's list names no file");
            }
            log.Write("Help chat: downloading speech-to-text");
            await using (var from = await http.GetStreamAsync(new Uri(voiceHome + "voice/" + file)))
            await using (var to = File.Create(part))
            {
                await from.CopyToAsync(to);
            }
            string hash;
            await using (var check = File.OpenRead(part))
            {
                hash = Convert.ToHexString(await SHA256.HashDataAsync(check));
            }
            if (!hash.Equals(WhisperSha, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("the downloaded file does not match");
            }

            var fresh = WhisperPackFolder + ".tmp";
            if (Directory.Exists(fresh))
            {
                Directory.Delete(fresh, true);
            }
            await Task.Run(() => ZipFile.ExtractToDirectory(part, fresh));

            while (micOn || micBusy || micStarting)
            {
                await Task.Delay(1000);
            }
            var old = WhisperPackFolder + ".old";
            try { if (Directory.Exists(old)) Directory.Delete(old, true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            if (Directory.Exists(WhisperPackFolder))
            {
                Directory.Move(WhisperPackFolder, old);
            }
            Directory.Move(fresh, WhisperPackFolder);
            try { Directory.Delete(old, true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            log.Write("Help chat: speech-to-text is ready");
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException or InvalidDataException or JsonException or KeyNotFoundException or UnauthorizedAccessException)
        {
            log.Write("Help chat: speech-to-text could not be fetched: " + e.Message);
        }
        finally
        {
            whisperFetching = false;
            try { File.Delete(part); } catch (IOException) { }
        }
    }
}

using System.Diagnostics;
using System.Media;
using System.Text;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    string PiperFolder = "";
    const string WindowsVoice = "Windows voice";
    Process? piper;
    string? piperOut, piperRunning;
    bool piperBroken, voiceLoaded;
    string voiceName = "First Mate voice";
    int voiceVolume = 35;
    readonly object piperLock = new();
    readonly SemaphoreSlim piperTurn = new(1, 1);
    SoundPlayer? speaking;

    string VoiceFile => Path.Combine(root, "voice.json");

    void LoadVoice()
    {
        if (voiceLoaded)
        {
            return;
        }
        voiceLoaded = true;
        try
        {
            if (File.Exists(VoiceFile))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(VoiceFile));
                voiceName = doc.RootElement.TryGetProperty("voice", out var v) ? v.GetString() ?? voiceName : voiceName;

                voiceName = "First Mate voice";
                voiceVolume = doc.RootElement.TryGetProperty("volume", out var n) ? Math.Clamp(n.GetInt32(), 0, 100) : voiceVolume;
            }
        }
        catch (Exception e) when (e is IOException or JsonException or InvalidOperationException)
        {
        }
    }

    void SaveVoice()
    {
        try
        {
            File.WriteAllText(VoiceFile, JsonSerializer.Serialize(new { voice = voiceName, volume = voiceVolume }));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    string[] VoiceNames()
    {
        try
        {
            if (!Directory.Exists(PiperFolder))
            {
                return [WindowsVoice];
            }
            var picked = PickedVoices();

            return picked.Count > 0 ? [.. picked.Keys] : ["First Mate voice"];
        }
        catch (IOException)
        {
            return [WindowsVoice];
        }
    }

        Dictionary<string, (string Model, int Speaker, double Length)> PickedVoices()
    {
        var found = new Dictionary<string, (string, int, double)>();
        try
        {
            var file = Path.Combine(PiperFolder, "extra-voices.json");
            if (File.Exists(file))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                foreach (var v in doc.RootElement.EnumerateArray())
                {
                    found[v.GetProperty("name").GetString() ?? ""] = (v.GetProperty("model").GetString() ?? "", v.GetProperty("speaker").GetInt32(),
                        v.TryGetProperty("length", out var l) ? l.GetDouble() : 1.0);
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
        }
        return found;
    }

        bool VoiceMessage(string type, JsonElement msg)
    {
        switch (type)
        {
            case "ready":
            case "voiceask":
                LoadVoice();
                if (type == "ready")
                {
                    VoiceWanted();
                }
                Post(new { type = "voices", list = VoiceNames(), pick = voiceName, volume = voiceVolume });
                return false;
            case "voicepick":
                LoadVoice();
                var picked = msg.TryGetProperty("name", out var name) ? name.GetString() : null;

                if (!string.IsNullOrWhiteSpace(picked) && picked.IndexOfAny(['/', '\\', ':']) < 0 && !picked.Contains("..", StringComparison.Ordinal))
                {
                    voiceName = picked;
                }
                piperBroken = false;
                SaveVoice();
                return true;
            case "voicevol":
                LoadVoice();
                voiceVolume = msg.TryGetProperty("v", out var v) && v.ValueKind == JsonValueKind.Number ? Math.Clamp(v.GetInt32(), 0, 100) : voiceVolume;
                SaveVoice();
                return true;
            case "voicetest":
                LoadVoice();
                if (!NaturalSay("North-east door, then dark shrine east", true))
                {
                    WindowsSay("North-east door, then dark shrine east");
                }
                return true;
            default:
                return false;
        }
    }

        void WindowsSay(string text)
    {
        try
        {
            if (Type.GetTypeFromProgID("SAPI.SpVoice") is { } kind && Activator.CreateInstance(kind) is { } made)
            {
                dynamic speaker = made;
                speaker.Volume = voiceVolume;
                speaker.Speak(text, 3);
            }
        }
        catch (Exception e) when (e is System.Runtime.InteropServices.COMException or InvalidOperationException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            log.Write("Voice failed: " + e.Message);
        }
    }

        bool NaturalSay(string? text, bool sample = false)
    {
        LoadVoice();
        if (string.IsNullOrWhiteSpace(text) || (!settings.Voice && !sample))
        {
            return false;
        }
#if FIRSTMATE_BETA
        FmVoiceSync();
#endif
        if (ClipSay(text))
        {
#if FIRSTMATE_BETA
            log.Write("Voice: \"" + text + "\" said in the First Mate voice (clips)");
#endif
            return true;
        }
#if FIRSTMATE_BETA

        if (voiceName != WindowsVoice)
        {
            log.Write("Voice: \"" + text + "\" has no clip yet: asking labmate.gg to make it in the First Mate voice");
            FmVoiceFetch(text);
            return true;
        }
#endif
#if FIRSTMATE_BETA

        if (voiceName != WindowsVoice && !File.Exists(Path.Combine(PiperFolder, "piper.exe")))
        {
            if (!voiceFetching && (DateTime.UtcNow - fmVoiceTried).TotalMinutes >= 5)
            {
                fmVoiceTried = DateTime.UtcNow;
                VoiceWanted();
            }
            return true;
        }
#endif
        if (voiceName == WindowsVoice || piperBroken)
        {
            WindowsSay(text);
            return true;
        }
        try
        {
            lock (piperLock)
            {
                if (piper is null || piper.HasExited || piperRunning != voiceName)
                {
                    try { if (piper is { HasExited: false }) { piper.Kill(); } } catch (InvalidOperationException) { }
                    var exe = Path.Combine(PiperFolder, "piper.exe");
                    var pick = PickedVoices().TryGetValue(voiceName, out var chosen) ? chosen : (Model: voiceName, Speaker: -1, Length: 1.0);
                    if (!File.Exists(exe) || !File.Exists(Path.Combine(PiperFolder, pick.Model + ".onnx")))
                    {
                        piperBroken = true;
                        log.Write("Natural voice: Piper or the voice \"" + voiceName + "\" is not in its folder; the Windows voice is used");
                        WindowsSay(text);
                        return true;
                    }
                    piperOut = Path.Combine(root, "voice");
                    Directory.CreateDirectory(piperOut);
                    foreach (var old in Directory.GetFiles(piperOut, "*.wav"))
                    {
                        try { File.Delete(old); } catch (IOException) { }
                    }
                    var info = new ProcessStartInfo(exe)
                    {
                        UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true,
                        WorkingDirectory = PiperFolder, StandardInputEncoding = new UTF8Encoding(false),
                    };
                    info.ArgumentList.Add("-m");
                    info.ArgumentList.Add(pick.Model + ".onnx");
                    if (pick.Speaker >= 0)
                    {
                        info.ArgumentList.Add("--speaker");
                        info.ArgumentList.Add(pick.Speaker.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    }
                    if (Math.Abs(pick.Length - 1.0) > 0.001)
                    {
                        info.ArgumentList.Add("--length_scale");
                        info.ArgumentList.Add(pick.Length.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                    }
                    info.ArgumentList.Add("-d");
                    info.ArgumentList.Add(piperOut);
                    info.ArgumentList.Add("-q");
                    piper = Process.Start(info);
                    if (piper is null)
                    {
                        piperBroken = true;
                        WindowsSay(text);
                        return true;
                    }
                    piperRunning = voiceName;
                    try { piper.PriorityClass = ProcessPriorityClass.BelowNormal; } catch (InvalidOperationException) { }
                    var started = piper;
                    FormClosed += (_, _) =>
                    {
                        try { if (!started.HasExited) { started.Kill(); } } catch (InvalidOperationException) { }
                    };
                    log.Write("Natural voice: Piper started with " + voiceName);
                }

                var line = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
                var speaker = piper;
                var loud = voiceVolume;
                _ = Task.Run(async () =>
                {

                    await piperTurn.WaitAsync();
                    string? file = null;
                    try
                    {
                        if (!ReferenceEquals(speaker, piper) || speaker.HasExited)
                        {
                            return;
                        }
                        speaker.StandardInput.WriteLine(line);
                        speaker.StandardInput.Flush();
                        var answer = speaker.StandardOutput.ReadLineAsync();
                        if (await Task.WhenAny(answer, Task.Delay(8000)) != answer || answer.Result is not { Length: > 0 } made || !File.Exists(made))
                        {
                            if (ReferenceEquals(speaker, piper) && !speaker.HasExited)
                            {
                                log.Write("Natural voice: no sound came back for \"" + line + "\"");
                            }
                            return;
                        }
                        file = made;

                        byte[]? sound = null;
                        for (var tries = 0; tries < 20 && sound is null; tries++)
                        {
                            try
                            {
                                sound = File.ReadAllBytes(file);
                            }
                            catch (IOException) when (tries < 19)
                            {
                                await Task.Delay(50);
                            }
                        }
                        var wave = Quieter(sound!, loud);

                        speaking?.Stop();
                        speaking?.Dispose();
                        speaking = new SoundPlayer(new MemoryStream(wave));
                        speaking.Play();
                    }
                    catch (Exception e) when (e is InvalidOperationException or IOException or TimeoutException or ObjectDisposedException)
                    {
                        log.Write("Natural voice: could not play (" + e.Message + ")");
                    }
                    finally
                    {
                        piperTurn.Release();
                        if (file is not null)
                        {
                            try { File.Delete(file); } catch (IOException) { }
                        }
                    }
                });
            }
            return true;
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or IOException or InvalidOperationException)
        {
            piperBroken = true;
            log.Write("Natural voice failed, the Windows voice is used: " + e.Message);
            WindowsSay(text);
            return true;
        }
    }

        static byte[] Quieter(byte[] wave, int percent)
    {
        var gain = Math.Pow(Math.Clamp(percent, 0, 100) / 100.0, 2);

        var at = 12;
        while (at + 8 <= wave.Length && !(wave[at] == 'd' && wave[at + 1] == 'a' && wave[at + 2] == 't' && wave[at + 3] == 'a'))
        {
            at += 8 + BitConverter.ToInt32(wave, at + 4);
        }
        for (var i = at + 8; i + 1 < wave.Length; i += 2)
        {
            var sample = (short)(BitConverter.ToInt16(wave, i) * gain);
            wave[i] = (byte)sample;
            wave[i + 1] = (byte)(sample >> 8);
        }
        return wave;
    }
}

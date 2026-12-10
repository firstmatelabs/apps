using System.Drawing.Imaging;
using System.Globalization;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    readonly Dictionary<string, DateTime> problemSent = [];

        public static MainForm? Current { get; private set; }
    JsonDocument? flags;
    DateTime flagsAt;

    string InstallId()
    {
        if (string.IsNullOrEmpty(settings.InstallId))
        {
            settings.InstallId = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(8));
            settings.Save(settingsFile);
        }
        return settings.InstallId;
    }

    static string ScreenText()
    {
        var s = Screen.PrimaryScreen;
        if (s is null)
        {
            return "";
        }
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        return string.Create(CultureInfo.InvariantCulture, $"{s.Bounds.Width}x{s.Bounds.Height}@{Math.Round(g.DpiX / 96.0 * 100)}%");
    }

        public void ReportProblem(string code, string message, object? details = null, Bitmap? cutout = null, string? sameAs = null)
    {

        message = PathScrub.Clean(message);
        var detailsJson = PathScrub.Clean(JsonSerializer.Serialize(details ?? new { }, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        if (System.Text.Encoding.UTF8.GetByteCount(detailsJson) > 3500)
        {
            detailsJson = JsonSerializer.Serialize(new { cut = detailsJson[..Math.Min(detailsJson.Length, 3000)] });
        }

        var key = code + "|" + (sameAs ?? message);
        lock (problemSent)
        {
            if (problemSent.TryGetValue(key, out var last) && (DateTime.UtcNow - last).TotalMinutes < 30)
            {
                return;
            }
            var hour = DateTime.UtcNow.AddHours(-1);
            if (problemSent.Values.Count(t => t > hour) >= 10)
            {
                return;
            }
            problemSent[key] = DateTime.UtcNow;
        }
        string? shot = null;
        if (cutout is not null)
        {
            try
            {
                var k = Math.Min(1.0, 480.0 / Math.Max(1, cutout.Width));
                using var small = new Bitmap(cutout, new Size(Math.Max(1, (int)(cutout.Width * k)), Math.Max(1, (int)(cutout.Height * k))));
                using var png = new MemoryStream();
                small.Save(png, ImageFormat.Png);
                if (png.Length < 200 * 1024)
                {
                    shot = Convert.ToBase64String(png.ToArray());
                }
            }
            catch (Exception e) when (e is ArgumentException or ExternalException or InvalidOperationException)
            {
            }
        }
        var body = new
        {
            install = InstallId(),
            version = SentVersion,
            code,
            message = message.Length > 300 ? message[..300] : message,
            details = JsonDocument.Parse(detailsJson).RootElement.Clone(),
            screen = ScreenText(),
            shot,
        };
        log.Write($"Problem report: {code}: {body.message}");
        _ = feed.PostJson("problem", body);
    }

        public static void SaveCrash(string root, Exception x)
    {
        try
        {
            var stack = PathScrub.Clean(x.StackTrace ?? "");
            File.WriteAllText(Path.Combine(root, "crash-pending.json"), JsonSerializer.Serialize(new
            {
                message = x.GetType().Name + ": " + PathScrub.Clean(x.Message),
                stack = stack.Length > 2800 ? stack[..2800] : stack,
                top = CrashKey(x),
            }));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
        {
        }
    }

        public static string CrashKey(Exception x) =>
        x.GetType().Name + "|" + string.Join("|", (x.StackTrace ?? "").Split('\n').Take(3).Select(l => l.Trim()));

    void SendSavedCrash()
    {
        var file = Path.Combine(root, "crash-pending.json");
        if (!File.Exists(file))
        {
            return;
        }
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            var r = doc.RootElement;
            File.Delete(file);
            ReportProblem("crash", r.GetProperty("message").GetString() ?? "crash", new { where = "background", stack = r.GetProperty("stack").GetString() }, null, r.GetProperty("top").GetString());
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {
        }
    }

        async Task GetFlags()
    {
        if ((DateTime.UtcNow - flagsAt).TotalSeconds < 60)
        {
            return;
        }
        flagsAt = DateTime.UtcNow;
        if (await feed.GetText("flags") is not { Length: > 1 } text)
        {
            return;
        }
        try
        {
            var made = JsonDocument.Parse(text);
            flags?.Dispose();
            flags = made;
            Post(new { type = "flags", json = text });
            FlagsArrived();
        }
        catch (JsonException)
        {
        }
    }

        partial void FlagsArrived();

        public bool? MapBetaOpen() => flags is null ? null : MapBetaInvite() is not null;

        public string? MapBetaInvite()
    {
        if (flags?.RootElement is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("mapBetaInvite", out var v) && v.ValueKind == JsonValueKind.String
            && v.GetString() is { } s && (s.StartsWith("https://discord.gg/", StringComparison.Ordinal) || s.StartsWith("https://discord.com/invite/", StringComparison.Ordinal)))
        {
            return s;
        }
        return null;
    }

        public object? FirstMateCard()
    {
#if !FIRSTMATE_BETA
        if (!settings.SeenFirstMateCard && flags?.RootElement is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("firstMate", out var v) && v.ValueKind == JsonValueKind.Object)
        {
            string S(string n) => v.TryGetProperty(n, out var x) && x.ValueKind == JsonValueKind.String ? x.GetString() ?? "" : "";
            if (S("title").Length > 0 && S("text").Length > 0 && S("button").Length > 0 && FirstMateLink() is not null)
            {
                return new { title = S("title"), text = S("text"), button = S("button") };
            }
        }
#endif
        return null;
    }

        public bool FirstMateBanner()
    {
#if FIRSTMATE_BETA
        return false;
#else
        return !settings.FirstMateBannerClosed && flags?.RootElement is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("firstMateBanner", out var v) && v.ValueKind == JsonValueKind.True;
#endif
    }

    string? FirstMateLink() => flags?.RootElement is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("firstMate", out var v) && v.ValueKind == JsonValueKind.Object
        && v.TryGetProperty("url", out var u) && u.ValueKind == JsonValueKind.String && Uri.TryCreate(u.GetString(), UriKind.Absolute, out var at) && at.Scheme == "https" && at.Host is "firstmate.gg" or "labmate.gg" ? at!.AbsoluteUri : null;

        public bool FeaturePaused(string feature, out string note)
    {
        note = "";
        if (flags?.RootElement is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("paused", out var p) && p.ValueKind == JsonValueKind.Object
            && p.TryGetProperty(feature, out var n) && n.ValueKind == JsonValueKind.String)
        {
            note = n.GetString() ?? "";
            return true;
        }
        return false;
    }

        public string? ProblemNote(string code)
    {
        if (flags?.RootElement is not { ValueKind: JsonValueKind.Object } r)
        {
            return null;
        }
        foreach (var part in new[] { "fixed", "known" })
        {
            if (r.TryGetProperty(part, out var list) && list.ValueKind == JsonValueKind.Object && list.TryGetProperty(code, out var n) && n.ValueKind == JsonValueKind.String)
            {
                return n.GetString();
            }
        }
        return null;
    }

        public string? FateValueOverrides() =>
        flags?.RootElement is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("fateValues", out var v) && v.ValueKind == JsonValueKind.Object ? v.GetRawText() : null;
}

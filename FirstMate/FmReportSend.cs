// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace LabMate;

static class ReportSender
{
    static readonly HttpClient Http = FastConnect.Client(TimeSpan.FromMinutes(3));
    static readonly SemaphoreSlim One = new(1);

        public static List<string> Waiting(string reports) => !Directory.Exists(reports) ? [] :
        [.. Directory.GetDirectories(reports).Where(d => File.Exists(Path.Combine(d, "to-send.txt")) && File.Exists(Path.Combine(d, "listed.txt")) && !File.Exists(Path.Combine(d, "sent.txt"))).Order(StringComparer.Ordinal)];

    public static async Task<bool> Send(string folder, string api, string? token, string install, string version, Action<string> log)
    {
        if (!Program.Official)
        {
            return false;
        }
        await One.WaitAsync();
        try
        {
            var id = Path.GetFileName(folder);
            if (File.Exists(Path.Combine(folder, "sent.txt")))
            {
                return true;
            }
            var without = new HashSet<string>();
            for (var go = 0; go < 5; go++)
            {
                var body = await Task.Run(() => Body(folder, install, version, without));
                using var request = new HttpRequestMessage(HttpMethod.Post, api + "fm/report") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
                if (token is not null)
                {
                    request.Headers.Add("x-fm-token", token);
                }
                request.Headers.UserAgent.ParseAdd("LabMate/" + version);
                using var answer = await Http.SendAsync(request);
                var text = await answer.Content.ReadAsStringAsync();
                if (answer.IsSuccessStatusCode && JsonNode.Parse(text) is JsonObject a && a["ok"]?.GetValue<bool>() == true && a["case"] is { } n)
                {
                    File.WriteAllText(Path.Combine(folder, "sent.txt"), n.ToString());
                    log("Report a Problem: " + id + " sent, our server has it (" + n + ")" + (without.Count > 0 ? ", without " + string.Join(" and ", without) : ""));
                    return true;
                }
                log("Report a Problem: " + id + " not sent yet, " + (int)answer.StatusCode + " " + text[..Math.Min(120, text.Length)]);
                var part = (int)answer.StatusCode == 413 ? (without.Contains("picture") ? "log" : "picture") : (int)answer.StatusCode == 400 ? new[] { "picture", "voice", "facts", "log" }.FirstOrDefault(p => text.Contains("\"" + p + " is")) : null;
                if (part is null || !without.Add(part))
                {
                    return false;
                }
            }
            return false;
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {
            log("Report a Problem: " + Path.GetFileName(folder) + " not sent yet, " + e.Message);
            return false;
        }
        finally
        {
            One.Release();
        }
    }

    static string Body(string folder, string install, string version, HashSet<string> without)
    {
        string P(string n) => Path.Combine(folder, n);
        var f = JsonNode.Parse(File.ReadAllText(P("report.json"))) as JsonObject ?? [];
        static string S(JsonNode? n) => n?.ToString() ?? "";
        var guide = f["guide"] as JsonObject;
        var facts = new JsonObject { ["at"] = S(f["at"]), ["game"] = S(f["game"]), ["screen"] = S(f["screen"]), ["windows"] = S(f["windows"]), ["made"] = S(f["version"]), ["from"] = S(f["from"]), ["noPicture"] = S(f["noPicture"]) };
        foreach (var k in new[] { "card", "mode", "here", "place", "last" })
        {
            facts[k] = guide?[k]?.DeepClone();
        }
        foreach (var k in new[] { "presses", "arrow" })
        {
            if (f[k] is { } v) { facts[k] = v.DeepClone(); }
        }
        string? File64(string name, string part, long max) => without.Contains(part) || !File.Exists(P(name)) || new FileInfo(P(name)).Length > max ? null : Convert.ToBase64String(File.ReadAllBytes(P(name)));
        var log = without.Contains("log") || !File.Exists(P("log.txt")) ? "" : File.ReadAllText(P("log.txt"));
        return new JsonObject
        {
            ["install"] = install, ["version"] = version, ["id"] = Path.GetFileName(folder), ["choice"] = S(f["choice"]), ["step"] = S(guide?["step"]),
            ["stepText"] = guide?["card"] is JsonArray { Count: > 0 } card ? S(card[0]) : "", ["zone"] = S(f["zone"]), ["text"] = S(f["text"]),
            ["facts"] = without.Contains("facts") ? null : facts, ["log"] = log.Length > 400_000 ? log[^400_000..] : log,
            ["picture"] = File64("send.jpg", "picture", 1024 * 1024), ["voice"] = File64("voice.wav", "voice", 3 * 1024 * 1024),
        }.ToJsonString();
    }

        public static void Picture(Bitmap game, IEnumerable<(Bitmap Pic, Rectangle At)> ours, string file)
    {
        double k = Math.Min(1, 720.0 / game.Height);
        int w = (int)(game.Width * k), h = (int)(game.Height * k);
        using var b = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(b))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(game, 0, 0, w, h);
            g.FillRectangle(Brushes.Black, 0, 0, (int)(0.67 * h), h);
            g.FillRectangle(Brushes.Black, w - (int)(0.67 * h), (int)(0.48 * h), (int)(0.67 * h), h);
            foreach (var (pic, at) in ours)
            {
                g.DrawImage(pic, new Rectangle((int)(at.X * k), (int)(at.Y * k), (int)(at.Width * k), (int)(at.Height * k)));
            }
        }
        var jpg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        foreach (var q in new[] { 82L, 65L, 45L })
        {
            using var p = new EncoderParameters(1) { Param = [new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, q)] };
            b.Save(file, jpg, p);
            if (new FileInfo(file).Length < 900_000) { return; }
        }
    }
}

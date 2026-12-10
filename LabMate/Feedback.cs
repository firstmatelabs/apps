// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
        const string DiscordInvite = "https://discord.gg/ATAS4eV3mj";
    static string ReportAddress => new Uri(Program.HomeAddress).GetLeftPart(UriPartial.Authority) + "/api/report";

    bool FeedbackMessage(string type, JsonElement msg)
    {
        switch (type)
        {
            case "discord":
            case "mapbeta":
                try
                {

                    var url = type == "mapbeta" && MapBetaInvite() is { } beta ? beta : DiscordInvite;
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
                {
                    log.Write("Could not open the Discord invite: " + e.Message);
                }
                return true;
            case "fbsend":
                _ = SendFeedback(msg.GetProperty("report"));
                return true;
        }
        return false;
    }

        static int Req(JsonElement r) => r.TryGetProperty("req", out var q) && q.TryGetInt32(out var n) ? n : 0;

    async Task SendFeedback(JsonElement r)
    {

        var req = Req(r);
        if (!Program.Official)
        {

            Post(new { type = "fbsent", req, ok = false, error = I18n.T("app.feedback.unofficial") });
            return;
        }
        try
        {
            var kind = r.GetProperty("kind").GetString() == "idea" ? "idea" : "bug";

            var areaNames = new Dictionary<string, string> { ["lab"] = "Today's lab and map", ["voice"] = "Door calls and voice", ["overlay"] = "The overlay",
                ["fates"] = "Fate cards", ["install"] = "Install and updates", ["other"] = "Something else", ["feedback"] = "Feedback (rating)" };
            var area = areaNames.GetValueOrDefault(r.GetProperty("area").GetString() ?? "", "Something else");
            var how = r.GetProperty("how").GetString() ?? "";
            var name = (r.GetProperty("name").GetString() ?? "").Trim();
            var head = "Area: " + area + (how.Length > 0 ? " · How often: " + how : "") + (name.Length > 0 ? " · Discord: " + name : "");
            var body = new Dictionary<string, object?>
            {
                ["kind"] = kind,
                ["text"] = head + "\n\n" + (r.GetProperty("text").GetString() ?? ""),
                ["version"] = SentVersion,
                ["install"] = InstallId(),
            };
            if ((labDate ?? dayDate) is { } day)
            {
                body["labDay"] = day;
            }
            if (r.GetProperty("setup").GetBoolean())
            {
                var setup = string.Join("; ", Checks().Select(c => $"{c.Name}: {c.State}"));
                body["setup"] = setup.Length > 1000 ? setup[..1000] : setup;
            }
            if (r.GetProperty("log").GetBoolean() && File.Exists(log.File))
            {
                body["log"] = string.Join("\n", File.ReadLines(log.File).TakeLast(400).Select(l => PathScrub.Clean(l)));
            }

            var boundary = "labmate" + Guid.NewGuid().ToString("N");
            using var form = new MultipartFormDataContent(boundary);
            var reportPart = new StringContent(JsonSerializer.Serialize(body));
            reportPart.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data") { Name = "\"report\"" };
            form.Add(reportPart);
            form.Headers.Remove("Content-Type");
            form.Headers.TryAddWithoutValidation("Content-Type", "multipart/form-data; boundary=" + boundary);
            using var http = FastConnect.Client(TimeSpan.FromSeconds(60));
            http.DefaultRequestHeaders.UserAgent.ParseAdd("LabMate/" + Version);
            using var answer = await http.PostAsync(new Uri(ReportAddress), form);
            if (!answer.IsSuccessStatusCode)
            {
                var why = await answer.Content.ReadAsStringAsync();
                log.Write($"Feedback not sent: the site answered {(int)answer.StatusCode} {(why.Length > 200 ? why[..200] : why)}");
                Post(new { type = "fbsent", req, ok = false, error = (int)answer.StatusCode is 404 or 503
                    ? I18n.T("app.feedback.notopen")
                    : I18n.T("app.feedback.tryagain") });
                return;
            }
            using var reply = JsonDocument.Parse(await answer.Content.ReadAsStringAsync());
            var id = reply.RootElement.TryGetProperty("id", out var i) ? i.ToString() : "";
            log.Write($"Feedback sent ({kind}, #{id})");
            Post(new { type = "fbsent", req, ok = true, id });
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException or KeyNotFoundException)
        {
            log.Write("Feedback not sent: " + e.Message);
            Post(new { type = "fbsent", req, ok = false, error = I18n.T("app.feedback.offline") });
        }
    }
}

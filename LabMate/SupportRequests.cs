// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    System.Windows.Forms.Timer? requestsTimer;
    bool requestsChecked;

    void StartRequests()
    {
        requestsTimer = new System.Windows.Forms.Timer { Interval = 2 * 60 * 60 * 1000 };
        requestsTimer.Tick += (_, _) => _ = CheckRequests(false);
        requestsTimer.Start();
    }

        async Task CheckRequests(bool forPage)
    {

        var json = await feed.GetText("requests?install=" + Uri.EscapeDataString(InstallId()), SignIn());
        try
        {

            using var doc = json is null ? null : JsonDocument.Parse(json);
            if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Object)
            {
                if (forPage)
                {
                    Post(new { type = "requests", ok = false });
                }
                return;
            }
            PostRaw("requests", json!);
            if (!doc.RootElement.TryGetProperty("requests", out var list) || list.ValueKind != JsonValueKind.Array)
            {
                return;
            }
            var changed = false;
            foreach (var r in list.EnumerateArray())
            {
                var id = r.GetProperty("id").GetInt32().ToString(CultureInfo.InvariantCulture);
                var status = r.GetProperty("status").GetString() ?? "";
                var fixedIn = r.TryGetProperty("fixedIn", out var f) ? f.GetString() ?? "" : "";
                var kind = r.TryGetProperty("kind", out var kd) ? kd.GetString() ?? "problem" : "problem";
                if (kind == "feedback")
                {
                    continue;
                }

                if (status == "fixed" && pageReady && VersionAtLeast(Version, fixedIn) && settings.RequestsTold.Add(id + "@" + fixedIn))
                {
                    changed = true;
                    Post(new { type = "requestfixed", id = int.Parse(id, CultureInfo.InvariantCulture), title = r.GetProperty("title").GetString(), fixedIn, kind });
                }
            }
            if (changed)
            {
                settings.Save(settingsFile);
            }
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            log.Write("Support requests: " + e.Message);
            if (forPage && e is JsonException)
            {
                Post(new { type = "requests", ok = false });
            }
        }
    }

    async Task AnswerRequest(int id, bool solved)
    {
        await feed.PostJson("requests/answer", new { install = InstallId(), id, solved, version = SentVersion }, SignIn());
        await CheckRequests(true);
    }

    async Task SendCaseMessage(int id, string text)
    {
        var sent = await feed.PostJson("requests/message", new { install = InstallId(), id, text = text.Length > 1500 ? text[..1500] : text }, SignIn());
        if (!sent)
        {
            Post(new { type = "casemessagefailed" });
            return;
        }
        await CheckRequests(true);
    }

    static bool VersionAtLeast(string have, string need)
    {
        if (string.IsNullOrEmpty(need))
        {
            return true;
        }
        static int[] Parts(string v) => [.. v.Split('.').Select(p => int.TryParse(new string([.. p.TakeWhile(char.IsDigit)]), out var n) ? n : 0)];
        var a = Parts(have);
        var b = Parts(need);
        for (var i = 0; i < Math.Max(a.Length, b.Length); i++)
        {
            var x = i < a.Length ? a[i] : 0;
            var y = i < b.Length ? b[i] : 0;
            if (x != y)
            {
                return x > y;
            }
        }
        return true;
    }
}

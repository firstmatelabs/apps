// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
        partial void SignInPass(ref string? pass);

    string? SignIn()
    {
        string? pass = null;
        SignInPass(ref pass);
        return pass;
    }

    bool HelpMessage(string type, JsonElement msg)
    {
        switch (type)
        {
            case "helpstatus":
                _ = HelpStatus();
                return true;
            case "helpask":
                _ = HelpAsk(msg.TryGetProperty("messages", out var m) ? m.GetRawText() : "[]");
                return true;
            case "helpmic":
                Listen(msg.TryGetProperty("on", out var on) && on.ValueKind == JsonValueKind.True);
                return true;
            case "requests":
                _ = CheckRequests(true);
                return true;
            case "casemessage":

                if (msg.TryGetProperty("id", out var cid) && cid.TryGetInt32(out var caseId) && msg.TryGetProperty("text", out var ct) && ct.GetString() is { } caseText)
                {
                    _ = SendCaseMessage(caseId, caseText);
                }
                return true;
            case "requestanswer":
                if (msg.TryGetProperty("id", out var rid) && rid.TryGetInt32(out var reqId))
                {
                    _ = AnswerRequest(reqId, msg.TryGetProperty("solved", out var sv) && sv.ValueKind == JsonValueKind.True);
                }
                return true;
        }
        return false;
    }

    async Task HelpStatus()
    {
        var ready = false;
        if (await feed.GetText("help/status?install=" + Uri.EscapeDataString(InstallId()), SignIn()) is { } text)
        {
            try
            {
                using var doc = JsonDocument.Parse(text);
                ready = doc.RootElement.TryGetProperty("ready", out var r) && r.ValueKind == JsonValueKind.True;
            }
            catch (JsonException)
            {
            }
        }
        Post(new { type = "helpstatus", ready });

    }

        object HelpContext()
    {
        var setupText = new StringBuilder();
        foreach (var c in Checks())
        {
            setupText.AppendLine(CultureInfo.InvariantCulture, $"[{c.State}] {c.Name}: {c.Text}");
        }

        var tail = LastBytes(PathScrub.Clean(string.Join("\n", log.Tail(200))), 18000);

        var looks = LastBytes(PathScrub.Clean(string.Join("\n", log.Tail(400).Where(l => l.Contains("Fate", StringComparison.Ordinal)).TakeLast(10))), 3000);
        return new
        {
            setup = LastBytes(PathScrub.Clean(setupText.ToString()), 3500),
            logTail = tail,
            settings = $"fates {settings.Fates}, fate key {settings.FateKey}, trade {settings.FateTrade}, overlay {settings.Overlay}, voice {settings.Voice}, dark shrines {settings.ShrineRoute}, start with Windows {settings.StartWithWindows}",
            screen = ScreenText(),
            labStatus = LastBytes(idle, 1500),
            lastFateLooks = looks,
        };
    }

        static string LastBytes(string text, int bytes)
    {
        if (System.Text.Encoding.UTF8.GetByteCount(text) <= bytes)
        {
            return text;
        }
        var cut = text.Length;
        while (cut > 0 && System.Text.Encoding.UTF8.GetByteCount(text.AsSpan(text.Length - cut)) > bytes)
        {
            cut = cut * 9 / 10;
        }
        return text[^cut..];
    }

    async Task HelpAsk(string messagesJson)
    {
        string? text = null;
        var reported = "";
        var reportId = 0;
        try
        {
            using var messages = JsonDocument.Parse(messagesJson);
            var body = new { install = InstallId(), version = SentVersion, messages = messages.RootElement.Clone(), context = HelpContext() };
            var answer = await feed.PostText("help", body, SignIn());
            if (answer is not null)
            {
                using var doc = JsonDocument.Parse(answer);
                var r = doc.RootElement;
                foreach (var name in new[] { "text", "reply", "answer" })
                {
                    if (r.TryGetProperty(name, out var t) && t.ValueKind == JsonValueKind.String)
                    {
                        text = t.GetString();
                        break;
                    }
                }
                if (r.TryGetProperty("reports", out var reps) && reps.ValueKind == JsonValueKind.Array && reps.GetArrayLength() > 0)
                {
                    reported = reps[0].TryGetProperty("title", out var title) ? title.GetString() ?? "yes" : "yes";
                    reportId = reps[0].TryGetProperty("id", out var rid) && rid.TryGetInt32(out var n) ? n : 0;
                }

                if (text is null && r.TryGetProperty("error", out var err) && err.ValueKind == JsonValueKind.String)
                {
                    Post(new { type = "helpanswer", ok = false, text = err.GetString(), reported = "" });
                    return;
                }
            }
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            log.Write("Help chat: " + e.Message);
        }
        Post(new { type = "helpanswer", ok = text is not null, text = text ?? I18n.T("app.help.noanswer"), reported, reportId });
    }
}

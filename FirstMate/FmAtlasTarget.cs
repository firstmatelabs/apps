// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace LabMate;

sealed partial class MainForm
{
    string FmAtlasTargetsFile => Path.Combine(root, "atlas-targets.json");
    static readonly string[] FmAtlasOpenHosts = ["maxroll.gg", "poeplanner.com", "pathofexile.com", "mobalytics.gg", "poe.ninja"];

    bool FmAtlasTargetMessage(string type, JsonElement message)
    {
        switch (type)
        {
            case "fmatlasstate":
                FmAtlasStateSend();
                return true;
            case "fmatlasstore":
                if (message.TryGetProperty("state", out var state) && state.ValueKind == JsonValueKind.Object)
                {
                    try
                    {
                        var text = state.GetRawText();
                        if (text.Length <= 3_000_000)
                        {
                            File.WriteAllText(FmAtlasTargetsFile, text, new UTF8Encoding(false));
                        }
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                    {

                    }
                }
                return true;
            case "fmraise":

                if (WindowState == FormWindowState.Minimized)
                {
                    WindowState = FormWindowState.Normal;
                }
                Show();
                Activate();
                return true;
            case "fmatlasopen":
                FmAtlasOpenGuide(message.TryGetProperty("url", out var u) && u.ValueKind == JsonValueKind.String ? u.GetString() ?? "" : "");
                return true;
            default:
                return false;
        }
    }

    void FmAtlasStateSend()
    {
        try
        {
            if (File.Exists(FmAtlasTargetsFile))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(FmAtlasTargetsFile));
                Post(new { type = "fmatlasstate", state = doc.RootElement.Clone() });
                return;
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }
        Post(new { type = "fmatlasstate", state = (object?)null });
    }

        void FmAtlasOpenGuide(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || u.Scheme != Uri.UriSchemeHttps
            || !FmAtlasOpenHosts.Any(x => u.Host == x || u.Host.EndsWith("." + x, StringComparison.Ordinal)))
        {
            return;
        }
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(u.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
        }
    }

}

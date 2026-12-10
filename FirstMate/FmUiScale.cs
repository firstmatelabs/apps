// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    double uiTipScale = 0.8;
    double uiPadScale = 1;
    bool uiPad;
    DateTime uiScaleFileAt = DateTime.MinValue;
    DateTime uiScaleCheckedAt = DateTime.MinValue;
    string uiScaleSaid = "";

        double UiTipFactor
    {
        get
        {
            UiScaleCheck();
            return uiTipScale / 0.8;
        }
    }

        static readonly HashSet<string> UiSettingsKept = new(StringComparer.Ordinal)
    {
        "popup_size_scale", "resolution_width", "resolution_height", "fullscreen", "borderless_windowed_fullscreen", "maximize_window",
        "gamepad_hud_scale", "gamepad_hud_mode", "user_input_mode", "last_selected_KBM_input_mode", "auto_input_method_switching",
        "ground_item_popup_size_scale", "descriptive_text_scale", "output_all_dialogue_to_chat",
    };

    string uiSettingsSaid = "";

    void UiSettingsTrace(SortedDictionary<string, string> keep)
    {
        var set = System.Text.Json.JsonSerializer.Serialize(keep);
        if (set == uiSettingsSaid)
        {
            return;
        }
        var changed = uiSettingsSaid.Length > 0;
        uiSettingsSaid = set;
        try
        {
            var dir = Path.Combine(root, "guide2-trace");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + ".jsonl");
            var ts = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", System.Globalization.CultureInfo.InvariantCulture);
            File.AppendAllText(file, "{\"app\":\"" + Version + "\",\"ts\":\"" + ts + "\",\"ev\":\"game_settings\",\"changed\":" + (changed ? "true" : "false") + ",\"settings\":" + set + "}" + Environment.NewLine);
            log.Write("Game settings: " + (changed ? "changed, " : "") + "recorded in the guide record (" + keep.Count + " values, tooltips " + (keep.TryGetValue("popup_size_scale", out var t) ? t : "not set") + ")");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

        const double UiTipLowest = 0.8;
    bool uiTipTold;

        void UiTipTell()
    {
        if (IsHandleCreated)
        {
            BeginInvoke(() => Post(new { type = "g3uitip", scale = uiTipScale, lowest = UiTipLowest }));
        }
    }

    void UiScaleCheck()
    {
        if ((DateTime.UtcNow - uiScaleCheckedAt).TotalSeconds < 5)
        {
            return;
        }
        uiScaleCheckedAt = DateTime.UtcNow;
        string say;
        try
        {
            var f = AsideConfigFile;
            if (!File.Exists(f))
            {
                say = "UI scale: the game's settings file isn't there: tooltips taken at 0.8 (as measured)";
            }
            else
            {
                var at = File.GetLastWriteTimeUtc(f);
                if (at == uiScaleFileAt)
                {
                    return;
                }
                uiScaleFileAt = at;
                double? tip = null, pad = null;
                var mode = "";
                var keep = new SortedDictionary<string, string>(StringComparer.Ordinal);
                foreach (var l in File.ReadLines(f))
                {
                    var i = l.IndexOf('=');
                    if (i <= 0)
                    {
                        continue;
                    }
                    var k = l[..i].Trim();
                    var v = l[(i + 1)..].Trim();
                    if (UiSettingsKept.Contains(k))
                    {
                        keep[k] = v;
                    }
                    if (k == "popup_size_scale" && double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var t))
                    {
                        tip = t;
                    }
                    else if (k == "gamepad_hud_scale" && double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var p))
                    {
                        pad = p;
                    }
                    else if (k == "user_input_mode")
                    {
                        mode = v;
                    }
                }
                UiSettingsTrace(keep);
                uiTipScale = tip is > 0.2 and < 3 ? tip.Value : 0.8;
                uiPadScale = pad ?? 1;
                uiPad = mode.Contains("pad", StringComparison.OrdinalIgnoreCase) || mode.Contains("controller", StringComparison.OrdinalIgnoreCase);
                say = $"UI scale: tooltips {uiTipScale:0.##}" + (tip is null ? " (not in the settings: 0.8 as measured)" : "")
                    + $", the game's windows by the screen's height (no other UI scale on keyboard and mouse); controller HUD {uiPadScale:0.##}"
                    + (uiPad ? ", playing on a controller: the screen reads were measured on keyboard and mouse" : "");
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            say = "UI scale: the game's settings file can't be read now: tooltips taken at 0.8 (as measured)";
        }
        if (say != uiScaleSaid)
        {
            uiScaleSaid = say;
            log.Write(say);
            UiTipTell();
        }
    }
}

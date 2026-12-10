// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Runtime.InteropServices;

namespace LabMate;

sealed partial class MainForm
{
    double hdrGain = 1, hdrMeasured;
    DateTime hdrAt;
    string? hdrSaid;

    string HdrGainFile => Path.Combine(Path.GetDirectoryName(settingsFile) ?? ".", "hdr-gain.txt");

    bool hdrGameOn;

    double HdrGain()
    {
        if ((DateTime.UtcNow - hdrAt).TotalSeconds < 20)
        {
            return hdrGain;
        }
        hdrAt = DateTime.UtcNow;
        var why = "HDR is off";
        hdrGameOn = false;
        var now = 1.0;
        try
        {
            var screen = ScreenGame(out var g) ? Screen.FromRectangle(g).DeviceName : null;
            var mine = FmHdr.Read().Where(x => screen is null || x.Screen == screen).ToList();
            if (mine.Any(x => x.On))
            {
                var game = File.Exists(AsideConfigFile) && File.ReadLines(AsideConfigFile).Any(l => l.Trim().Equals("hdr=true", StringComparison.OrdinalIgnoreCase));
                if (hdrMeasured == 0 && File.Exists(HdrGainFile) && double.TryParse(File.ReadAllText(HdrGainFile), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var kept) && kept is >= 1 and <= 8)
                {
                    hdrMeasured = kept;
                }
                hdrGameOn = game;
                now = !game ? 1 : hdrMeasured > 0 ? hdrMeasured : 2.9;
                why = !game ? "Windows HDR is on, the game's is off" : $"Windows and the game both in HDR, {mine.First(x => x.On).Nits} nits; " + (hdrMeasured > 0 ? "measured on the Skills window" : "the usual number");
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ExternalException or ArgumentException)
        {
            why = "not known: " + e.GetType().Name;
        }
        hdrGain = now;
        var say = FormattableString.Invariant($"HDR: pictures of the game read as {now:0.00} times too bright ({why})");
        if (say != hdrSaid)
        {
            hdrSaid = say;
            log.Write(say);
        }
        return now;
    }

    void HdrSeen(double gain)
    {
        if (gain < 1 || hdrGain == 1 || Math.Abs(gain - hdrMeasured) < 0.1 * gain)
        {
            return;
        }
        hdrMeasured = gain;
        hdrAt = default;
        try
        {
            File.WriteAllText(HdrGainFile, gain.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {

        }
    }
}

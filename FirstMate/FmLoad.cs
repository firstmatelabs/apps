// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Win32;

namespace LabMate;

sealed partial class MainForm
{

    readonly string loadKey = DateTime.UtcNow.ToString("yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
    readonly List<double> loadGrab = [], loadRead = [], loadGrabMid = [], loadReadMid = [], loadCpu = [];
    double loadGrabMost, loadReadMost, loadCost;
    int loadLooks, loadLooksAll, loadMostLooks, loadBack, loadMinutes, loadMem;
    Dictionary<int, double> loadCpuWas = [];
    DateTime loadAt;
    bool loadBusy;
    string loadScreen = "";
    bool loadHdr;

    string LoadDir => Path.Combine(root, "load-send");

        void LoadLook(double ms)
    {
        loadLooks++;
        loadGrab.Add(ms);
    }

    static double LoadMid(List<double> v) => v.Count == 0 ? 0 : v.Order().ElementAt(v.Count / 2);

    void LoadStart()
    {

        try
        {
            if (Directory.Exists(LoadDir))
            {
                Directory.Delete(LoadDir, true);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    void LoadTick()
    {
        if (loadBusy || !AsideGameFront() || !AsideGameRect(out var g))
        {
            (loadCpuWas, loadLooks) = ([], 0);
            loadGrab.Clear();
            loadRead.Clear();
            return;
        }
        loadBusy = true;
        loadScreen = g.Width + "x" + g.Height;
        var on = Screen.FromRectangle(g).DeviceName;
        var ids = new List<int> { Environment.ProcessId };
        try
        {
            ids.AddRange(web.CoreWebView2?.Environment.GetProcessInfos().Select(p => p.ProcessId) ?? []);
        }
        catch (Exception e) when (e is InvalidOperationException or COMException or NotImplementedException)
        {
        }
        var (looks, grabMid, grabMost, readMid, readMost) = (loadLooks, LoadMid(loadGrab), loadGrab.Count > 0 ? loadGrab.Max() : 0, LoadMid(loadRead), loadRead.Count > 0 ? loadRead.Max() : 0);
        if (loadGrab.Count > 0)
        {
            loadGrabMid.Add(grabMid);
        }
        if (loadRead.Count > 0)
        {
            loadReadMid.Add(readMid);
        }
        loadGrab.Clear();
        loadRead.Clear();
        loadLooks = 0;
        var was = loadCpuWas;
        var since = (DateTime.UtcNow - loadAt).TotalSeconds;
        loadAt = DateTime.UtcNow;
        _ = Task.Run(() =>
        {
            var t0 = Environment.CpuUsage.TotalTime;
            var (now, mem, cpu) = (new Dictionary<int, double>(), 0L, -1.0);
            foreach (var id in ids)
            {
                try
                {
                    using var p = Process.GetProcessById(id);
                    now[id] = p.TotalProcessorTime.TotalSeconds;
                    mem += p.PrivateMemorySize64;
                }
                catch (Exception e) when (e is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
                {
                }
            }
            if (was.Count > 0 && since is > 30 and < 120)
            {
                cpu = 100 * now.Sum(x => Math.Max(0, x.Value - was.GetValueOrDefault(x.Key, x.Value))) / since / Environment.ProcessorCount;
            }
            var hdr = false;
            try
            {
                hdr = FmHdr.Read().Any(x => x.Screen == on && x.On);
            }
            catch (Exception)
            {
            }
            var cost = (Environment.CpuUsage.TotalTime - t0).TotalMilliseconds;
            try
            {
                BeginInvoke(() =>
                {
                    (loadBusy, loadCpuWas, loadHdr) = (false, now, hdr);
                    loadMinutes++;
                    loadLooksAll += looks;
                    loadMostLooks = Math.Max(loadMostLooks, looks);
                    loadGrabMost = Math.Max(loadGrabMost, grabMost);
                    loadReadMost = Math.Max(loadReadMost, readMost);
                    loadMem = Math.Max(loadMem, (int)(mem / 1048576));
                    loadCost += cost;
                    if (cpu >= 0)
                    {
                        loadCpu.Add(cpu);
                    }
                    log.Write(FormattableString.Invariant($"Load: {looks} looks, picture {grabMid:0} ms (worst {grabMost:0}), read {readMid:0} ms (worst {readMost:0}), processor {(cpu < 0 ? "not known yet" : cpu.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "%")}, memory {mem / 1048576} MB, {loadBack} back-offs; counting this took {cost:0} ms or less"));
                    LoadKeep("");
                });
            }
            catch (InvalidOperationException)
            {
            }
        });
    }

        void LoadKeep(string end)
    {
        _ = (end, loadMinutes, loadLooksAll, loadMostLooks, loadGrabMost, loadReadMost, loadMem, loadCost, loadScreen, loadHdr, loadGrabMid.Count, loadReadMid.Count, loadCpu.Count);
    }

}

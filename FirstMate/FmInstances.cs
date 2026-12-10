using System.Globalization;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"\[DEBUG Client \d+\] Client-Safe Instance ID = (\d+)$")]
    private static partial Regex FmInstanceLine();

    ulong fmInstanceNext, fmInstanceHere;
    readonly Dictionary<(ulong Instance, uint Seed), string> fmPlans = [];
    readonly Queue<(ulong, uint)> fmPlanOrder = new();
    readonly HashSet<ulong> fmMapsToday = [];
    string fmMapsDay = "";

        void FmInstanceLog(string line)
    {
        if (FmInstanceLine().Match(line) is { Success: true } m && ulong.TryParse(m.Groups[1].Value, CultureInfo.InvariantCulture, out var id))
        {
            fmInstanceNext = id;
        }
    }

        void FmInstanceZone(string area)
    {
        fmInstanceHere = fmInstanceNext;
        fmInstanceNext = 0;
        var today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (today != fmMapsDay)
        {
            fmMapsDay = today;
            fmMapsToday.Clear();
        }
        if (area.StartsWith("MapWorlds", StringComparison.Ordinal) && fmInstanceHere != 0 && !catchingUp)
        {
            fmMapsToday.Add(fmInstanceHere);
            Post(new { type = "fmmaps", today = fmMapsToday.Count });
        }
    }

        string? FmPlanFor(uint seed) => fmInstanceHere != 0 && fmPlans.TryGetValue((fmInstanceHere, seed), out var plan) ? plan : null;

    void FmKeepPlan(uint seed, string plan)
    {
        if (fmInstanceHere == 0)
        {
            return;
        }
        var key = (fmInstanceHere, seed);
        if (!fmPlans.ContainsKey(key))
        {
            fmPlanOrder.Enqueue(key);
        }
        fmPlans[key] = plan;
        while (fmPlanOrder.Count > 30)
        {
            fmPlans.Remove(fmPlanOrder.Dequeue());
        }
    }
}

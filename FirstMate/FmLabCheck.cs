namespace LabMate;

sealed partial class MainForm
{
    partial void LabChecked(int tier, bool fits)
    {
        log.Write(fits ? $"Lab check: tier {tier} fits the day's file" : $"Lab check: tier {tier} does NOT fit the day's file");
        Post(new { type = "labchecked", tier, fits });
    }
}

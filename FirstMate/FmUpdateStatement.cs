namespace LabMate;

public static class FmUpdateStatement
{
    public static string Text(string id, string channel, string version, bool delta, string file, long size, string sha256) =>
        string.Join("\n", "First Mate update 1", id, channel, version, delta ? "delta" : "full", file, size.ToString(System.Globalization.CultureInfo.InvariantCulture), sha256.ToUpperInvariant());
}

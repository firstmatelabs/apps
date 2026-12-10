// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LabMate;

sealed partial class MainForm
{
    [GeneratedRegex(@"^(\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}) .*\[INFO Client \d+\] : Card drawn from the deck: <divination>\{([^}]{1,60})\}$")]
    private static partial Regex FmDeckLine();

    readonly List<(string Time, string Card)> fmDecks = [];
    readonly List<(string Time, string Card)> fmDecksWaiting = [];
    bool fmDecksReady;
    string fmDecksTo = "";
    long fmDecksOffset;

    string FmDecksFile => Path.Combine(root, "stacked-decks.json");

    void StartDecks()
    {
        try
        {

            if (File.Exists(FmDecksFile) && JsonSerializer.Deserialize<DeckFile>(File.ReadAllText(FmDecksFile)) is { Offset: > 0 } f)
            {
                fmDecks.AddRange(f.Draws.Select(d => (d[0], d[1])));
                fmDecksTo = f.ScannedTo;
                fmDecksOffset = f.Offset;
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException or IndexOutOfRangeException)
        {
            fmDecks.Clear();
            fmDecksTo = "";
        }
        var path = LogPath;
        var from = fmDecksOffset;
        FmLoadThen(() =>
        {

            var found = new List<(string, string)>();
            long end = from;
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                end = stream.Length;
                if (from > end)
                {
                    from = 0;
                }
                stream.Seek(from, SeekOrigin.Begin);
                using var reader = new StreamReader(new BoundedStream(stream, end - from));
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    if (line.Contains("Card drawn from the deck", StringComparison.Ordinal) && FmDeckLine().Match(line) is { Success: true } m)
                    {
                        found.Add((m.Groups[1].Value, m.Groups[2].Value));
                    }
                }
            }
            catch (Exception e)
            {
                log.Write("Stacked Decks: the log could not be read (" + e.Message + ")");
            }
            void Done()
            {
                fmDecksOffset = end;
                fmDecks.AddRange(found);
                fmDecks.AddRange(fmDecksWaiting);
                fmDecksWaiting.Clear();
                if (fmDecks.Count > 0)
                {
                    fmDecksTo = fmDecks[^1].Time;
                }
                fmDecksReady = true;
                FmSaveDecks();
                FmTellDecks();
            }
            return Done;
        });
    }

        void FmDeckLog(string line)
    {
        if (catchingUp || !line.Contains("Card drawn from the deck", StringComparison.Ordinal) || FmDeckLine().Match(line) is not { Success: true } m)
        {
            return;
        }
        if (!fmDecksReady)
        {
            fmDecksWaiting.Add((m.Groups[1].Value, m.Groups[2].Value));
            return;
        }
        fmDecks.Add((m.Groups[1].Value, m.Groups[2].Value));
        fmDecksTo = m.Groups[1].Value;
        FmSaveDecks();
        FmTellDecks();
    }

    void FmSaveDecks()
    {
        try
        {
            File.WriteAllText(FmDecksFile, JsonSerializer.Serialize(new DeckFile { ScannedTo = fmDecksTo, Offset = fmDecksOffset, Draws = fmDecks.Select(d => new[] { d.Time, d.Card }).ToList() }));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

        void FmTellDecks()
    {
        var today = DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        double Value(string card) => itemPrices?.CurrencyPrice(card) ?? 0;
        var cards = fmDecks.GroupBy(d => d.Card)
            .Select(g => new { card = g.Key, all = g.Count(), today = g.Count(d => d.Time.StartsWith(today, StringComparison.Ordinal)), chaos = Math.Round(Value(g.Key), 1) })
            .OrderByDescending(c => c.today).ThenByDescending(c => c.all * Math.Max(c.chaos, 0.1)).ToArray();
        Post(new
        {
            type = "fmdecks",
            ready = fmDecksReady,
            all = fmDecks.Count,
            today = fmDecks.Count(d => d.Time.StartsWith(today, StringComparison.Ordinal)),
            deck = Math.Round(Value("Stacked Deck"), 1),
            divine = Math.Round(itemPrices?.Divine ?? 0, 1),
            cards,
        });
    }

    sealed class DeckFile
    {
        public string ScannedTo { get; set; } = "";
        public long Offset { get; set; }
        public List<string[]> Draws { get; set; } = [];
    }

        sealed class BoundedStream(Stream inner, long size) : Stream
    {
        readonly long length = size;
        long left = size;
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => length;
        public override long Position { get => length - left; set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count)
        {
            if (left <= 0)
            {
                return 0;
            }
            var n = inner.Read(buffer, offset, (int)Math.Min(count, left));
            left -= n;
            return n;
        }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}

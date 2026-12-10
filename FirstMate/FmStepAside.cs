// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
using System.Threading;
using System.Runtime.InteropServices;

namespace LabMate;

sealed partial class MainForm
{

    static readonly Dictionary<string, string> AsideSide = new()
    {
        ["open_inventory_panel"] = "right",
        ["open_character_panel"] = "left",
        ["open_skill_panel"] = "left",
        ["open_passive_skills_panel"] = "full",
        ["open_world_panel"] = "full",
        ["open_atlas_passives_screen"] = "full",
        ["open_microtransaction_panel"] = "full",
        ["open_options"] = "left",
        ["open_social_panel"] = "left",

        ["open_challenges_panel"] = "left",
        ["open_ladder_panel"] = "full",
        ["open_market_panel"] = "full",
        ["open_cosmetics_inventory"] = "full",
        ["open_mtx_stash"] = "left",
        ["open_poe2_events_panel"] = "full",
        ["open_expedition_panel"] = "full",

        ["screen_left_panel"] = "left",
        ["screen_shop"] = "full",

        ["screen_gemcutting"] = "gems",

        ["screen_chat"] = "chat",

        ["screen_map"] = "map",
    };

    readonly Dictionary<string, (int Vk, int Mods)> asideKeys = new()
    {
        ["open_inventory_panel"] = (73, 0),
        ["open_character_panel"] = (67, 0),
        ["open_skill_panel"] = (71, 0),
        ["open_passive_skills_panel"] = (80, 0),
        ["open_world_panel"] = (85, 0),
        ["open_atlas_passives_screen"] = (85, 2),
        ["open_microtransaction_panel"] = (77, 0),
        ["open_options"] = (79, 0),
        ["open_social_panel"] = (74, 0),
        ["open_challenges_panel"] = (72, 0),
        ["open_ladder_panel"] = (76, 0),
        ["open_market_panel"] = (191, 0),
        ["open_cosmetics_inventory"] = (75, 0),
        ["open_mtx_stash"] = (78, 0),
        ["open_poe2_events_panel"] = (0, 0),
        ["open_expedition_panel"] = (66, 0),
        ["close_panels"] = (32, 0),
        ["chat"] = (13, 0),
    };

    readonly HashSet<string> asideOpen = [];

    readonly HashSet<string> asideByKey = [];

    Rectangle asideCardAt;
    readonly HashSet<string> asideSizesLogged = [];

    readonly Dictionary<string, DateTime> asideKeyAt = [];
    RawKeys? asideRaw;
    bool asideOn = true, asideChat, asideHideCard, asideHidePlan;
    string asideChatKey = "a click";
    DateTime asideFileAt, asideFileChecked;

    string AsideConfigFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games", "Path of Exile 2", "poe2_production_Config.ini");

    void StepAsideStart()
    {
        RawKeys.Pressed += DoorKey;
        RawKeys.Pressed += CharKey;
        RawKeys.Pressed += StepAsideKey;
        try
        {
            asideRaw ??= new RawKeys();
        }
        catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            log.Write("Step aside: keys not available (" + e.Message + ")");
        }

        LookStart();
        LoadStart();
        FormClosed += (_, _) => { RawKeys.Pressed -= DoorKey; RawKeys.Pressed -= CharKey; RawKeys.Pressed -= StepAsideKey; asideRaw?.Dispose(); };
    }

        bool StepAsideHides(OverlayForm form) => asideOn && asideHidden.Contains(form);

    readonly HashSet<OverlayForm> asideHidden = [];
    readonly Dictionary<OverlayForm, Rectangle> asideAt = [];
    IEnumerable<(string Name, OverlayForm Form)> AsideOverlays() => new (string, OverlayForm?)[]
    {
        ("card", cardOverlay), ("plan", sideOverlay), ("warning bar", warnOverlay), ("race bar", raceOverlay), ("run clock", clockOverlay), ("badge", badgeOverlay),
    }.Where(x => x.Item2 is { IsDisposed: false }).Select(x => (x.Item1, x.Item2!));

        void StepAsideKeysRead()
    {
        if (DateTime.UtcNow - asideFileChecked < TimeSpan.FromSeconds(5))
        {
            return;
        }
        asideFileChecked = DateTime.UtcNow;
        try
        {
            var file = AsideConfigFile;
            if (!File.Exists(file) || File.GetLastWriteTimeUtc(file) == asideFileAt)
            {
                return;
            }
            asideFileAt = File.GetLastWriteTimeUtc(file);
            var inKeys = false;
            var lines = FmReadShared(file);
            var section = FmKeySection(lines);
            foreach (var raw in lines)
            {
                var line = raw.Trim();
                if (line.StartsWith('['))
                {
                    inKeys = line.Equals(section, StringComparison.OrdinalIgnoreCase);
                    continue;
                }
                var eq = line.IndexOf('=');
                if (!inKeys || eq <= 0)
                {
                    continue;
                }
                var name = line[..eq];
                if (!asideKeys.ContainsKey(name))
                {
                    continue;
                }

                var parts = line[(eq + 1)..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0 && int.TryParse(parts[0], out var vk))
                {
                    asideKeys[name] = (vk, parts.Length > 1 && int.TryParse(parts[1], out var m) ? m & 7 : 0);
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            log.Write("Step aside: the game's keys could not be read (" + e.Message + ")");
        }
    }

    bool AsideGameFront() => FmUp && FmWindowGame(AsideForeground()) == "poe2";

    static readonly string[] AsideBagTabs = ["FiAnKCkqLTI2ODg3NjY1NDMxMC4vMDExMTAwMDExMTIzMzQ2Nzg5OTk5Ojg3NjY2NzY1NDQ0NTY3ODg4ODg4ODg5OTo6ODc0MCYkKjM8QkJCQ0NBQD49PDo4O0BBPDgxKz1BQUBDSE9WWFdWVVNSUU9MSEVERkZFRUVGRkZHSElKS0tMTU9QUlNTU1FQT09QUE5NTU1OT1FSU1RVVlZXV1dYWVpbXFtbWFFTW2Npa2ppaGdjYF1aWVdWWVxeYmlkMD89PD1AREdJSUhIR0hHR0dHRkNDRURDQ0NDQ0NERUdISUpJSUpMT1FRUVBQUE9PT01NTU1OT1FTVVZWVVZWVlZWVlVVVVZWVlVaX2BcWFZVVFRVVVZXWFhYWVpbYGdoKzk5Oz5AQD48PD0+P0BBQUJEREJCQ0JCQkJBQUFCREZHR0dHR0hKS01OTk5PT05NTU1NTE1OUFJTVVVVVlVVVVRTU1RUVFNSUE1PUVBNSUhISElMTlJWWFlZWFhZWlxZLDk5Ojw8PDs6Ojw9Pj4/QEJDQ0FCQkFBQD8/QEBAQkRFRkZFRkhISUlLTExMTExLTE1MTE1PUFFTVFRUVVRTVFRSU1RUU1FQTUpJSkpJSUlJSUpLTVBVV1hYV1dYWFlTLDg3ODg5OTk5Ojo8PDw9P0BCQkFAPz9APz8/QUA/QEJDREVERUdHRkhJSUpJSkpJSktJSUtNTU9SUVJUVVRSUVJQUVJTUk9NTEtJSEhISEpKSUpJSk5SVVZWVlZWVlZRKjQ0NDU2Njc3Nzg6Ozo8Pj8/QEA9PD08PT8+Pj8+Pj5AQkRGRkZGREZHR0ZGSElISEpISEpJSk1NTU9RU1FPTk9OTU1PT0xKSkpISEhHR0lLSkhHR0tPUlNSUlJSUlNOJzExMjIzNDQ1Njc4OTk7Pj8+Pj88PDs6Oz0+Pz8+PTs+QENGRkZGRERGRUREREVHR0hISEhISUxMTU1OUE9NTU5OTElKS0pJSUlISktISElKSUdHSEpNT09OTk5OTk9KJjAvMDAxMjMzNDU4QEE8O0FFQj48Pjw/QD1CR0M+PDo+RkdGSkxKR0RFRUdIRUNEREVMSUdLS05PT1BQT05NT1FTUkxISU1QT05OTkxMUE9KR0ZMT0tLTUxLS0tLS0tHJC4vMDAxMjMzNDZBVFdFPElWUEE9QD9MTkNQXVJDPj1EVlZQW2JeWFNISFNYT0ZDQkZWUU9bXWBjX15aUk9VXF9iYllMS1VeYF5cVk1QXF5RRUdVWk9LTElJSUlISUlFIy0uLy8wMTIzMzRDYGVJO0xkZFFEQEBTVkRTaF1IPz5LYVpRYmxhV1NISlxnYVFEQERaUkxYW2RsYl5YUlhgX1xhaGdYT1ppZl1jZFRLV2ZgSktcXVBKSkdGRkdHR0hEISsrLC0vMDIzMzI/YWhJO0xkbmpWREBTVkBHYGVPQEFYYlFMY2tXSkdESVpqcGdRQUVcUEJERltsWU1JT2ZoVkpNWW5pU1ZqX0xVZl5JSV1qXFddU0pHR0VEQ0RFRkdDISorLC0uMDEyMzI+YWhIOkteXmVmWUlSVT9BVmlZRExdVUVLZG9hVktDRVhjYGZlUkhbT0E/QlpsVUdHU2poUkZIT2tvVVRqYVBWYVZFQk1famJTSERDQ0NDQ0RFRkdDICkqKystLzAyMzQ+XmZJOktdUU1fal1cVUA+SmRlUFZZRz5IYWlZT0Y/QVVdS05jaFlfT0A+QFdrVEZGUmppVEdHTGhqUFJsaGVnWkZAQUFRaWRJQkJAQEBCQUNERUZDICkpKistLjAyMjM+X2dJOUteUEFIXGpvWT89QldqZV9RQD1HYGVOQj89QVVdST1KYWttUT48QVhrUkVGUGdrWEdHUWZeSFBqY1tlYE1CQD5MaGJCPT8+P0BBQUJERUZDISkpKSosLjAxMjRBX2VKPEpbTT8+RllrVzw6O0hibFtFPDxFYGpaUEpBQ1ZcSzw7SGFqTz48QldpUUNESlxnYllXWl1NQU5nXklVZV1IPz5MZ2FDPD09Pj9AQEJERUZDISkoKSosLi8xMTI3SE1APEJKQz08Oz9KRTo4OD1LVkc3ODg8S1RQTkY+PkhKQTs5OEFMQTs6PEdTSUFDQ0pRV1hTTktBP0VQSkBCTVBGQD9FUlFBPj08Pj9AQEJDRUZDIioqKissLS8wMDAxNTg3ODo8PDs6ODc4ODg3Nzc6PTk1Njc3Ojs7PDo6PD09Ojk4NjY5ODc4OTs/QEBBQUJDRUVAPT07Ozs8Ozw8PkBAQD8/QEA+PT09PT5AQUNFRUZCIisqKyssLS4vLzAxMjQ1Nzg5OTk4Nzc2NjY2NjY2NjY1NjY3Nzg5OTo7Ozo6OTg3NzU1NjY3ODk6PT4/P0BAQUA8Ozo6Ojo6Ojs8Pj8/Pz8+PT09PDw8PD5AQkRFRUVBIywrKyssLC0uLy8wMTM1Njg5OTk4Nzc2NjY2NjY2NjY1NjY3Nzg4OTk6Ozo6OTg4NzY1NjY3ODg5PD4+Pj8/QD88Ozo6Ojo6Ozw9Pj9AQD8+PT09PT09PT5BQ0RFRUVCJC4tLi4uLy8wMDEyMzU2ODg6Ozs6Ojo5OTk5OTk5ODg4ODg4ODk5Ojo7Ozs6Ojk5OTk5OTk6Ojs7PT0+Pj4+Pj49PTw8PDw9PT9AQUJCQkJBPz8+Pj4+Pj9BQkNERERAKTU1NTU2NjY3Nzg4OTo7PD0+Pz4+Pj4+Pj4+Pj4+Pj4+PT09Pj4+Pz8/Pj4+Pj4+Pj4+Pj4/Pz8/Pz8/P0BAQEBAPz8/Pz9AQEBBQkNDRENDQkJCQkJCQkJDREVGRkZCDxMTExISEhMTExQUFBUVFRYWFRUWFhYWFhYWFhYWFRUVFRUVFhYWFxcWFhYWFhYWFhYWFhYWFhcXFhYWFhYXFxYWFhYWFhYXFxYXGBkZGRkZGhoaGhoaGhoZGhobGxsZBgcGBgYFBQYGBgYGBgcHBwgHBwcHCAgICAgICAcHBwcHBwgHCAgICAgJCQkJCQkJCQkJCQkJCgoKCgoKCgsLCwsLCwsLCwsLCwsLDAwNDQwNDQ4NDQ0NDQwLCwwMDAsL", "FBUVFxgZGRwfICIjIiEhIh8eHh8fHR0gIiEgICAfICIhICMmKCkpKioqKiosLSkoKSknJiQkJCYnJykuLigkIyQlJiclJiYkIiMhHx8lLTAuLy4tLi0rLConJCUrOTosHCk1PUA/QUhSVVdXVFRVVE5KSUhIR0dISUlISUdHSk1MTExNTk5QUlZXVVNTVFJRUlFPTk1NTU5RVFZVVlRTVFVXWFlYWFhUUEo+PEVUYWVjZWZkZWBeXVtYVFheXFxRMj9BPjw8QEhRUlFOTE5OTElIR0dFRERDQ0ZDQ0NDRUhJS0xLSkhKTlJVU1BQUVBQUE5LS0tLTE9SVFZXWFdWVVZXVlVWWFdXV1hWXWNnZWFdXV5aWFRYW1tZVVhbWmBbLzg3NDY8QUI/PDs8PT9BQEBCRENCQUA/QUNAQEA/PkFESUpFQkRGR0lNTkxMT09PT01KSElJS1BTUlFTVVZUUlFQTU1SVFJTUU9NUVhSTktHRkdFRktUV1lYVFRWVVZOLTU3OTs8PDs4Njg6PD49Pj9CRERCQD4/QUQ/QEA+PD5CSEdCQURHRUVKTEtLTU5OTk5NSEdKTE9ST05SVVVTUVFRT09TVFFQTkxIRkxKSUdGRUZFR0lRVFlbV1VWVVZNMjo6Ozg2ODg2Njg5PD08PT0/Q0RBPjw8Pj49Pj8+PDw/Q0RBQENHRkNHSkhJSkhJSUpNSUdKTVBTUE5QU1JQTk5OTU9RVFBKSklGRUVFRUVFSElGRUlNUlZXVlRTVFdLNDgzMjAzNTY1NTc4Ojo6Ozw9QEFAPTs7Ozs7PD4+Ozo7P0NDQkVIRUBESEdHR0VGR0dJSEdJS0xNTU1OUFBOS0pJSktMUE9LSklGRUVGRURHTEtHRkhKT1NTUlBQUlRHKzEwMC4wMzM0NTY3ODk5Ojs7PT8+PDs6OTk5Oz4/PDo6PEBCQ0dIRD9CRkZGRENFRkZHRkZISEhJS0xMTU5OTEpJSkpJSkxKSUhGRUVGRERJS0lGSEdJTFBOTkxMT1BEJy4vLi4vMjQ0MzQ1Nzg5Ojo7PD08Ozs7Ojk5Oz4/PTo5Oz1AREZGQT5AQ0RCQUJDQ0JDRUVFR0ZHSElJS01OS0pKSkpJR0hISElISElIRkdIR0ZFRkZISkxKSUpKSUtBKS8uLS0uMDIyMjM0NTg/Pjo7Pz86Ozw8PkA8P0VBPDs5O0FEREdHRUVFQ0JEREFCQT5BRkRGSkhHSUpMS0tLS01PTk1KRkdKTU5NSkpISkpJRUJDSEZHSUlHR0lJR0g/Ji0sLC0uLi0vMjIzMz9hUzs9VF1EOzs/TVpGSmNWPz04QVtWQ1NkX15cS0RZXklBQD9PWUtSXV1iYV1eU0hOXGBgZmFRR0VVaWBcX1ZIUGNaRj1NYU1HR0dGRUdHR0c+IykqKy0uLiwtMTMyMUBtXTo8XHVmSjo9T2ZHRGdqSTw3R2RUPlVwWEhMR0VhdGRKPj1TYUxGR01uZ01MSUtjZFNNW3BmTUNadldIYGlNRmBtT0JdXktGRkRDQkBDSEY9IicoKCksLiwtMjMxMD5rWzg7WWdnaUs7TWVIPFVwVDo+Vl5CPlRsU0JFQEJaZ2pmSzpQYUo7O0NsZEVBQVprVUVESGVxVkJXdFFAV2lMQEdlZVxfR0NEQkFAQT1ARkU8IicnJiYoLS0vNDUyMD9sVjQ7WVtIZWpPT2RHPEhmZEFKX0s7P1NvZVpQPj9ZWE1ma1BUYEk6OkJrZERAQmNsTkNERV1yWD9VdFtSYlxCPj1Lb21KPD9BPz09QD0+REM7IygnJiUmKi0xNDQyMT9sVDI5WFs9SGFuZGVHOj5VbFRWWjs6PFJtUD5BO0BbWD1DYWtnY0k6OEFrY0M/QmBvUkFBQl1sUDxSdGBmbE8+Pj09ZGo/Oj09PDs9QDw8Q0I+JSknJiUlKC0yMzIxMUBsWDU4WFs9PUNddGpEODpGZm9eRjc5OlFrTz1CPEFcWT43QV51aEc5N0BrY0E+QVFtZkxCS2ZcRDpRc1BIY2ZNPjw9ZWtAOTs6Ozw8Pzo6QkM/JisoJiUmKC0yMjExMj1hVjk4UVQ7OTc9Vl1ANTU7U2hQNDU3OExmYl5ZQj5VVD45Nj1XW0M5Nj5hW0A8P0NTZWNeXlVDPjpMZkk7R2FfRTs+X2NBPDk5Ozw9Pzs8Q0Q+JispJyYmKCwxMzExMTI4Ozg2Ozw5ODU0Njg1NDQ2PT41MTY1Nzo8PkBAPDo+Pzw4NDM2ODY2Njg9Pzw8PUBCRUxMQjw6Ozo7PDo5OT9CPj08PD8+PDc2OTs8Pz4+REQ8JiwsKignJyktMTEvLy8wNTc2ODg4NzU0MzM0NDQ2OTUvMTQzNTY0Nzk6Ozo6Ozo2NDMzMzM0NTY3OTo7PD9BQUJAOzk4ODg3NTg5OT0+Pj09Ojs9Ozc2OTs7PUJDRkQ6JiwrKyopKSorLzEtLTAuMzY3ODg4NzQzNDQ0NDQ1ODYxMjIyNDQ0Nzo7Ojo6Ojc1NDQzMzMzNDU2ODo7Oz4/QEE/PDg3Nzg3Njg5Oj5APz8+PDw8Ozg2OTs6PERHR0M6JiwrKywrKysrLC0tLjEvNDU3ODg4NjMzNTU1NTU2NzYzMjAwMjM0Nzo6ODg4NzU0NDMzMzMzNDU2Nzk6Ozw8PT8+Ozk5OTk5ODg5Oj9BQUBAPTw7Ojg4OTo6O0FDRkI3KzExMTExMjIyMzM0Njc2Nzk7PD08Ojc5Ozs7Ozs8PDs5NzQ0Nzk5PD48Ojo6OTg4ODg4ODg4ODo8PD09PT0+Pj49PT09PT09PT09PkJEREREQkA/Pz8/Pz8/QEBBR0Y7JSoqKioqLCwsLC0sLS0tLS0uMDAwMC8wMDAwMDAwMDAwMC8vMDExMjEwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMTAwMDEwMDEyMjIyMzMzMzMzMzMzMzMzNTYwBwgICAgICQkICAgICQkJCQkJCQkJCQkJCQkJCQkJCQkJCQkJCQkJCgoJCgoKCgkJCQoKCgoJCgoKCgoKCgkJCQkKCgoKCQkJCQkJCgoKCgoKCgsLCwsLCwsLCwsLCwsJ"];
    static readonly string[] AsideTreePlates = ["L0dERDs7PUJCPkA9PDtES0c/P0E/Ozk+QUFBPTxAQ0JCQ0BERkFBQUNBRUNAQEJBQEBAP0JCQT4+PT5CQz48Pj08PTs9P0FAPj49RUlJSE5TWVRQVVNOSkxDPTo8SUVJPXVtZWNhcmlgYmRkYV5cYmVkZFxYWV1lZWRjYmdrbGtqa2hqaGVjZGJhY2RlZGRlZGZlZGVkZGVlZmVoaWhlZGVlZmhpaWppZ2lobXVzc3l9g4aAf3JnY2JkdmhmcHR8KHRtSGpWgYdwdYiTipGVg2hrdXFyg4J8foSKi5OWh2Zob2x1fnRteHZ0cHJ2dHl9fYqBeICEhoeKjIR9hZCDc2dha3qDg4mDh42QmKePeW99h4Z/fGtZXW1tcWdhUGd5OGFxVlt8s8S1qa2yssLGt6aopqmtt7ixsbGyusfCsKCjoKKqr6qntra3sbCyq62vssG+rbK6vri4rK6ppauenaGeoKqyqayrsLKrr7arqq63wcKympeRm4yPmI9nVmdyTU5eepmvwMjPzcO8wczDxsfAp6ezvsvR0sjDy9DGxMbKzdLU0c3U18/a3dnV09HLzdjZ0NC6pZ+8wsXBuK+rsby4trS2trS2vb26r6eptr++u7e3l5SptKuvs7Wmg2hXc6avycbG1dLf3djN1dzb3NvKaG+dbKXg4dvU3N/V09jb393c2dXl39zf5+Ha4uHa19rf37mDp4qv0tLTxb25ur3BwcLDwrrAxszGt7CosbjDyM/GqKe/u7q7xL29tJqcfsO0ztHZ4+Dj4ujh5ubm5uHabYvif3LOquLk5b+tore0rqLAoqbSnKTj6cGbzZmJmrjh4pF329TFm5HNoo+xuouYtoqoxL6ah8bJsoyIirHB1dnDtrrAuL7S1by0uLO1hNLPzcrW4OTi3N/i5ePq7Ovfbojmm4ejWMbo33qv1MV4t8nRiZHaoGfa6Kif2nZ3w8vm5a9bseHagWSwjbO/xHSTyGyoy8uPbsjNk2qtqLjFz9a/yLi5v8bLz8S4urexhtTJzc/W2d7b09ba3d3n7OzkcIK9j7iLcI7c3Y52zeOSgM3eiZLm2Wyx1o3G4Xdruc3l5duLVq7bhkSOwdDMznmVy3Cyz8qTb8rRqGCTwcDHyc3Gtq6zucvGyczHuZmiesy+wsfb2s7IydTZ5+bn6ebeboG7wrZuelzL5NGPb8TUhnK+ho/k6I96qpbV2XNorMLm6OHTgVG4hTFpuM/RznqXyG2wyMOUa8PHwp5eirrGv8rEsauwq7G9wb66oZqmcLWvzNLW0MfDu7XI5eLi5OLbbIja0Y2WrmOb2tbYfZfVx2OSf4jW2rROYrPW13B63d7j4dfYzGSMglt/a7XQz3qUvGapxLaNaMC/ur6XXLe9rcO+pZavqqCtycTJpKWvXo+uzdHJxcvDs6O92dnT0NbOZnnWuHu1yZ1zwJu1k6GVq3ujdn/Jyr5rcMrSz3dwtbXW2ay4zICXgmS0hm+sx3eMslp+lYR3UZWDgZeXhsW/s7Wxnomcq7C3v8vIuqKdT4qpsra3tsTApqfHxb7Kvb2tWlu4vrG5t7yrxLKzx86hnKjAp6S6uLyxtc7Pzb65wL/Lz5xwhp68rqG6waSiup+juqKinqOflqOeoo2guMrNwrevqKWXp6+3q7arqY57VY+cko6Pr7mjlK7Rp6m5ioWTj4+psa+gn6yuur3FzsKmnZWfoqygpLS6w8vHyMzMybmyurytucbKzsDBxL6+q6arsbC1s6+2uK+ztq2onri3uK6vmZibm5Whl46KcXeJW4+ZkG55lIuFi5WGd3x/cnNvd3WBgoB6fIuChIeGiIB1d3B5d4Bzf5eXmZ2bmpeUjoR/hYyYlpaWmY6Di4d5cnh9gYGFhYaIiXh2gXJsd42Rj36AgHuBfWNkZGhrZ3aCJjw6PjY2Oj1CRUI8PDk4OT8/Pz5BQ0ZHR0pIRUI6Oz8+Pj9CREZITFJTUlRRTUlHRkZFR0hKSkxMTUg9OzczMzU3Ozw9QEJEQzgyMS4vNTo9Pz9CQ0RFQz43NTEzOTg8", "KTYkHxIZGzIlGyUfGR43NyoSFyo1MSMpKzE3NB8gKCMhJRomPislKyosODkpHygmICYjHDA3NCosJyUzPSAYIh8iIxkpNTQrKyYkNDcpGSMtOjMlICgqHigiHhoWJy87SHNpb2NiamxoZGhlY2Blb29nZWJfX19pa2lmZGZrbW1ubWtubWloamloa2tpaGlpZ2lpZmlpaWZmZmZqbGhkZWNjZGRoaWppaWppbnR5eoKHj4+GioF2c3NobmZpdnJ6KG9ZPl1HamdOWWtyaW5tYU5TXFZYYGFeYWdqa29xalJSW1dfXlhVWlpXV1dcWlxgYW1iZG5ra2lnbGVcZHFpWE9NWWBlZm1mam90eYhzYVlma2tjZllISl1ebF1mTFxyMH2CV2pkobWhlKWyrLjBqZCSkZKWqaqfnqerrrq7poeLi4qWoJWQoaGdlZmelZ6gnq+nlZ6lrqqsp6Wboq6ajYmGjZuonqafpqyrssSpnZaksLWkl4p6hIaAh3piUG+FPkJQWHCZt8XDvbSvtMXBu7m1rrK7wcTCwbq2vsm/uba6tLu9v76+yMfQyMTDvcC9v83QwMO+sam3r7Oyrqifp7SvrrKzrK+usrGuqaWos766v7mvk46aqpmgqaN+X1RObYGQqrW3wcPX1MvAxtDIysV/VYJvns7b3M/I0dHLytHU2tza1tLf3tXb4uHb3t7X19na2st9hGST0NLPwbi1tr++vLm+vra+yMjBs62qsrrBu77Bopu2u7S1tri3ooZ3grWx1M3N3dbg3uDS2uDi3tmVUNGQTMzC2OLZ2buipM+1pKnIrMTEosne4bW2zaipps3c35xVzruot57EuZaqvaeZt5+eury1lK3EvLGIfZO90NXCqrHBuLrG0LWytqaxjMu+xsfW4ePg2eTk5ODl5OKZUNO7UsJWpurmrXi/m59zuZbDU7vBS6fp43OjyEyOmMLh4aJCwd3Sn0i6hni0w5BVxGlxxMivRZ3Fx255kYjFz9S6wLq5sr3P0b2ts760jdHOzczV2uDh1dXb3dvl6uuiUcyee6NQZ97gpV3N5axdx9jPT7zdinHfyXjT0U2lzdzi4dRoVsTaqUaJisTDzZtSy250zcu2RqbOxmVqvbzEx82/wrO4v8jEzcvBvKimjdHAxcrW2NfPy9PV3Nvj6OShTJ+Qw3SESb3c14Zcv9uKXrnHTrzjxk29mJra0Eh3fMjk5t3LXk2/qSlLuc7P0JxTzW15ycW1R6TKxrJZabDIw8zFrKquqcDEwMPAr5GhfMSxwMfY1L++u8fT6OXj4d+dUdLYumCUV3rX3dSAXNLWfVm5TLje3G1vc77Ux0qnytzj5t7cyEp8oz9aaLzN0ZtTxWl2xr+1RJ/Fw76uTnK+sse8rqSuoJ62w7m/lqKoa6KvztLQycW/sKbB4d3X2duYUNbXhYvInkSxqsa7ZaTGtV2uSKzN0J4ugMvQwUafz83e3LnK1oRtnkiraGW30JtNtmBkuZadPo2wm5O8hXW2qLq8m4anpaWryMnJqqKqXIiyxsS9vca+rJ6+0dLLw8t/P77He6PDtWaPnYCPsaF8iKGsZKDFwbl6stPQt2V2hbTT14t+pHWfmF6ku31psJNio2xTcWWMUF5rfHV4hbrCta6lnZGUpK62sMK+vJ2IVoqfoqimqsC3lqbRuKzIq5iEcZm+wMCyp7O6xcLM1s6uo6i2t7ywrbe6wczLzNDPx8LAx7x/irHGxLu6wr+1t7Gxu7WvqKqwsLCtsK6vq8DEv7KsnJqXp6yvpq6hiH11ZZWfi3yDsKuOjarBkpqnfHuJj46hnp6MkKOjrbC0vKyTi4qQlp+HmLa7wcfDwMLAwLGrtLzCwsTEx7q7wryynKKkrKqvqa+ys6iytq6YlLSvsqCclZCXlYKKfHp6ZnSNTXJ3d1xhaWNpcHBZWlhXVFlTWldiYGFgYmtjZmJcXVpXXFZfXmRXZHZzdHd2c29rZ19dY2hxa29vcWhaX1tSUlNXYF1gYmNjZFZPV0xLVmVpaV9jZl9qaVFLU1ZVWGJm"];

    static readonly string[] AsideRefundPlates = ["gnNXSlNja2JZXV5UWn6PdVVWbYOHfHV1eol2ZmhxbmVmW2d8gHd3gnh6h350dHZza19kdoB5cXp2dnaFalBUYWdhW2Z5hXNzfHqBjYNrZHyWj3Bmc3VtaG9zaFdabY+Sqa+gnZ2puKecpaWmpZ+ko5+hnJqnp6yxrqy0qqmwrKSqqK6urqaloqKssKSirKqjqq6pq6+tq6uvraezsKWjo5+hpKevsaeus6mwv7+7vMbDvL6/uKynq6yxsq61tsS9p693kpWmw6mjycbPyb/CrKO4sa24u769ysLIycrEspuoq7mzt6e0rayvtLGys7W6xMe6xs7CxsfDwbe9ysevpZilt7vDz7++yczO2dC+qru+t7e5tZaLqrGwt6KQlLm/prignqzc8Ovc7PHt7PTv6O3j6+nw8ezp8/Hu8fTx6Nji6OHu6tbi7e7v7uvr7+3w7unr6u/x8u/u7+zp8evm4erf2+vs5/Dt5PHv8u7u4eLq8Ord4dzT2tjT0reamrS6jIKfyN3q7/Xy5c/R2ODu7/Tu9ff4+Pj6+PX4+fb0+vb39Pf18fbx8PP0+Pfy+Pj29erMz9TT8PXz9vH19PDx9vLv9vPv7/T08PPy8uzy8PPw8fHj4O3v7O3y8t69qJaf1trr7/Tz6/LyynaipJLW+PDz7ezx7+Xu7PPs9/Tw8PP78/j29+/w8PPv6fb39ffy+OFwiauWyfb49fL3+Oba6fLo4ebx7+7o5u/38+ns4OHs6vPjztvx9PP09O7n4cvJ6PLy9Pny7/T51mnUyG2x+erGyNvgzq7P1OKv5fnyy830tNr49d/J5sbD0M/N3/fz9fSCs+CQj93M6fvy0c3EwdC+vNfUv+bNq+j35rjS1KHJ1tfBu8Hl9/j29PHx9e/s+Pjx9ff1+ff41WXh14C1+vKPn+XgtYvR3txzzfr4qKjwaJPX9Nel5Iyk5sehotf19fJ5rOilmLZ0yPvqi67ZyJ+b2uWyg+PKesr0y6PVzmW93ayRz9fk9vf29/T29fDs+Pj3+PP19/j31Fuyrpze9/KTkcndtHW+2OJvz/n9n573iIqO2tas64yk8/nPgbX29/ZzqdOpya94qfTzrYPO7baJyfO/gOLmk5r0tsLy0VO2z8iCserx9/bz9/bx6PLz9/X09vX69Pn4y1iadoz39/CXksnYsHjGzt5w0fn8oqH1qbyYibSz7omh6/rmkLD2+vZ5rtnS0ZWXgtjx66iFweOpgcy/hePzt4LKtdv20le/xe20gKHi9/b08/Xt5evp7/Dy+Pj59vbzxGXCr33E9vCQqO3rr3/f7OZ4yvPxsbXyhc3YnnqT4oad6/XOlcT6+/Z2rfLvt7XLiKro7OeajOfhhqK6gN3224VzwO/31WDW4urhlnbM5+b08/Pt7O7r5vD09fjy9fjwxGjO6ZuB2eeIdL7TqH7X+O2qq8zNs9boeMrv2ZCE24KCyc+ssen1+Pdxo/DYltzvo4PPvsW4pb7Mo72uedHz7al41fXyxVCduLWwlI3X7u329vXx6+PgzeLv8/f19/Tht2e06uCGiMDPx9nj3c3q9/Tn083V4u7uxt7z8t/W8c3C0+DY5vn3+uZ6l+Hr1u/32cbkzs/X3tbQ1+vSvujz6+bS6fby47jT2MnBxtHr8/by7PDs4tTL1+rq3tro6uPj4Mja2+XCq9jr4/Lv8O3l6/P08O7x9u/l5eLV7eDs6/Tz8Pf28fb39u/S2+/w9/j18/L28PDw9fLu8O3u7+3z7+vt7e/f6O7v6ujf3ufe3uzt4tC8vMzS3eLVu7rd29LW2tnFytvVycTDz9PS1tbR3eHZ593W4MjOzNHK4s7N6+Po7Ofs5ePq6uDc2t7X5uzm5NTf2NHN3tLf293Y29vi48jR3sfD4Ojg28/R0tXUxrChrMCxu9Tchn+GhXd5foWJhoFqb3Vme3d9fn+KjIeHhoGKe3hweXx5coN8kIWGnZydnZWWkYWAgIWIkpSRj5WUkHiBcWttY3B5hHR+gomFeWZqZF9oeXh0h4eSi4eSiHh2dXF0foJ/"];
    static byte[][]? asideRefundPlate;

    static readonly string[] AsideWorldPlates = ["T0k5NiUtLkI5LTozLDBKTT4pLT5HQjc/QD5FQzQ1Pjo2OS86UD86QUE9REk/Mjw8Njo2L0JGQTtAPDpEUDYsNTQ3Niw6REM7Pz05Rk1BMztGU04/O0BANT02MC4pPEBNVmZZV1ZQX1tQUVVWVFNPVFVVVE9MTVBWWVdUVFhcXFpZWlpaV1VVVVVUVFVXVlZWVlhWVllYWFdWVlZVV1hWVFNTVVZYWFlYWFpaXGRlZWpucnVwb2VbWFlWZlpdYWBvOWldOF9GaXRbYnaBeH6DcFdYY2Fhb29oaXJ3eHx/dVRSXVliZ19ZY2NfX19kYWRpaXltZnNzdHN0enFlbn50XVRPXWZubnZtc3uAhJV8ZVpocG5nZlxJS2FeX1ddQFFqRlNoSkxjlqmdjJCZl6Wrm5CQiouOmZ2WlJeXm6qmi05EdoV6f4+EX2uYkpSXjZWWlKChkpWZpZ2ekJSPj5aHgoeIiJKakJORlZiSlqCTkpWao6qahn95hHd3hHpVQ1lmdUJGY3ySoKixsaagoq+lp6qvr7K2s7CztaumrbGno2gqnrBkU6ywU4G6qYyJobKrmqClp7SvrJqaoaeei4N/iKGfnZ2enZuboqOhlpCUnqijpJ2fg3yOmpGXl5eJa1NIlI2WrqyotbHBv7qutLy9vL29x8fEwLjDxb21u8G9u54uqbhHLKW/YayJd5GFZ5++a1R7UKq3t2VgtbypQmR2WliUqqusqqCrsrKsoZ6Wm56qq7Gsk4+mpqChqaOknYeJl6mXs7K5xsHEw8nDxsfJxL++xMjJxsPIxsvFxsnHw7I6l5tuO4u1c6RXucfDo0+naF24RZXEw29iu7q0PYOqo2RAqLe0rKqxrrGwqquepZ6lubypmqGqn6S2vKKZn5qjora1srG7xMjIvsPGyMXMzs7HxsTKx8fDxM3LysjNzslOfHOkZ1aSh4FozMrEwFCLalKfXbTIxXBiuryzPoOqr6Azm7m1srSqsLGxtaSkqaavsLumsKGgpKuxta2eoKafsbqvs7W7vcPCt7q/wcDIz8/Oy8nFxsfGycnDxMLKz85yUWe+lzZrpIxVwcTGxFSNbz5bVrvHx3JlwcC5P4ezuaxApLq3tbKusra5sa6tsayvsLStn5mdn7Gtsbavp4aQn7Wmqa6/wLSur7u9y8nMy8bKycrBw8LBxcXDyMTJyseVI4K/uDs/u7NNjbW8nVOwcWG8Y2++xm9cuaWsPYS4sn9btba5saysrLCyr66tsKasqLGunZabkZmrp6WmkYiUiKGYsbe8uaqpn6CxzcrFxsXFwsjCvLu3t7i5w8TGxcawQpy6u2tUvr2VW3V9c569c2G7slx3sW9DcWGZR1h9cHemsrCzr6aop6ytrqiusLCmmK6plYaakIyYs6uzi4+den+ct7ixq7GrnI+lwcK7uL27v8XBtrqwsru4vsTCwsG6kKu0tqWWtK6uqaqqs7zFubm+w7mouLWkpaaopaSnrbu2qqSoqaGZp6amq62wtbaqmp+einmMlJyeqLSypZKQcnyXoqOioK2slpGur6W0q6eqsrK5t7mqoa+2ur3Cw7+yqqSxuLepo6qwsLq6u8LGvru3vMG+urKvsK2qr6+ssbGvrqqkoJ6doKOjpZ+oqLO0rJ6UkIyDlZuhlaWemHxreHyIf4J+l6uPdo2/mY+rfXCHioqcoKCNiZyfpquvt62UhYWQlZ2NkZ+lq7OytLq4taihqbCxtLS3ua+usq+tm5ean5+hnZ+kqaKop6WehaakpJuZhYSJjY2SioR4WGd4foKIgGBshHpzfYZ5aW52ZWhja2p2cnJrbn51fHx6fXRrbGZuanNicouMkJGPjIuHh3t1f4OPh4yLjYZ8gn1xbHFze3h6eHt+gXNwemxkbISFhHNxdWx2dVdVVlxgW2l4PT47Qjc2NjpAQj83NjMyMzs5ODg8PkBAQkRCPzw1NTw3OTg9PUFBRk5OTE5MSENBP0A/QENDRUhISUI3NTIuLy4yNzc4Pj9APzYuLikrMTc5PDo/QUBDQT00NjEwODk8"];

    static readonly string[] AsideLeftHeads = ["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"];
    static readonly string[] AsideShopBars = ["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"];

    static readonly string[] AsideGemButtons = ["GyQgISAcGxwcHBwcHBsdHh8gIB8fHiAeHB4hHiAdISQhICAhIB0cHR0fHyEjJSUkIyIiIiAkIiUkJCUiIiQkIR0bHh4hHh4hJCMiISEhIB8iISMgHyAdHB0fIB8fICIhMz40LCgkIiMjIiMhIyMlJigqLCssKiwuLS4vLDExMjAxLi8tLC4sLy4vMTEzNjU2MzMzMTE0MzU1NDQyNDc3MzAwLCsvMDAyNTIyMDAvLSwvLzIyLy8wMTE0NjMuNTc9LhcTExIREREREBAQEREREhITExMTExMTExQTExQUEhETEhIREhIREhISEhITExMTExQUFBQTExMTExMTExMUExMTExERExMTExMTExMTEhISEhITExMTExMTEhIREhMdIBQXExISExMSEhISEhISEhMTExMTFBQTFBQTExMTExMTExMTExISExMTExMTExMTExMTExMTEhISEhISEhISEhMTExMTExMUExMTFBMTEhISEhMTExMTEhISERESEhcVHhURDAsLDA0MDAsKCgoKCwsLCwsLCwsLCwsLCwsLCgsLCgoKCgoKCgoKCgoKCgoKCwoKCgoKCgsKCgoKCgoKCQkKCwoKCwsLCwsKCgoKCgoKCgoKCgoKCQkKCgoJCRIVHRURDQ4PHC8wHQ4LCwsOFRUWEwwMDAwPDQsLCwwMDSMcCwsLCwsLCwsLDAsLCwsLCwsLDAsLDiYTCwoKCxMoDgoLDAsMDAsMDAwMCwsLCwsLCwoKCgoKDBgiIRQKCRIVHBQQDQ8dU11KTR4MDAsRKDg0JxMOERMWFAwPFA8NDSsoEA8QEg8QDRESDRAODhAPEw8PERIOFTcbEBEMCxI4Fw8MERIOERIPEBMOCwsLCwoKCgoKCwsNJD1QTTYZChEVHRMQDRAvXEAdQTQPDAwMETInGjQYLjEyNh4pMCYNDSouKx4tMSkxFTA1Gy0iHycqLCskNyslLD0jLScSCxA6LjEXLTEiNDElLTIhDAwLCwsKCgoLDAwXQCM0Lig3DhETHRIPDREwTyAaQTEPDQwMEDImEDQsLSslKTM8LSkNDCpBISI1LyIwKCopLDUzKCovFjknNBUyGTYkNjARChA1GDUpOi8lNh0hNS8iDQsLCgoKCwsMDAwfUTwTGEVJExARHRIQDhpGZkdDRBoODQwMDzImDyRAHikqLSo4Ih0ODCk7MiU2IRokPRsXPCY5Lx02HjEkLw8xJjklIzodDBE1FzQmOCEeNRkbNSAbGBYVEwoKCwsMDAwaSCwcHDRBERARHBMPDzlnPSsnGBANDAwMDhsWDhcwEScyHxEeJRcODRgZIx0jJRQXLhAOIxQfGg4fIxYUGQwXJSUgIiQTDQ8cERsUIyMUGhANICIXHRwaGQsKCgsLDAsPLS1IQiwkCxERGxMPDiQxFhEQDw4NDAwMDQ0NFi0fDCMeDQwNDQ0NDA0NDQ0NDRYuHwwMDAwMDAwNDQwMDAwLDg4PDw8ODg0MDA0NDQwLCwsLCwsKCwsLCwoKCgoLCwoKESg3NiANChERGxMPDA4ODQ0NDQwMDAwMDQwMEBoPDA8PDAwMDAwMDA0MDQ0NDREaDwwLDAwMCwwMDQwMDAwLDQ4ODg4NDQ0MDQ0NDQwLCwoKCgoKCwsLCwsLCgoKCgoKCwsLCwoKChERGxEVExMTExMUExMTExMTExMTEhMTExMTExMTExMTExMTExMTExMTExMTExMTExMTExISEhISExQUExQUFBQUFBQTExISERERERERERIREhIRERERERERERERERERERUQHRITExQUFBQVFhQTFBUYGRQTExQVFhYWFxgXFxcXFxcWFhYXFxcXFxYWFhYWFhYWFRUVFhcWFRYWFhcXFxcWFhYVFBQUExMTExMSERUXFBUTFBQUExMTEhAQERIREA8RGRsbGxsZGBkbGxgYGRofHxkYGRscHB0dHiAfHh4eHh0dHR0dHR4eHh0dHR0dHR0cHBwcHBwcGxscHRwcGxsbGxoaGBgaGRkaGhkWFhwdGhoaGhkZGRgYFRMTFRcXFRMV"];

    static readonly string[] AsideChatPlates = ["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"];
    static byte[][]? asideBagTab, asideTreePlate, asideWorldPlate, asideLeftHead, asideShopBar, asideGemButton, asideChatPlate;
    int asideReads;
    DateTime asideReadsSince = DateTime.UtcNow;

        void StepAsideCheckSoon(int ms) => LookWant(LookKind.Panels, ms);

    void StepAsideCheckBag(string why)
    {
        if (!asideOn || !AsideGameFront() || !AsideGameRect(out var g))
        {
            return;
        }
        if (!AsideCheckSizeOk(g))
        {
            return;
        }
        AsideBoxes(g, out var bagBox, out var treeBox, out var m);
        var bagT = asideBagTab ??= [.. AsideBagTabs.Select(Convert.FromBase64String)];
        var treeT = asideTreePlate ??= [.. AsideTreePlates.Select(Convert.FromBase64String)];
        var refundT = asideRefundPlate ??= [.. AsideRefundPlates.Select(Convert.FromBase64String)];
        var worldT = asideWorldPlate ??= [.. AsideWorldPlates.Select(Convert.FromBase64String)];
        var leftT = asideLeftHead ??= [.. AsideLeftHeads.Select(Convert.FromBase64String)];
        var shopT = asideShopBar ??= [.. AsideShopBars.Select(Convert.FromBase64String)];
        var gemT = asideGemButton ??= [.. AsideGemButtons.Select(Convert.FromBase64String)];
        var chatT = asideChatPlate ??= [.. AsideChatPlates.Select(Convert.FromBase64String)];
        AsideMoreBoxes(g, out var leftBox, out var shopBox, out var gemBox);
        var chatBox = AsideChatBox(g);
        if (asideChecking)
        {
            return;
        }

        asideReads++;
        if (DateTime.UtcNow - asideReadsSince >= TimeSpan.FromMinutes(1))
        {
            log.Write($"Step aside: {asideReads} screen checks in the last {(DateTime.UtcNow - asideReadsSince).TotalMinutes:0} min; only overlays over the checked spots are left out of streams");
            asideReads = 0;
            asideReadsSince = DateTime.UtcNow;
        }
        var mapStrip = FmWaypointRead.Strip(g);
        Bitmap? mapGrab = null;
        Bitmap? bagGrab = null, treeGrab = null, leftGrab = null, shopGrab = null, gemGrab = null, chatGrab = null;
        Rectangle bagAll, treeAll, leftAll, shopAll, gemAll, chatAll;
        try
        {

            Rectangle Near(Rectangle b) => Rectangle.Inflate(b, m + b.Width / 10, m + b.Height / 10);

            if (CaptureGuard.NoHide && new[] { bagBox, treeBox, leftBox, shopBox, gemBox, chatBox }.Any(b => CaptureGuard.Covered(Near(b))))
            {
                FmCoveredSay("a step aside spot (read around the overlay)");
            }
            bagAll = treeAll = leftAll = shopAll = gemAll = chatAll = Rectangle.Empty;

            bagGrab = AsideGrab(bagBox, m, out bagAll);
            treeGrab = AsideGrab(treeBox, m, out treeAll);
            leftGrab = AsideGrab(leftBox, m, out leftAll);
            shopGrab = AsideGrab(shopBox, m, out shopAll);
            if (gemT.Length > 0) gemGrab = AsideGrab(gemBox, m, out gemAll);
            chatGrab = AsideGrab(chatBox, m, out chatAll);
            mapGrab = CaptureGuard.NoHide && CaptureGuard.Covered(mapStrip) ? null : LookCut(mapStrip);
        }
        catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            bagGrab?.Dispose();
            treeGrab?.Dispose();
            leftGrab?.Dispose();
            shopGrab?.Dispose();
            gemGrab?.Dispose();
            chatGrab?.Dispose();
            mapGrab?.Dispose();
            return;
        }

        List<Rectangle>? Cover(Rectangle at) => CaptureGuard.NoHide && at.Width > 0
            ? [.. CaptureGuard.OverlaysOver(at).Select(k => new Rectangle(k.X - at.X, k.Y - at.Y, k.Width, k.Height))] : null;
        var (bagCover, treeCover, leftCover, shopCover, gemCover) = (Cover(bagAll), Cover(treeAll), Cover(leftAll), Cover(shopAll), Cover(gemAll));
        var chatCover = Cover(chatAll);
        var signCuts = zoneGame == "poe2" ? WindowCuts(g) : [];
        asideChecking = true;
        var seq = asideKeySeq;
        var begun = DateTime.UtcNow;

        _ = Task.Run(() =>
        {
            double bag = double.NaN, tree = double.NaN, world = double.NaN, left = double.NaN, shop = double.NaN, gem = double.NaN, chat = double.NaN, map = double.NaN;
            Dictionary<char, (double Best, bool All)> signs = [];
            var pri = Thread.CurrentThread.Priority;
            try
            {
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
                if (bagGrab is not null) bag = AsideScore(bagGrab, bagAll, bagBox, m, bagT, 96, 24, bagCover);
                if (treeGrab is not null) tree = AsideScore(treeGrab, treeAll, treeBox, m, treeT, 96, 16, treeCover);
                if (treeGrab is not null && !double.IsNaN(tree) && AsideRefund(treeGrab, treeAll, treeBox, m, refundT, Math.Max(tree, AsideScore(treeGrab, treeAll, treeBox, m, worldT, 96, 16, treeCover)), treeCover)) tree = 0.99;
                if (treeGrab is not null) world = AsideScore(treeGrab, treeAll, treeBox, m, worldT, 96, 16, treeCover);
                if (leftGrab is not null) left = AsideScore(leftGrab, leftAll, leftBox, m, leftT, 96, 24, leftCover);
                if (shopGrab is not null) shop = AsideScore(shopGrab, shopAll, shopBox, m, shopT, 48, 64, shopCover);
                if (gemGrab is not null) gem = AsideScore(gemGrab, gemAll, gemBox, m, gemT, 96, 16, gemCover);
                if (mapGrab is not null) map = FmWaypointRead.Plate(mapGrab);
                if (signCuts.Count > 0) signs = WindowScores(signCuts);
                if (chatGrab is not null) chat = AsideScore(chatGrab, chatAll, chatBox, m, chatT, 96, 16, chatCover);
            }
            catch (Exception e) when (e is ExternalException or ArgumentException or InvalidOperationException)
            {
            }
            finally
            {
                Thread.CurrentThread.Priority = pri;
                bagGrab?.Dispose();
                treeGrab?.Dispose();
                leftGrab?.Dispose();
                shopGrab?.Dispose();
                gemGrab?.Dispose();
                chatGrab?.Dispose();
                mapGrab?.Dispose();
                signCuts.ForEach(c => c.Cut.Dispose());
                try
                {
                    BeginInvoke(() =>
                    {
                        asideChecking = false;
                        loadRead.Add((DateTime.UtcNow - begun).TotalMilliseconds);

                        if (seq != asideKeySeq || !AsideGameFront())
                        {
                            return;
                        }

                        {
                            double best = double.NegativeInfinity;
                            foreach (var s in new[] { tree, world, gem })
                            {
                                if (!double.IsNaN(s) && s > best) best = s;
                            }
                            if (!double.IsNaN(tree) && tree < best) tree = Math.Min(tree, 0.49);
                            if (!double.IsNaN(world) && world < best) world = Math.Min(world, 0.49);
                            if (!double.IsNaN(gem) && gem < best) gem = Math.Min(gem, 0.44);
                        }
                        asideGoneNow.Clear();
                        asideLeftSure = false;
                        if (signs.Count > 0)
                        {
                            bag = WindowJoin("open_inventory_panel", bag, 0.6, signs, "I");
                            tree = WindowJoin("open_passive_skills_panel", tree, 0.5, signs, "R");
                            gem = WindowJoin("screen_gemcutting", gem, 0.45, signs, "G");
                            left = WindowJoin("screen_left_panel", left, 0.7, signs, "SCTO");
                            WindowEsc(signs['E']);
                        }
                        if (!double.IsNaN(bag))
                        {
                            var hadBag = asideOpen.Contains("open_inventory_panel");
                            StepAsideApply("open_inventory_panel", bag, 0.6);
                            if (!hadBag && RewardMaybe)
                            {
                                LookSame(LookKind.Click, "the bag opened in town (a reward?)", 20, () => ScreenClickLook(Cursor.Position));
                            }
                        }
                        if (!double.IsNaN(tree))
                        {
                            StepAsideApply("open_passive_skills_panel", tree, 0.5);
                        }
                        if (!double.IsNaN(world))
                        {
                            StepAsideApply("open_world_panel", world, 0.5);
                        }
                        if (!double.IsNaN(shop))
                        {
                            StepAsideApply("screen_shop", shop, 0.6);
                            if (shop < 0.6)
                            {
                                StepAsideApply("open_microtransaction_panel", shop, 0.6);
                            }
                        }
                        if (!double.IsNaN(gem))
                        {
                            StepAsideApply("screen_gemcutting", gem, 0.45);
                        }
                        if (!double.IsNaN(chat))
                        {
                            StepAsideApply("screen_chat", chat, 0.6);
                        }
                        if (!double.IsNaN(left))
                        {
                            StepAsideApply("screen_left_panel", left, 0.7);

                            if (WindowSkills(left, signs, why, begun))
                            {

                            }
                            else if (left >= 0.85 && !asideOpen.Contains("open_skill_panel"))
                            {
                                ScreenSkillByClick();
                                LookAsk(LookKind.Scroll, "a left panel seen", 20);
                            }

                            if (left < 0.7)
                            {
                                foreach (var lp in AsideSide.Where(kv => kv.Value == "left" && kv.Key != "screen_left_panel" && kv.Key != "open_skill_panel").Select(kv => kv.Key).ToList())
                                {
                                    StepAsideApply(lp, left, 0.7);
                                }
                            }
                        }
                        if (!double.IsNaN(map))
                        {

                            var mapWas = asideOpen.Contains("screen_map");
                            if (map >= 0.8)
                            {
                                asideSigned.Add("screen_map");
                            }
                            else if (map < 0.45)
                            {
                                asideGoneNow.Add("screen_map");
                            }
                            StepAsideApply("screen_map", map, 0.7);
                            WindowTravel(mapWas);
                        }
                        StepAsideFullGuess(bag, left, gem);
                        if (signs.Count > 0) WindowSay(why, signs);
                        ArrowClear(screenPausedAt is null && !double.IsNaN(map) && !double.IsNaN(tree) && !double.IsNaN(bag) && !(gem > 0.46 || tree > 0.69 || world > 0.7), begun);
                    });
                }
                catch (InvalidOperationException)
                {

                }
            }
        });
    }

    int asideKeySeq;

        static bool AsideChecked(string panel) => panel is "open_inventory_panel" or "open_passive_skills_panel" or "open_world_panel" or "open_microtransaction_panel" or "screen_left_panel" or "screen_shop" or "screen_gemcutting" or "screen_chat" or "screen_map"
        || (AsideSide.TryGetValue(panel, out var side) && side == "left");

        bool AsideCheckSizeOk(Rectangle g)
    {
        var r = (double)g.Width / g.Height;
        var ok = (r >= 1.74 && r <= 1.80) || (r >= 1.55 && r <= 1.65) || (r >= 2.30 && r <= 2.45);
        if (!ok && asideSizesLogged.Add(g.Width + "x" + g.Height))
        {
            log.Write($"Step aside: no screen check at {g.Width}x{g.Height} (not a tested shape: 16:9, 16:10, 21:9); keys still hide and show the overlays");
        }
        return ok;
    }

        static void AsideBoxes(Rectangle g, out Rectangle bagBox, out Rectangle treeBox, out int m)
    {
        var left = g.Right - 0.615 * g.Height;
        bagBox = new Rectangle((int)(left + 0.08 * g.Height), g.Top + (int)(0.062 * g.Height), Math.Max(8, (int)(0.09 * g.Height)), Math.Max(4, (int)(0.028 * g.Height)));
        treeBox = new Rectangle(g.Left + g.Width / 2 - (int)(0.10 * g.Height), g.Top + (int)(0.012 * g.Height), Math.Max(8, (int)(0.20 * g.Height)), Math.Max(4, (int)(0.032 * g.Height)));
        m = Math.Max(4, (int)(0.025 * g.Height));
    }

        static void AsideMoreBoxes(Rectangle g, out Rectangle leftBox, out Rectangle shopBox, out Rectangle gemBox)
    {
        var h = g.Height;

        gemBox = new Rectangle(g.Left + g.Width / 2 - (int)(0.13 * h), g.Top + (int)(0.855 * h), Math.Max(8, (int)(0.26 * h)), Math.Max(4, (int)(0.045 * h)));
        leftBox = new Rectangle(g.Left + (int)(0.24 * h), g.Top + (int)(0.004 * h), Math.Max(8, (int)(0.18 * h)), Math.Max(4, (int)(0.045 * h)));
        shopBox = new Rectangle(g.Right - (int)(0.095 * h), g.Top + (int)(0.84 * h), Math.Max(6, (int)(0.09 * h)), Math.Max(8, (int)(0.12 * h)));
    }

        static Rectangle AsideChatBox(Rectangle g)
    {
        var h = g.Height;
        return new Rectangle(g.Left + (int)(0.485 * h), g.Top + (int)(0.371 * h), Math.Max(8, (int)(0.165 * h)), Math.Max(4, (int)(0.0275 * h)));
    }

        static Rectangle AsideAll(Rectangle box, int m) =>
        new(box.X - (int)(box.Width * 0.03) - m, box.Y - (int)(box.Height * 0.03) - m, (int)(box.Width * 1.06) + 2 * m, (int)(box.Height * 1.06) + 2 * m);

        Bitmap? AsideGrab(Rectangle box, int m, out Rectangle all)
    {
        all = AsideAll(box, m);
        return LookCut(all);
    }

    bool asideChecking;
    bool asideLeftSure;
    readonly Dictionary<string, int> asideLow = [];

        void StepAsideApply(string panel, double score, double closed)
    {
        var was = asideOpen.Contains(panel);
        var sayOpen = score >= 0.85;
        if ((sayOpen || score < closed) && sayOpen != was && asideKeyAt.TryGetValue(panel, out var keyAt) && DateTime.UtcNow - keyAt < TimeSpan.FromSeconds(1.2))
        {
            log.Write($"Step aside: screen check says {panel} {(sayOpen ? "open" : "closed")} ({score.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}) just after a key, left as the key set it");
            return;
        }
        if (score >= 0.85)
        {
            asideOpen.Add(panel);
            asideLow.Remove(panel);
        }
        else if (score < closed)
        {
            if (asideByKey.Contains(panel) && !AsideChecked(panel))
            {
                if (was)
                {
                    log.Write($"Step aside: screen check says {panel} closed ({score.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}), kept open: a key opened it");
                }
                return;
            }

            var sure = asideGoneNow.Contains(panel) && asideSigned.Contains(panel)
                || (panel != "screen_left_panel" && AsideSide.TryGetValue(panel, out var at) && at == "left" && asideGoneNow.Contains("screen_left_panel") && asideLeftSure);
            if (was && !sure && (asideLow.TryGetValue(panel, out var lows) ? lows : 0) < 1)
            {
                asideLow[panel] = 1;
                log.Write($"Step aside: screen check says {panel} closed ({score.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}), closed if the next look agrees");
                if (panel is "screen_gemcutting" or "screen_chat" or "screen_map")
                {

                    LookAsk(LookKind.Panels, panel == "screen_map" ? "the map closed?" : "Gemcutting closed?", 250);
                }
                return;
            }
            asideLow.Remove(panel);
            asideOpen.Remove(panel);
            asideLeftSure = panel == "screen_left_panel" ? sure && was : asideLeftSure;
            asideSigned.Remove(panel);
        }
        else
        {
            asideLow.Remove(panel);
        }
        if (was != asideOpen.Contains(panel))
        {
            StepAsideUpdate("screen check " + panel + " " + score.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            if (panel == "screen_chat")
            {
                var open = asideOpen.Contains(panel);
                asideChat = open;
                var moved = string.Join(", ", AsideOverlays().Where(o => asideHidden.Contains(o.Form)).Select(o => o.Name));
                log.Write($"Chat: {(open ? "open" : "closed")} (key {asideChatKey}, {score.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}), stepped aside: {(open ? (moved.Length > 0 ? moved : "nothing overlaps it") : "none, all back")}");
                asideChatKey = "a click";
            }
        }
    }

        static double AsideScore(Bitmap grab, Rectangle all, Rectangle box, int m, byte[][] tpls, int w, int h, IReadOnlyList<Rectangle>? cover = null)
    {
        var best = -1.0;
        var flat = true;
        foreach (var sc in new[] { 0.94, 1.0, 1.06 })
        {
            int bw = (int)(box.Width * sc), bh = (int)(box.Height * sc);
            var big = new Rectangle(box.X + box.Width / 2 - bw / 2 - m - all.X, box.Y + box.Height / 2 - bh / 2 - m - all.Y, bw + 2 * m, bh + 2 * m);
            big.Intersect(new Rectangle(0, 0, all.Width, all.Height));
            if (big.Width < 4 || big.Height < 4)
            {
                continue;
            }
            double kx = (double)w / bw, ky = (double)h / bh;
            int sw = Math.Max(w, (int)Math.Round(big.Width * kx)), sh = Math.Max(h, (int)Math.Round(big.Height * ky));
            using var part = grab.Clone(big, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            using var area = new Bitmap(sw, sh, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            using (var ga = Graphics.FromImage(area))
            {
                ga.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                ga.DrawImage(part, new Rectangle(0, 0, sw, sh));
            }
            var lum = new double[sw * sh];

            var hid = cover is { Count: > 0 } ? new bool[sw * sh] : null;
            for (var y = 0; y < sh; y++)
            {
                for (var x = 0; x < sw; x++)
                {
                    var c = area.GetPixel(x, y);
                    lum[y * sw + x] = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
                    if (hid is not null)
                    {
                        var p = new Point(big.X + (int)((x + 0.5) * big.Width / sw), big.Y + (int)((y + 0.5) * big.Height / sh));
                        hid[y * sw + x] = cover!.Any(k => k.Contains(p));
                    }
                }
            }
            foreach (var tpl in tpls)
            {
                for (var oy = 0; oy + h <= sh; oy++)
                {
                    for (var ox = 0; ox + w <= sw; ox++)
                    {
                        double sa = 0, sb = 0;
                        var n = 0;
                        for (var y = 0; y < h; y++)
                        {
                            for (var x = 0; x < w; x++)
                            {
                                if (hid is not null && hid[(oy + y) * sw + ox + x])
                                {
                                    continue;
                                }
                                sa += lum[(oy + y) * sw + ox + x];
                                sb += tpl[y * w + x];
                                n++;
                            }
                        }
                        if (n < w * h / 2)
                        {
                            continue;
                        }
                        sa /= n;
                        sb /= n;
                        double num = 0, da = 0, db = 0;
                        for (var y = 0; y < h; y++)
                        {
                            for (var x = 0; x < w; x++)
                            {
                                if (hid is not null && hid[(oy + y) * sw + ox + x])
                                {
                                    continue;
                                }
                                var u = lum[(oy + y) * sw + ox + x] - sa;
                                var v = tpl[y * w + x] - sb;
                                num += u * v;
                                da += u * u;
                                db += v * v;
                            }
                        }
                        if (da > 1e-3 * n)
                        {
                            flat = false;
                            best = Math.Max(best, num / (Math.Sqrt(da * db) + 1e-9));
                        }
                    }
                }
            }
        }
        return flat ? double.NaN : best;
    }

        static bool AsideRefund(Bitmap grab, Rectangle all, Rectangle box, int m, byte[][] tpls, double others, IReadOnlyList<Rectangle>? cover = null)
    {
        int x0 = box.X - all.X, y0 = box.Y - all.Y + (box.Height * 5 / 8), y1 = box.Bottom - all.Y;
        var sum = 0.0;
        for (var i = 0; i < 5; i++)
        {
            int n = 0, gold = 0;
            for (var y = Math.Max(0, y0); y < Math.Min(grab.Height, y1); y++)
            {
                for (var x = Math.Max(0, x0 + (box.Width * i / 5)); x < Math.Min(grab.Width, x0 + (box.Width * (i + 1) / 5)); x += 2)
                {
                    if (cover is not null && cover.Any(k => k.Contains(x, y))) { continue; }
                    var c = grab.GetPixel(x, y);
                    n++;
                    if (c.R > 140 && c.G > 100 && c.R > c.G && c.G > c.B + 20) { gold++; }
                }
            }
            if (n < 10 || gold < n * 0.3) { return false; }
            sum += (double)gold / n;
        }
        return sum / 5 >= 0.45 && AsideScore(grab, all, box, m, tpls, 96, 16, cover) is var fit && fit >= 0.75 && fit > others + 0.02;
    }

    int asideFullNo;

        void StepAsideFullGuess(double bag, double left, double gem)
    {
        var guess = asideOpen.Where(a => AsideSide.TryGetValue(a, out var sd) && sd == "full" && !AsideChecked(a)).ToList();
        var seen = bag >= 0.85 ? "the bag" : left >= 0.85 ? "a left window" : gem >= 0.85 ? "Gemcutting" : "";
        if (guess.Count == 0 || seen.Length == 0 || guess.Any(a => asideKeyAt.TryGetValue(a, out var at) && DateTime.UtcNow - at < TimeSpan.FromSeconds(1.2)))
        {
            asideFullNo = 0;
            return;
        }
        if (++asideFullNo < 2)
        {
            LookAsk(LookKind.Panels, "is it really open?", 250);
            return;
        }
        asideFullNo = 0;
        asideOpen.RemoveWhere(guess.Contains);
        asideByKey.RemoveWhere(guess.Contains);
        log.Write($"Step aside: the screen overrules the key: {string.Join(", ", guess)} isn't open, {seen} is on screen");
        StepAsideUpdate("the screen overrules the key");
    }

    void StepAsideKey(int vk)
    {
        if (!asideOn || !AsideGameFront())
        {
            return;
        }
        StepAsideKeysRead();
        if (questAny)
        {
            QuestLineAgain();
        }
        var mods = (RawKeys.IsDown(0x10) ? 1 : 0) | (RawKeys.IsDown(0x11) ? 2 : 0) | (RawKeys.IsDown(0x12) ? 4 : 0);
        bool Exact(string action) => asideKeys.TryGetValue(action, out var k) && k.Vk > 0 && k.Vk == vk && k.Mods == mods;
        bool Is(string action) => Exact(action) || (asideKeys.TryGetValue(action, out var k) && k.Vk > 0 && k.Vk == vk && (k.Mods & mods) == k.Mods
            && !asideKeys.Any(o => o.Key != action && o.Value.Vk == vk && o.Value.Mods == mods));

        if (asideChat)
        {
            if (vk is 13 or 0x1B)
            {

                asideChat = false;
                asideChatKey = vk == 13 ? "Enter" : "Esc";
                StepAsideCheckSoon(250);
            }
            return;
        }
        if (asideKeys.TryGetValue("chat", out var chatKey) && chatKey.Vk == vk)
        {
            asideChat = true;
            asideChatKey = (mods & 2) != 0 ? "Ctrl+Enter" : (mods & 1) != 0 ? "Shift+Enter" : "Enter";
            StepAsideCheckSoon(250);
            return;
        }
        SelfMapKey(vk);
        if (vk == 0x1B || Is("close_panels"))
        {
            asideKeySeq++;
            ArrowKey(vk);
            var skillsWere = LookSkillsNear();
            asideByKey.Clear();
            foreach (var a in AsideSide.Keys)
            {
                asideKeyAt[a] = DateTime.UtcNow;
            }
            if (asideOpen.Count > 0)
            {
                asideOpen.Clear();
                StepAsideUpdate("closed by " + (vk == 0x1B ? "Esc" : "the close key"));
            }
            StepAsideCheckSoon(700);
            if (skillsWere)
            {
                LookWant(LookKind.Scroll, 700);
            }
            return;
        }

        if (asideOpen.Contains("screen_gemcutting") && vk is (>= 0x30 and <= 0x5A) or 0x20 or 0x08)
        {
            return;
        }
        foreach (var action in AsideSide.Keys)
        {
            if (Is(action))
            {
                ArrowKey(vk);
            }
            if (Is(action) && action == "open_skill_panel")
            {

                asideKeySeq++;
                asideKeyAt[action] = DateTime.UtcNow;
                if (asideOpen.RemoveWhere(a => a != action && AsideSide.TryGetValue(a, out var sd) && sd == "left" && a != "screen_left_panel") > 0)
                {
                    StepAsideUpdate(action);
                }
                LookWant(LookKind.Scroll, 400);
                LookAsk(LookKind.Scroll, "key G check", 950, spare: true);
                return;
            }
            if (Is(action))
            {
                asideKeySeq++;
                if (!asideOpen.Remove(action))
                {

                    var side = AsideSide[action];
                    asideOpen.RemoveWhere(a => side == "full" || AsideSide[a] == side || AsideSide[a] == "full");
                    asideByKey.RemoveWhere(a => !asideOpen.Contains(a));
                    asideOpen.Add(action);
                    asideByKey.Add(action);
                }
                else
                {
                    asideByKey.Remove(action);
                }
                asideKeyAt[action] = DateTime.UtcNow;
                StepAsideUpdate(action);
                if (AsideChecked(action) || AsideSide[action] == "full")
                {

                    StepAsideCheckSoon(AsideSide[action] == "full" ? 1300 : 1000);
                }
                if (action == "open_passive_skills_panel")
                {
                    if (asideOpen.Contains(action))
                    {
                        LookWant(LookKind.Tree, 1300);
                    }
                    else
                    {
                        FmTreeHide();
                    }
                }
                return;
            }
        }

        if (vk is 0x57 or 0x41 or 0x53 or 0x44 or 0x51 or 0x45 or 0x52 or 0x54 or (>= 0x31 and <= 0x39) or 0x20 or 0x09
            or (>= 0x10 and <= 0x12) or (>= 0xA0 and <= 0xA5))
        {
            return;
        }
        if (vk is (>= 0x41 and <= 0x5A) or (>= 0x70 and <= 0x87) && vk is not (0x46 or 0x58 or 0x5A))
        {
            ArrowKey(vk);
        }
        StepAsideCheckSoon(900);
    }

        void StepAsideWalkLook()
    {
        if (!asideOn || asideOpen.Any(a => AsideSide.TryGetValue(a, out var side) && side == "full"))
        {
            return;
        }
        foreach (var (why, ms) in new[] { ("after the clicks stop (a Waypoint?)", 1200), ("after the clicks stop again (a Waypoint?)", 2800) })
        {
            var due = DateTime.UtcNow.AddMilliseconds(ms);
            var w = lookPending.FirstOrDefault(x => x.Why == why && x.Kinds == LookKind.Panels && x.Pay is null);
            if (w is not null)
            {
                w.Due = due;
            }
            else
            {
                LookAsk(LookKind.Panels, why, ms, spare: true);
            }
        }
        LookTimerSet();
    }

    void StepAsideCorner(Point p)
    {
        if (!asideOn || asideOpen.Count == 0 || !AsideGameRect(out var g))
        {
            return;
        }
        var panelW = (int)(g.Height * 0.62);
        var corner = Math.Max(24, g.Height / 20);
        var top = p.Y >= g.Top && p.Y <= g.Top + corner * 2;
        string? side = null;
        if (top && p.X >= g.Right - corner * 2 && p.X <= g.Right)
        {
            side = "right";
        }
        else if (top && p.X >= g.Left + panelW - corner * 2 && p.X <= g.Left + panelW + corner / 2)
        {
            side = "left";
        }
        if (side is null)
        {
            return;
        }
        asideByKey.RemoveWhere(a => AsideSide[a] == side);
        if (asideOpen.RemoveWhere(a => AsideSide[a] == side) > 0)
        {
            StepAsideUpdate("closed by its X");
        }
    }

        void StepAsideZone()
    {
        if (InvokeRequired)
        {
            BeginInvoke(StepAsideZone);
            return;
        }
        asideChat = false;
        asideByKey.Clear();
        if (asideOpen.Count > 0)
        {
            asideOpen.Clear();
            StepAsideUpdate("new zone");
        }
    }

    void StepAsideUpdate(string why)
    {

        if (asideOpen.Contains("open_passive_skills_panel") && asideOpen.Remove("open_skill_panel"))
        {
            asideByKey.Remove("open_skill_panel");
            log.Write("Skills window: closed, the passive tree is open on screen: the Skills panel goes down with the other overlays");
        }
        var hidden = new HashSet<OverlayForm>();
        var said = new List<string>();
        var haveGame = AsideGameRect(out var g);
        foreach (var (name, form) in AsideOverlays())
        {
            if (form.DrawnRect is { Width: > 0 } dr)
            {
                asideAt[form] = dr;
            }
            if (!asideAt.TryGetValue(form, out var at) || at.Width <= 0)
            {

                if (haveGame && asideOpen.Count > 0)
                {
                    hidden.Add(form);
                    said.Add(name + " spot not known yet, hidden");
                }
                continue;
            }
            var over = haveGame && asideOpen.Any(a => !(a == "screen_map" && form == cardOverlay) && AsideArea(AsideSide[a], g).IntersectsWith(at));
            if (over)
            {
                hidden.Add(form);
            }
            if (asideOpen.Count > 0)
            {
                said.Add(name + (over ? " overlaps, hidden" : " no overlap, kept"));
            }
        }

        if (haveGame)
        {
            GemOverlayPanels(g);
            GemOverlayRefit(g);
        }
        if (GemWindow().Length > 0)
        {
            if (cardOverlay is not null)
            {
                hidden.Add(cardOverlay);
            }
            if (sideOverlay is not null)
            {
                hidden.Add(sideOverlay);
            }
            said.Add("gem overlay up: card and plan hidden");
        }
        var card = cardOverlay is not null && hidden.Contains(cardOverlay);
        var plan = sideOverlay is not null && hidden.Contains(sideOverlay);
        var cr0 = cardOverlay is not null && asideAt.TryGetValue(cardOverlay, out var c0) ? c0 : Rectangle.Empty;
        asideCardAt = cr0;

        log.Write($"Step aside: {why}; open: {(asideOpen.Count == 0 ? "none" : string.Join(", ", asideOpen.Select(a => a.Replace("open_", "").Replace("_panel", "") + (asideByKey.Contains(a) ? " (key)" : ""))))}; {(said.Count == 0 ? "all shown" : string.Join(", ", said))}; game {g.Width}x{g.Height}, card at {asideCardAt.X},{asideCardAt.Y} {asideCardAt.Width}x{asideCardAt.Height}");
        asideHideCard = card;
        asideHidePlan = plan;
        asideHidden.Clear();
        asideHidden.UnionWith(hidden);

        cardOverlay?.PlaceNow();
        sideOverlay?.PlaceNow();
        badgeOverlay?.PlaceNow();
        gemOverlay?.PlaceNow();
        warnOverlay?.PlaceNow();
        raceOverlay?.PlaceNow();
        clockOverlay?.PlaceNow();
        Post(new { type = "g2aside", why, panels = asideOpen.ToArray(), card, plan });
    }

        static Rectangle AsideArea(string side, Rectangle g)
    {
        var w = Math.Min(g.Width, (int)(g.Height * 0.62));
        return side switch
        {
            "right" => new Rectangle(g.Right - w, g.Top, w, g.Height),
            "left" => new Rectangle(g.Left, g.Top, w, g.Height),

            "chat" => new Rectangle(g.Left, g.Top + (int)(0.355 * g.Height), Math.Min(g.Width, (int)(0.66 * g.Height)), (int)(0.425 * g.Height)),
            "center" => new Rectangle(g.Left + g.Width / 5, g.Top + g.Height / 8, g.Width * 3 / 5, g.Height * 3 / 4),

            "gems" => Rectangle.Intersect(g, new Rectangle(g.Left + g.Width / 2 - (int)(0.55 * g.Height), g.Top, (int)(1.25 * g.Height), g.Height)),
            "middle" => new Rectangle(g.Left + g.Width / 2 - (int)(0.44 * g.Height), g.Top, (int)(0.88 * g.Height), g.Height),
            _ => g,
        };
    }

    bool AsideGameRect(out Rectangle r)
    {
        r = Rectangle.Empty;
        var w = AsideForeground();
        if (w == IntPtr.Zero || FmWindowGame(w) != "poe2" || !AsideClientRect(w, out var c))
        {
            return false;
        }
        var at = new Point(0, 0);
        if (!AsideClientToScreen(w, ref at))
        {
            return false;
        }
        r = new Rectangle(at.X, at.Y, c.Width, c.Height);
        return r.Width > 0 && r.Height > 0;
    }

    [DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
    static extern IntPtr AsideForeground();

    [DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
    static extern short AsideKeyState(int vKey);

    [DllImport("user32.dll", EntryPoint = "GetClientRect")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool AsideClientRect(IntPtr window, out Rectangle rect);

    [DllImport("user32.dll", EntryPoint = "ClientToScreen")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool AsideClientToScreen(IntPtr window, ref Point point);
}

# Lab Mate and First Mate

This is the code for Lab Mate and First Mate, our Path of Exile tools.

We want you to be able to trust our tools, and now we can prove it. The apps are open source, so anyone can read the code and see what they do. They read the game's log file and its settings file, and Path of Building's build folder if you import a build. They don't press keys for you, read the game's memory or change game files. Each key press, click or wheel turn allows at most one look at the game window, and they never look without one.

Lab and zone layouts come from our server. The engine that makes them and the server itself stay closed, so they aren't in here.

## License

GNU GPL version 3, see LICENSE. NOTICE.md adds one extra permission, for linking with Microsoft WebView2 and .NET.

The names "First Mate" and "Lab Mate" and the logos aren't covered by the license, see TRADEMARKS.md. A changed copy needs its own name and logo.

## Our server

Only the official First Mate and Lab Mate builds from us may use our layout server. A copy you build yourself is an unofficial build and must not use it. Built from this code as it is, it doesn't ask our layout server for zones and never uses an official sign-in. It can still download the voice and speech tools and send problem reports, like our own builds. Accounts that use the server from anything else get blocked.

## Building

You need Windows and the .NET 10 SDK. Then run `dotnet build LabMate` or `dotnet build FirstMate`.

Game data and pictures from the game aren't included, so a build made from this code has no lab or zone layouts, no Path of Exile 2 guide steps and no icons. The Path of Exile 1 leveling route is included. First Mate's main page script (page/extra.js) isn't included yet either, because it's built with game data tables inside. We'll publish it once the data is split out.

## Other people's work

- The Path of Exile 1 leveling route started from exile-leveling (MIT license, see FirstMate/page/LICENSE-exile-leveling.txt).
- Fonts: Inter, Inter Tight and Geist Mono, under the SIL Open Font License (the license files sit next to each font).
- Packages: Microsoft WebView2 and Velopack.
- Path of Exile, its data and its art belong to Grinding Gear Games. We aren't connected to them.

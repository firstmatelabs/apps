# Lab Mate and First Mate

This is the code for Lab Mate and First Mate, our Path of Exile tools.

We want you to be able to trust our tools, and now we can prove it. The apps are open source, so anyone can read the code and see what they do. They don't press keys for you, read the game's memory or change game files.

What each one reads:

- Lab Mate reads the game's log file and its settings file. It looks at the game window only when you press the Fate Cards key or click its Fate Cards button, once for each press or click. While the Fate Cards frame is up, it checks whether the left mouse button is down, so it knows when you've picked a card and can take the frame away. A click never starts a look.
- First Mate reads the same two files. It also reads the builds you save in Path of Exile 2's own planner (the .build files in Documents\My Games\Path of Exile 2), a Path of Building code or pobb.in link if you paste one, and game items you copy. Each key press, mouse click or wheel turn allows at most one look at the game window, and it never looks without one.

Each app lists everything it does on its What It Does page.

Lab and zone layouts come from our server. The layout engine stays on our server, so it isn't in here.

## License

GNU GPL version 3, see LICENSE. NOTICE.md adds one extra permission, for linking with Microsoft WebView2 and .NET.

The names "First Mate" and "Lab Mate" and the logos aren't covered by the license, see TRADEMARKS.md. A changed copy needs its own name and logo.

## Our server

Only the official First Mate and Lab Mate builds from us may use our layout server. A copy you build yourself is an unofficial build and must not use it. Built from this code as it is, it asks our server for no layouts, lab files or updates, never uses an official sign-in, and sends us no problem reports, feedback or support chat. It keeps its data in its own folder and says "Unofficial Build" where a layout would be. The one thing it can still download from us is the voice and speech tools. Accounts that use the server from anything else get blocked.

## Building

You need Windows and the .NET 10 SDK. Then run `dotnet build LabMate` or `dotnet build FirstMate`.

Game data and pictures from the game aren't included, so a build made from this code has no lab or zone layouts, no Path of Exile 2 guide steps, passive names or boss tips, and no icons. Fate Cards needs the card pictures, so it reads no cards in a build made from this code. The Path of Exile 1 leveling route is included.

## Other people's work

- The Path of Exile 1 leveling route started from exile-leveling (MIT license, see FirstMate/page/LICENSE-exile-leveling.txt).
- Fonts: Inter, Inter Tight and Geist Mono, under the SIL Open Font License (the license files sit next to each font).
- Packages: Microsoft WebView2 and Velopack (MIT license).
- The voice and speech tools the apps can download: Piper, eSpeak NG, ONNX Runtime, whisper.cpp, OpenAI's Whisper model and Silero VAD. NOTICE.md lists them with their licenses.
- Path of Exile, its data and its art belong to Grinding Gear Games. We aren't connected to them.

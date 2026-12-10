# Copyright and extra permission

Copyright (c) 2026 First Mate Labs LLC

Lab Mate and First Mate are open source: you can share them and change them under the terms of the GNU General Public License, version 3, as published by the Free Software Foundation (see LICENSE).

They are distributed in the hope that they will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.

Every code file starts with two lines that say the same and point here.

## Extra permission (GPL section 7)

As a special exception, you may link this code with, and convey it together with, the Microsoft WebView2 SDK and runtime and the Microsoft .NET runtime, and with the game data files the apps download at run time, without those parts having to be covered by the GPL. You must still follow the GPL for this code itself.

## What the GPL does not cover

The GPL covers our code. These parts are not ours to license under it, or keep their own terms:

- Game data is not in this repository: no game data files, Path of Exile 2 routes or guide steps, boss tips, passive names, passive or atlas tree data, starter builds, or pictures from the game. Our own builds get them separately.
- Names and words from the game that appear in the code (areas, skills, items, quests). Path of Exile and its data belong to Grinding Gear Games.
- Our names and logos (see TRADEMARKS.md).
- The shutter sound, LabMate/wwwroot/art/shutter.wav, under CC0 (credit in CREDITS.txt next to it).
- The fonts in LabMate/wwwroot/fonts, under the SIL Open Font License (the license files sit next to them).
- The Path of Exile 1 leveling route in FirstMate/page/guide.js, made from exile-leveling, under the MIT license (FirstMate/page/LICENSE-exile-leveling.txt).

## Other people's software

The apps use the software below. None of it is our work, none of it is in this repository, and each part keeps its own license.

Packages the build fetches:

- Velopack, the installer and updater. MIT license. https://github.com/velopack/velopack
- Microsoft WebView2 SDK. Microsoft's own license. https://www.nuget.org/packages/Microsoft.Web.WebView2
- Microsoft .NET. MIT license. https://github.com/dotnet/runtime

The voice pack, which the apps download from labmate.gg when the voice is on:

- Piper (piper.exe, piper_phonemize.dll). MIT license. https://github.com/rhasspy/piper and https://github.com/rhasspy/piper-phonemize
- eSpeak NG (espeak-ng.dll and its data), the build that comes with Piper. GNU General Public License, version 3 or later. Source: https://github.com/rhasspy/espeak-ng and https://github.com/espeak-ng/espeak-ng. If you can't get the source from those links, write to hello@firstmatelabs.com and we'll send it.
- ONNX Runtime. MIT license. https://github.com/microsoft/onnxruntime
- libtashkeel. MIT license. https://github.com/mush42/libtashkeel
- The voice model en_US-libritts_r-medium, from Piper's voices (https://huggingface.co/rhasspy/piper-voices), trained on LibriTTS-R (CC BY 4.0).

The speech pack, which the apps download from labmate.gg the first time you use the microphone:

- whisper.cpp (whisper-cli.exe). MIT license. https://github.com/ggml-org/whisper.cpp
- The Whisper speech model, by OpenAI. MIT license. https://github.com/openai/whisper
- Silero VAD. MIT license. https://github.com/snakers4/silero-vad

The license list that goes with both downloads is at https://labmate.gg/download/beta/voice/LICENSE.txt

Some of the Path of Exile 2 item and gem facts our own builds use were gathered from poe2db (https://poe2db.tw). That data is not in this repository.

## Names and logos (GPL section 7(e))

The GPL gives no rights to our names or logos. See TRADEMARKS.md.

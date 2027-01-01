# JapaneseTaskText

English | [日本語](docs/README.ja.md)

An SPT server mod that adds Japanese translations for the quest texts
SPT 5.0 still ships in English: story chapter notes, side quest
descriptions, objectives and mail, and trader dialogue. An optional
client plugin shows the original English text while you hold Alt over
a Japanese text.

## Requirements

- SPT 5.0
- SeasonBackport and ManimalUntarControl are optional; their
  translations are included and simply don't apply without them

## Install

1. Close the game and stop the server
2. Download the zip from Releases
3. Extract it into your SPT folder (the one with `EscapeFromTarkov.exe`).
   The server part lands in `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\`,
   the Alt plugin in `BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`
4. Start the server. The log shows
   `[JapaneseTaskText] Japanese texts applied: ...`

If you don't want the Alt plugin, delete
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`.

## Features

- Translates the still-English quest texts into Japanese
  (about 2,500 texts, including the SeasonBackport additions)
- Also covers the SeasonBackport seasonal modifier names and
  descriptions, and the quests and modifiers added by
  ManimalUntarControl
- Quest titles stay in English, so you can search for them as-is
- Proper nouns (map names, trader names, bosses, factions) stay in English
- In equipment-specified objectives, the specified item names stay in
  the original wording
- Hold Alt while hovering a Japanese text to see the original English;
  release Alt to switch back. Counters like `0/10` are ignored when
  matching and stay visible
- Only applies when the game language is set to Japanese; with any
  other language selected, nothing changes
- No game or server files are modified; patches are overlaid in memory
  once at server start, with nothing running per raid or per frame
- No translation API at runtime: no key, no cost, no network

## Notes

- Task item names follow the official Japanese locale style
  (e.g. SAS disk → SASディスク)
- One dialogue patch entry matches nothing in the current server data
  and is skipped with a warning in the log; this is harmless

## Uninstall

Delete `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\` and
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`.

## Building from source

- Requires the .NET SDK
- Server: `dotnet build server/JapaneseTaskText/JapaneseTaskText.csproj -c Release`
- Client: run `client\JapaneseTaskTextOriginal\build.bat`; it builds
  against your SPT folder (`C:\Games\SPT` by default) and copies the
  plugin into `BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`

## Credits

- Includes translations for SeasonBackport by the SPT team
  (CC BY-NC-SA 4.0): https://github.com/SP-Tushonka/SeasonBackport
- Includes translations for ManimalUntarControl by danauraborealis
  (MIT): https://github.com/danauraborealis/ManimalUntarControl
- Based on the official SPT server-mod examples and the SPT 5.0
  porting notes. The translations are original work made for this
  mod; no other mod's code is included.

## AI disclosure

This mod, including its code, translation and this README, was made
with the help of AI (Muse by Meta), and checked in game by the author.

## License

MIT License. See [LICENSE](LICENSE).

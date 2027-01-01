# JapaneseTaskText

English | [日本語](docs/README.ja.md)

SPT 5.0 still ships many quest texts in English, even with the game set
to Japanese. This server mod translates them: story chapter notes, side
quest descriptions, objectives and mail, and trader dialogue. An optional
client plugin shows the original English while you hold Alt over a
Japanese text.

## Requirements

- SPT 5.0, with the game language set to Japanese
- Optional: SeasonBackport and ManimalUntarControl. Their translations
  are included and simply don't apply without them

## Install

1. Close the game and stop the server
2. Download the zip from Releases
3. Extract it into your SPT folder (the one with `EscapeFromTarkov.exe`).
   The server part lands in `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\`,
   the Alt plugin in `BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`
4. Start the server. The log shows
   `[JapaneseTaskText] Japanese texts applied: ...`

To update, do the same and overwrite the existing files.

If you don't want the Alt plugin, delete
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`.

## Features

### Translation

- About 2,500 quest texts, including the ones SeasonBackport adds or
  changes
- SeasonBackport's seasonal modifier names and descriptions
- The quests and modifiers added by ManimalUntarControl
- Quest titles stay in English, so you can search for them as-is
- Proper nouns (map names, trader names, bosses, factions) stay in English
- When an objective asks for specific gear, the item names stay in the
  original wording

### Alt plugin

- Hold Alt while hovering a Japanese text to see the original English;
  release Alt to switch back
- Counters like `0/10` stay visible

### How it runs

- Only affects the Japanese game language; with any other language
  selected, nothing changes
- No game or server files are modified. The texts are overlaid in memory
  once at server start, with nothing running per raid or per frame
- No translation API at runtime: no key, no cost, no network

## Notes

- Task item names follow the official Japanese locale style
  (e.g. SAS disk → SASディスク)
- One dialogue entry matches nothing in the current server data and is
  skipped with a warning in the log; this is harmless
- To turn the translation off without uninstalling, set `Enabled` to
  `false` in `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\config.json`
  and restart the server

## Uninstall

Delete `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\` and
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`.

## Building from source

- Requires the .NET 10 SDK
- Server: `dotnet build server/JapaneseTaskText/JapaneseTaskText.csproj -c Release`
- Client: run `client\JapaneseTaskTextOriginal\build.bat`. It builds
  against your SPT folder and copies the plugin into
  `BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`. The folder is
  `C:\Games\SPT` by default; edit the `SPT` line in the file if yours
  is elsewhere

## Credits

- Includes translations for SeasonBackport by the SPT team
  (CC BY-NC-SA 4.0): https://github.com/SP-Tushonka/SeasonBackport
- Includes translations for ManimalUntarControl by danauraborealis
  (MIT): https://github.com/danauraborealis/ManimalUntarControl
- Based on the official SPT server-mod examples and the SPT 5.0
  porting notes. The translations are original work made for this
  mod; no other mod's code is included

See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for the license
notices.

## AI disclosure

This mod, including its code, translation and this README, was made
with the help of AI (Muse by Meta and Claude by Anthropic), and checked
in game by the author.

## License

MIT License. See [LICENSE](LICENSE).

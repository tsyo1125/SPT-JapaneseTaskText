# JapaneseTaskText

English | [日本語](docs/README.ja.md)

SPT 5.0 still ships many quest texts in English, even with the game set
to Japanese. This server mod translates them: story chapter notes, side
quest descriptions, objectives and mail, and trader dialogue. An optional
client plugin shows the original English while you hold Alt over a
Japanese text.

## Requirements

- SPT 5.0.1, with the game language set to Japanese
- Optional: SeasonBackport and ManimalUntarControl. Their translations
  are included and simply don't apply without them

## Install

1. Close the game and stop the server
2. Download the zip from Releases
3. Extract it into your SPT folder (the one with `EscapeFromTarkov.exe`).
   The server part lands in `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\`,
   the Alt plugin in `BepInEx\plugins\tsyo-JapaneseTaskText\`
4. Start the server. The log shows
   `[JapaneseTaskText] Japanese texts applied: ...`

To update, do the same and overwrite the existing files. **When updating
from 1.0.0, also delete the old plugin folder**
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`; the plugin has moved.

If you don't want the Alt plugin, delete
`BepInEx\plugins\tsyo-JapaneseTaskText\`.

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
- The English texts are not included in the download. At each start, the
  server mod reads them from your own SPT data and saves the pairs to
  `originals.json` in its own folder, where the plugin picks them up. The
  server therefore has to be in the same SPT folder as the game

### How it runs

- Only affects the Japanese game language; with any other language
  selected, nothing changes
- No game or server files are modified. The texts are overlaid in memory
  once at server start, with nothing running per raid or per frame
- No translation API at runtime: no key, no cost, no network

## Notes

- Task item names follow the official Japanese locale style
  (e.g. SAS disk → SASディスク)
- Entries that match nothing in the server data are skipped with a warning
  in the log: one dialogue entry normally, more without SeasonBackport.
  This is harmless
- To turn the translation off without uninstalling, set `Enabled` to
  `false` in `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\config.json`
  and restart the server

## VirusTotal

- v1.1.0 `JapaneseTaskText.dll`: [0 detections out of 70](https://www.virustotal.com/gui/file/dc3eceb1a3ff285c1178e6136acfe31608b0393410a028ad657f7d6c4d281552) (scanned 2027-01-01)
- v1.1.0 `JapaneseTaskTextOriginal.dll`: [0 detections out of 70](https://www.virustotal.com/gui/file/d416299d5ec190d58e572f463b0dcec73853683c729c5ab62b088eef43289867) (scanned 2027-01-01)

## Uninstall

Delete `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\` and
`BepInEx\plugins\tsyo-JapaneseTaskText\`.

## Building from source

- Requires the .NET 10 SDK
- Server: `dotnet build server/JapaneseTaskText/JapaneseTaskText.csproj -c Release`
- Client: run `client\JapaneseTaskTextOriginal\build.bat`. It builds
  against your SPT folder and copies the plugin into
  `BepInEx\plugins\tsyo-JapaneseTaskText\`. The folder is
  `C:\Games\SPT` by default; edit the `SPT` line in the file if yours
  is elsewhere

## Credits

- Includes translations for SeasonBackport by the SPT team
  (CC BY-NC-SA 4.0): https://github.com/SP-Tushonka/SeasonBackport
- Includes translations for ManimalUntarControl by danauraborealis
  (MIT): https://github.com/danauraborealis/ManimalUntarControl
- Based on the official SPT server-mod examples and the SPT 5.0
  porting notes. The translations were made for this mod; no other
  mod's code is included

See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for the license
notices.

## AI disclosure

This mod, including its code, translation and this README, was made
with the help of AI (Muse by Meta and Claude by Anthropic), and checked
in game by the author.

## License

- Code: MIT License. See [LICENSE](LICENSE)
- SeasonBackport translations (the `seasonbackport` folder):
  [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)
- Other translations: see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)

# JapaneseTaskText

[English](../README.md) | 日本語

SPT 5.0 では、ゲームを日本語にしていても多くのタスク文が英語のまま
残っています。このサーバーMODは、ストーリーチャプターの手記、
サイドタスクの説明・目標・メール、トレーダー会話を日本語化します。
日本語文にカーソルを合わせて Alt を押している間だけ原文（英語）を
表示する、クライアントプラグインも同梱しています（任意）。

## 必要なもの

- SPT 5.0.1（ゲーム言語は日本語に設定）
- 任意: SeasonBackport、ManimalUntarControl。この2つの翻訳も
  同梱していて、入れていない環境では適用されないだけです

## 導入

1. ゲームを閉じてサーバーを止める
2. Releases から zip をダウンロードする
3. SPT フォルダ（`EscapeFromTarkov.exe` のある場所）に解凍する。
   サーバー側は `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\`、
   Alt プラグインは `BepInEx\plugins\tsyo-JapaneseTaskText\`
   に入ります
4. サーバーを起動する。ログに
   `[JapaneseTaskText] Japanese texts applied: ...` と出ます

更新するときも同じ手順で、既存のファイルに上書きしてください。
**1.0.0 から更新するときは、古いプラグインのフォルダ**
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\` **も消してください。**
プラグインの場所が変わりました。

Alt プラグインが不要な場合は
`BepInEx\plugins\tsyo-JapaneseTaskText\` を消してください。

## 機能

### 翻訳

- タスク文 約2,500件（SeasonBackport が追加・変更する分を含む）
- SeasonBackport のシーズンモディファイアの名前と説明
- ManimalUntarControl が追加するタスクとモディファイア
- タスクのタイトルは英語のまま（英語で調べられるように）
- 固有名詞（マップ名、トレーダー名、ボス名、勢力名）は英語のまま
- 装備を指定する目標文では、指定アイテム名だけ原文のまま

### Alt プラグイン

- 日本語文にカーソルを合わせて Alt を押している間、原文（英語）を
  表示します。離すと日本語に戻ります
- `0/10` のようなカウンターは表示されたままです
- 英語の原文は配布物に入っていません。サーバーMODが起動のたびに
  あなたの SPT のデータから読み取り、訳文との対応表を自分のフォルダの
  `originals.json` に保存し、プラグインがそれを読みます。そのため、
  サーバーはゲームと同じ SPT フォルダにある必要があります

### 動作

- ゲーム言語が日本語のときだけ効きます。他の言語では何も変わりません
- ゲームやサーバーのファイルは変更しません。サーバー起動時に一度だけ
  メモリ上で訳文を上書きし、レイド中やフレームごとの処理はありません
- 実行時に翻訳APIは呼びません（キー不要・課金なし・通信なし）

## 注意

- タスクアイテム名は公式の日本語ロケールの方式に合わせています
  （例: SAS disk → SASディスク）
- サーバーのデータに当たらない訳は、警告ログを出してスキップされます。
  通常は会話1件で、SeasonBackport がない環境では増えます。無害です
- アンインストールせずに翻訳を止めるには、
  `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\config.json` の
  `Enabled` を `false` にしてサーバーを再起動してください

## VirusTotal

- v1.1.0 `JapaneseTaskText.dll`: [70製品中、検出0件](https://www.virustotal.com/gui/file/dc3eceb1a3ff285c1178e6136acfe31608b0393410a028ad657f7d6c4d281552)（2027-01-01にスキャン）
- v1.1.0 `JapaneseTaskTextOriginal.dll`: [70製品中、検出0件](https://www.virustotal.com/gui/file/d416299d5ec190d58e572f463b0dcec73853683c729c5ab62b088eef43289867)（2027-01-01にスキャン）

## アンインストール

`SPT_Runtime\user\mods\tsyo-JapaneseTaskText\` と
`BepInEx\plugins\tsyo-JapaneseTaskText\` を消してください。

## ソースからビルド

- .NET 10 SDK が必要です
- サーバー: `dotnet build server/JapaneseTaskText/JapaneseTaskText.csproj -c Release`
- クライアント: `client\JapaneseTaskTextOriginal\build.bat` を実行します。
  SPT フォルダを参照してビルドし、プラグインを
  `BepInEx\plugins\tsyo-JapaneseTaskText\` にコピーします。
  SPT フォルダの既定は `C:\Games\SPT` です。違う場所にある場合は、
  ファイル内の `SPT` の行を書き換えてください

## クレジット

- SeasonBackport（SPT 開発チーム、CC BY-NC-SA 4.0）向けの翻訳を
  含みます: https://github.com/SP-Tushonka/SeasonBackport
- ManimalUntarControl（danauraborealis、MIT）向けの翻訳を含みます:
  https://github.com/danauraborealis/ManimalUntarControl
- 公式の SPT サーバーMOD例と SPT 5.0 移植メモを基にしています。
  翻訳はこのMODのために作ったもので、他のMODのコードは含みません

ライセンス表記は
[THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md) にあります。

## AI開示

コード、翻訳、README は AI（Meta の Muse と Anthropic の Claude）の
助けを借りて作成し、作者が実機で確認しています。

## ライセンス

- コード: MIT License（[LICENSE](../LICENSE)）
- SeasonBackport 分の翻訳（`seasonbackport` フォルダ）:
  [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.ja)
- その他の翻訳: [THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md) を参照

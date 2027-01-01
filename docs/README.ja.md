# JapaneseTaskText

[English](../README.md) | 日本語

SPT 5.0 で英語のまま残っているタスク文（ストーリーチャプターの手記、
サイドタスクの説明・目標・メール、トレーダー会話）を日本語化する
サーバーMODです。日本語文にカーソルを合わせて Alt を押す間だけ
原文（英語）を表示するクライアントプラグインも同梱しています。

## 必要なもの

- SPT 5.0
- SeasonBackport と ManimalUntarControl は任意です。その分の翻訳も
  同梱していて、無い環境では単に当たりません

## 導入

1. ゲームを閉じてサーバーを止める
2. Releases から zip をダウンロード
3. SPT フォルダ（EscapeFromTarkov.exe のある場所）に解凍する。
   サーバー側は `SPT_Runtime\user\mods\tsyo-JapaneseTaskText\`、
   Alt プラグインは `BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\`
   に入ります
4. サーバーを起動すると、ログに
   `[JapaneseTaskText] Japanese texts applied: ...` と出ます

Alt プラグインが不要な場合は
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\` を消してください。

## 機能

- 英語のままのタスク文を日本語化（SeasonBackport 分含め約2,500件）
- SeasonBackport のシーズンモディファイア名・説明と、
  ManimalUntarControl が追加するタスク・モディファイアも日本語化
- タスクのタイトルは英語のまま（英語で調べられるように）
- 固有名詞（マップ名、トレーダー名、ボス名、勢力名）は英語のまま
- 装備指定の目標文は、指定アイテム名だけ原文のまま
- 日本語文にカーソルを合わせて Alt を押す間、原文表示。
  カウンター（0/10 等）は無視して照合し、表示にも残ります
- ゲーム言語を日本語に設定したときだけ効きます。他の言語では
  何も変わりません
- ゲームやサーバーのファイルは変更しません。起動時に一度だけ
  メモリ上のテキスト表に上書きし、レイド中・フレームごとの
  処理はありません
- 実行時に翻訳APIは呼びません（キー不要・課金なし・通信なし）

## 注意

- タスクアイテム名は公式ロケール方式です（SAS disk → SASディスク）
- 会話パッチ1件が現在のサーバーデータに当たらず、警告ログを出して
  スキップされます。無害です

## アンインストール

`SPT_Runtime\user\mods\tsyo-JapaneseTaskText\` と
`BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\` を消してください。

## ソースからビルド

- .NET SDK が必要です
- サーバー: `dotnet build server/JapaneseTaskText/JapaneseTaskText.csproj -c Release`
- クライアント: `client\JapaneseTaskTextOriginal\build.bat` を実行
  （既定では `C:\Games\SPT` に対してビルドし、プラグインを
  `BepInEx\plugins\tsyo-JapaneseTaskTextOriginal\` にコピーします）

## クレジット

- SeasonBackport（SPT 開発、CC BY-NC-SA 4.0）向けの翻訳を含みます:
  https://github.com/SP-Tushonka/SeasonBackport
- ManimalUntarControl（danauraborealis、MIT）向けの翻訳を含みます:
  https://github.com/danauraborealis/ManimalUntarControl
- 公式 SPT サーバーMOD例と SPT 5.0 移植メモを基にしています。
  翻訳はこのMODのために作ったもので、他のMODのコードは含みません。

## AI開示

コード、翻訳、README は AI（Muse by Meta）の助けを借りて作成し、
作者が実機で確認しています。

## ライセンス

MIT License。[LICENSE](../LICENSE) を参照してください。

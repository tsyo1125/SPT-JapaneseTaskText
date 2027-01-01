using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace JapaneseTaskText;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.tsyo.japanesetasktext";
    public string Name { get; init; } = "JapaneseTaskText";
    public string Author { get; init; } = "tsyo";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.1");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;
}

internal static class Locales
{
    public const string Source = "en";
    public const string Target = "jp";
}

public sealed class JapaneseTaskTextConfig
{
    public bool Enabled { get; set; } = true;
}

/// <summary>
/// SPT 5.0 で英語のまま残っているタスク文、会話、関連するグローバル文字列の日本語訳。
///
/// キーと訳文だけのパッチファイル3つ（global-ja.json、quests-ja.json、
/// dialogue-ja.json）をサーバー起動時に一度だけ読み、メモリ上で上書きする。
/// グローバルロケールは遅延トランスフォーマーで当てる。レイド中やフレーム
/// ごとの処理はなく、ゲームやサーバーのファイルは変更しない。翻訳は同梱の
/// データで、実行時の翻訳APIや通信は使わない。
///
/// 公式のサーバーMOD例と SPT 5.0 移植メモ（Quest text）を基にしている。
/// 平坦なパッチファイル、遅延トランスフォーマー、所有キーだけに書く形は
/// 他のロケールパッチャーと同じだが、コードは写していない。
/// </summary>
[Injectable(TypePriority = OnLoadOrder.PostLoad + 1000)]
public class JapaneseTaskText(
    ISptLogger<JapaneseTaskText> logger,
    TemplateTable templateTable,
    LocaleTable localeTable,
    ModHelper modHelper) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            Run();
        }
        catch (Exception ex)
        {
            // 翻訳の失敗でサーバーを止めない。
            logger.Error($"[JapaneseTaskText] Failed, quest text left unchanged: {ex.Message}");
        }

        return Task.CompletedTask;
    }

    private void Run()
    {
        var folder = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var config = Json.Load<JapaneseTaskTextConfig>(Path.Combine(folder, "config.json"))
                     ?? new JapaneseTaskTextConfig();

        if (!config.Enabled)
        {
            logger.Info("[JapaneseTaskText] Disabled in config.json, doing nothing.");
            return;
        }

        // 壊れたパッチで途中まで訳された状態にならないよう、先に全部読む。
        var globalPatch = TextOverlay.LoadMergedPatch(folder, "global-ja.json");
        var questPatch = TextOverlay.LoadMergedPatch(folder, "quests-ja.json");
        var dialoguePatch = ToMongoIdPatch(TextOverlay.LoadMergedPatch(folder, "dialogue-ja.json"));

        var questApplied = 0;
        foreach (var quest in templateTable.Quests.Values)
        {
            questApplied += TextOverlay.OverlayOwned(quest.Localization, questPatch);
        }

        var dialogueApplied = 0;
        foreach (var element in templateTable.Dialogue.Elements)
        {
            dialogueApplied += TextOverlay.OverlayOwned(element.LocalizationDictionary, dialoguePatch);
        }

        RegisterGlobalPatch(globalPatch);

        logger.Success(
            $"[JapaneseTaskText] Japanese texts applied: {questApplied} quest, "
            + $"{dialogueApplied} dialogue, {globalPatch.Count} global.");
        WarnWhenIncomplete("quest", questApplied, questPatch.Count);
        WarnWhenIncomplete("dialogue", dialogueApplied, dialoguePatch.Count);
    }

    /// <summary>
    /// グローバルロケールは遅延読み込みなので、SPTが実際に読む時点と、
    /// その後の再読み込みのたびにトランスフォーマーで当てる。
    /// </summary>
    private void RegisterGlobalPatch(IReadOnlyDictionary<string, string> patch)
    {
        if (patch.Count == 0
            || !localeTable.Global.TryGetValue(Locales.Target, out var lazyLocale))
        {
            return;
        }

        lazyLocale.AddTransformer(texts =>
        {
            if (texts is not null)
            {
                foreach (var (key, text) in patch)
                {
                    texts[key] = text;
                }
            }

            return texts;
        });
    }

    private void WarnWhenIncomplete(string source, int applied, int expected)
    {
        if (applied < expected)
        {
            logger.Warning(
                $"[JapaneseTaskText] {expected - applied} {source} patch entr(ies) "
                + "matched nothing in the current server data and were skipped.");
        }
    }

    private static Dictionary<MongoId, string> ToMongoIdPatch(Dictionary<string, string> patch)
    {
        var result = new Dictionary<MongoId, string>(patch.Count);
        foreach (var (key, text) in patch)
        {
            result[new MongoId(key)] = text;
        }

        return result;
    }
}

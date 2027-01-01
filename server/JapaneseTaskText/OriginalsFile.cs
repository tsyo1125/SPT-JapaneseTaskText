using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using Path = System.IO.Path;

namespace JapaneseTaskText;

/// <summary>
/// Altプラグイン用の対応表（訳文 -> 英語原文）を作る。
///
/// ゲームの文章を配布物に入れないため、表は同梱せず、利用者のPCにある
/// サーバーのデータから起動のたびに作る。書き込むのはこのMODのフォルダの
/// originals.json だけで、内容が前回と同じなら書き直さない。
/// 他のMODが文章を足し終えてから読むよう、最後に実行する。
/// </summary>
[Injectable(TypePriority = int.MaxValue)]
public partial class OriginalsFile(
    ISptLogger<OriginalsFile> logger,
    TemplateTable templateTable,
    LocaleService localeService,
    ModHelper modHelper) : IOnLoad
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true,
    };

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            Run();
        }
        catch (Exception ex)
        {
            // 対応表が作れなくても、翻訳とサーバーの動作には影響させない。
            logger.Warning($"[JapaneseTaskText] Could not write originals.json, the Alt plugin may not work: {ex.Message}");
        }

        return Task.CompletedTask;
    }

    private void Run()
    {
        var folder = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var config = Json.Load<JapaneseTaskTextConfig>(Path.Combine(folder, "config.json"));
        if (config is { Enabled: false })
        {
            return;
        }

        var originals = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var globalKeys = new HashSet<string>(TextOverlay.LoadMergedPatch(folder, "global-ja.json").Keys);

        foreach (var quest in templateTable.Quests.Values)
        {
            AddTable(originals, quest.Localization);
            AddGlobalKeys(globalKeys, quest);
        }

        foreach (var element in templateTable.Dialogue.Elements)
        {
            AddTable(originals, element.LocalizationDictionary);
        }

        var english = localeService.GetLocaleDb(Locales.Source);
        var japanese = localeService.GetLocaleDb(Locales.Target);
        foreach (var key in globalKeys)
        {
            if (english.TryGetValue(key, out var source) && japanese.TryGetValue(key, out var target))
            {
                Add(originals, source, target);
            }
        }

        var path = Path.Combine(folder, "originals.json");
        var json = JsonSerializer.Serialize(originals, Options);
        if (!File.Exists(path) || File.ReadAllText(path) != json)
        {
            // 書き込み中に止まっても壊れた表が残らないよう、別名で書いてから置き換える。
            var temporary = path + ".tmp";
            File.WriteAllText(temporary, json);
            File.Move(temporary, path, overwrite: true);
        }

        logger.Info($"[JapaneseTaskText] {originals.Count} original texts ready for the Alt plugin.");
    }

    private static void AddTable<TKey>(
        IDictionary<string, string> originals,
        IDictionary<string, Dictionary<TKey, string>>? languages)
        where TKey : notnull
    {
        if (languages is null
            || !languages.TryGetValue(Locales.Source, out var english)
            || !languages.TryGetValue(Locales.Target, out var japanese))
        {
            return;
        }

        foreach (var (key, target) in japanese)
        {
            if (english.TryGetValue(key, out var source))
            {
                Add(originals, source, target);
            }
        }
    }

    // 同じ訳文に原文が複数あるときは、先に見つかったものを使う。
    private static void Add(IDictionary<string, string> originals, string? source, string? target)
    {
        if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(target) || !JapaneseRegex().IsMatch(target))
        {
            return;
        }

        var key = Normalize(target);
        if (key != Normalize(source))
        {
            originals.TryAdd(key, source);
        }
    }

    // タスクが参照するグローバルロケールのキーを集める。
    private static void AddGlobalKeys(HashSet<string> keys, Quest quest)
    {
        void Reference(string? key)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                keys.Add(key);
            }
        }

        Reference($"{quest.Id} name");
        Reference($"{quest.Id} description");
        Reference(quest.Name);
        Reference(quest.Description);
        Reference(quest.Note);
        Reference(quest.StartedMessageText);
        Reference(quest.SuccessMessageText);
        Reference(quest.FailMessageText);
        Reference(quest.DeclinePlayerMessage);
        Reference(quest.CompletePlayerMessage);
        Reference(quest.ChangeQuestMessageText);
        Reference(quest.AcceptPlayerMessage);

        if (quest.Notes is not null)
        {
            foreach (var note in quest.Notes.Values)
            {
                Reference(note?.ToString());
            }
        }

        if (quest.Conditions is not { } conditions)
        {
            return;
        }

        foreach (var list in new[]
                 {
                     conditions.Started,
                     conditions.AvailableForStart,
                     conditions.AvailableForFinish,
                     conditions.Success,
                     conditions.Fail,
                     conditions.AutoStart,
                 })
        {
            foreach (var condition in list ?? [])
            {
                Reference(condition.Id.ToString());
                Reference(condition.QuestNoteId?.ToString());
                foreach (var counter in condition.Counter?.Conditions ?? [])
                {
                    Reference(counter.Id?.ToString());
                }
            }
        }
    }

    // クライアントの Plugin.cs の Normalize と同じ規則にすること。
    private static string Normalize(string text)
    {
        return SpaceRegex().Replace(TagRegex().Replace(text, ""), " ").Trim();
    }

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex TagRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex SpaceRegex();

    [GeneratedRegex("[ぁ-んァ-ヶ一-鿿]")]
    private static partial Regex JapaneseRegex();
}

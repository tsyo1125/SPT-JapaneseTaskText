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
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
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
/// Japanese texts for quest, dialogue and quest-related global strings
/// that SPT 5.0 still ships in English.
///
/// The mechanism is deliberately boring: three flat key-to-text patch
/// files (global-ja.json, quests-ja.json, dialogue-ja.json) are read
/// once at server start and overlaid in memory. The global locale is
/// patched through a lazy transformer, so it is not even loaded until
/// the game asks for it. Nothing runs per raid, per frame or per
/// request, and no game or server file is modified. Translation is
/// packaged data, never a runtime API call: no key, no cost, no
/// network, deterministic output.
///
/// Based on the official SPT server-mod examples and the SPT 5.0
/// porting notes on quest text. The shape of the overlay (flat patch
/// files, lazy transformer, owned-key writes) follows the same
/// approach as other locale patchers; no other mod's code is copied.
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
            // Never take the server down over a translation patch.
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

        // Read everything first, so a broken patch file never leaves a
        // half-translated database behind.
        var globalPatch = LoadMergedPatch(folder, "global-ja.json");
        var questPatch = LoadMergedPatch(folder, "quests-ja.json");
        var dialoguePatch = ToMongoIdPatch(LoadMergedPatch(folder, "dialogue-ja.json"));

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
    /// The global locale is lazy-loaded; a transformer patches it at the
    /// moment SPT actually reads it, and on every later reload.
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

    // Vanilla first, then the SeasonBackport layer: later layers win
    // on the same key.
    private static Dictionary<string, string> LoadMergedPatch(string folder, string fileName)
    {
        var patch = TextOverlay.LoadPatch(folder, fileName);
        foreach (var layer in new[] { "seasonbackport", "manimaluntarcontrol" })
        {
            foreach (var (key, text) in TextOverlay.LoadPatch(Path.Combine(folder, layer), fileName))
            {
                patch[key] = text;
            }
        }

        return patch;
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

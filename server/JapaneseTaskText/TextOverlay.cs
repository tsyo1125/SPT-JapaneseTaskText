using System.Text.Json;

namespace JapaneseTaskText;

/// <summary>
/// Flat key-to-text patch files, overlaid onto the in-memory text tables.
/// This is the whole runtime cost of the mod: one pass over the patch at
/// server start, nothing afterwards.
/// </summary>
public static class TextOverlay
{
    /// <summary>
    /// A missing file is an empty patch. A present but broken file throws,
    /// and the caller reads all patches before applying any of them.
    /// </summary>
    public static Dictionary<string, string> LoadPatch(string folder, string fileName)
    {
        var path = Path.Combine(folder, fileName);
        if (!File.Exists(path))
        {
            return [];
        }

        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream)
               ?? throw new InvalidDataException($"Patch file is empty: {path}");
    }

    /// <summary>
    /// Writes the Japanese table of one language-keyed localization block
    /// (a quest, a dialogue element). Only keys the block already owns in
    /// English or Japanese are written, so a block never receives foreign
    /// text, and the Japanese table is created only when something lands.
    /// Returns how many patch entries were applied.
    /// </summary>
    public static int OverlayOwned<TKey>(
        IDictionary<string, Dictionary<TKey, string>>? languages,
        IReadOnlyDictionary<TKey, string> patch)
        where TKey : notnull
    {
        if (languages is null || patch.Count == 0)
        {
            return 0;
        }

        languages.TryGetValue(Locales.Target, out var target);
        var owned = new HashSet<TKey>();
        if (target is not null)
        {
            owned.UnionWith(target.Keys);
        }

        if (languages.TryGetValue(Locales.Source, out var source))
        {
            owned.UnionWith(source.Keys);
        }

        var applied = 0;
        foreach (var key in owned)
        {
            if (!patch.TryGetValue(key, out var text))
            {
                continue;
            }

            target ??= languages[Locales.Target] = [];
            target[key] = text;
            applied++;
        }

        return applied;
    }
}

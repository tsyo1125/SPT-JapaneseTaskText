using System.Text.Json;

namespace JapaneseTaskText;

/// <summary>
/// キーと訳文だけのパッチファイルを読み、メモリ上の文章の表に上書きする。
/// </summary>
public static class TextOverlay
{
    /// <summary>
    /// ファイルがなければ空のパッチとして扱う。あるのに壊れていれば例外を
    /// 投げるので、呼び出し側は全部読んでから適用する。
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

    // バニラ、SeasonBackport、ManimalUntarControl の順に重ね、同じキーは後のものを使う。
    public static Dictionary<string, string> LoadMergedPatch(string folder, string fileName)
    {
        var patch = LoadPatch(folder, fileName);
        foreach (var layer in new[] { "seasonbackport", "manimaluntarcontrol" })
        {
            foreach (var (key, text) in LoadPatch(Path.Combine(folder, layer), fileName))
            {
                patch[key] = text;
            }
        }

        return patch;
    }

    /// <summary>
    /// タスクや会話1つ分の日本語の表に書き込む。英語か日本語の表に元から
    /// あるキーだけを書き、日本語の表は書くものがあるときだけ作る。
    /// 適用した件数を返す。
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

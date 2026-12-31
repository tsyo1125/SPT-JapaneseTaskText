using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace JapaneseTaskTextOriginal;

// 目標・説明などの日本語文にカーソルを合わせて Alt を押している間、
// その文だけ原文（英語）に差し替える。Alt を離すと戻る。
// 対応表は originals.json（訳文 -> 原文）。公式訳済みの文も含む。
[BepInPlugin("com.tsyo.japanesetasktext.original", "tsyo-JapaneseTaskTextOriginal", "1.0.0")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger;
    internal static Dictionary<string, string> Originals = new();

    public override void Load()
    {
        Logger = base.Log;
        var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var path = Path.Combine(dir ?? ".", "originals.json");
        try
        {
            var json = File.ReadAllText(path);
            Originals = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                        ?? new Dictionary<string, string>();
            Logger.LogInfo($"[JapaneseTaskTextOriginal] {Originals.Count} original text(s) loaded.");
        }
        catch (Exception ex)
        {
            Logger.LogError($"[JapaneseTaskTextOriginal] failed to load originals.json: {ex.Message}");
        }
        AddComponent<Watcher>();
    }
}

public class Watcher : MonoBehaviour
{
    private TextMeshProUGUI _swapped;
    private string _displayed;

    void Update()
    {
        var alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
        if (!alt)
        {
            Restore();
            return;
        }
        var hovered = HoveredText();
        if (hovered == null || hovered == _swapped)
        {
            if (hovered == null) Restore();
            return;
        }
        Restore();
        var resolved = Resolve(hovered.text);
        if (resolved == null)
            return;
        _swapped = hovered;
        _displayed = hovered.text;
        hovered.text = resolved;
    }

    private void Restore()
    {
        if (_swapped != null)
        {
            _swapped.text = _displayed;
            _swapped = null;
            _displayed = null;
        }
    }

    private static TextMeshProUGUI HoveredText()
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null) return null;
        var pointer = new PointerEventData(eventSystem) { position = Input.mousePosition };
        var results = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
        eventSystem.RaycastAll(pointer, results);
        for (var i = 0; i < results.Count; i++)
        {
            var go = results[i].gameObject;
            if (go == null) continue;
            var text = go.GetComponent<TextMeshProUGUI>()
                       ?? go.GetComponentInParent<TextMeshProUGUI>()
                       ?? go.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null && Normalize(text.text).Length > 0)
                return text;
        }
        return null;
    }

    internal static string Normalize(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        var noTags = Regex.Replace(text, "<[^>]+>", "");
        return Regex.Replace(noTags, @"\s+", " ").Trim();
    }

    // 末尾のカウンター（0/10、(3 / 8) など）は無視して照合する。
    // 表示文が「訳文＋カウンター」の形なら、原文＋カウンターに差し替える。
    private static readonly Regex CounterSuffix =
        new Regex(@"\s*\(?\d+\s*/\s*\d+\)?\s*$", RegexOptions.Compiled);

    private string _lastKey;
    private string _lastResolved;

    private string Resolve(string displayed)
    {
        var key = Normalize(displayed);
        if (key.Length == 0) return null;
        if (key == _lastKey) return _lastResolved;
        string resolved = null;
        if (Plugin.Originals.TryGetValue(key, out var exact))
        {
            resolved = exact;
        }
        else
        {
            var stripped = CounterSuffix.Replace(key, "").Trim();
            if (stripped.Length > 0 && stripped != key
                && Plugin.Originals.TryGetValue(stripped, out var source))
            {
                resolved = source + key.Substring(stripped.Length);
            }
            else
            {
                // 訳文が表示文の先頭部分で、残りがカウンターだけの場合
                string best = null;
                foreach (var pair in Plugin.Originals)
                {
                    if (pair.Key.Length < 4 || !key.StartsWith(pair.Key)) continue;
                    var rest = key.Substring(pair.Key.Length);
                    if (!CounterSuffix.IsMatch(" " + rest.Trim())) continue;
                    if (best == null || pair.Key.Length > best.Length) best = pair.Key;
                }
                if (best != null)
                    resolved = Plugin.Originals[best] + key.Substring(best.Length);
            }
        }
        _lastKey = key;
        _lastResolved = resolved;
        return resolved;
    }
}

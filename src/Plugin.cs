using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace GreenHellVR_RU
{
    [BepInPlugin("ghvr.ru", "GreenHellVR RU", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private static ManualLogSource LogSrc;
        private static readonly Dictionary<string, string> Map = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly object LockObj = new object();
        private static string MissingPath;

        private void Awake()
        {
            LogSrc = Logger;
            MissingPath = Path.Combine(Paths.ConfigPath, "GreenHellVR_RU.missing.txt");
            LoadRu();
            new Harmony("ghvr.ru").PatchAll(typeof(Patch_GetTranslation));
            LogSrc.LogInfo("GreenHellVR RU loaded. entries=" + Map.Count);
        }

        private static void LoadRu()
        {
            var path = Path.Combine(Paths.ConfigPath, "GreenHellVR_RU.json");
            if (!File.Exists(path))
            {
                LogSrc.LogWarning("Translation file not found: " + path);
                return;
            }

            try
            {
                var json = File.ReadAllText(path, Encoding.UTF8);
                var obj = MiniJson.ParseObj(json);
                foreach (var kv in obj)
                {
                    if (kv.Value is string s)
                        Map[kv.Key] = s;
                }
            }
            catch (Exception ex)
            {
                LogSrc.LogError("Failed to load translation file: " + ex);
            }
        }

        [HarmonyPatch(typeof(TranslationAsset), "GetTranslation")]
        private static class Patch_GetTranslation
        {
            private static void Postfix(string __0, ref string __result)
            {
                if (string.IsNullOrEmpty(__0))
                    return;

                string value;
                if (Map.TryGetValue(__0, out value) && !string.IsNullOrEmpty(value))
                {
                    __result = value;
                    return;
                }

                NoteMissing(__0, __result);
            }
        }

        private static void NoteMissing(string key, string original)
        {
            try
            {
                lock (LockObj)
                {
                    File.AppendAllText(MissingPath, key + "\t" + (original ?? string.Empty).Replace("\n", "\\n") + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch
            {
            }
        }
    }

    internal static class MiniJson
    {
        public static Dictionary<string, object> ParseObj(string json)
        {
            var p = new Parser(json);
            var value = p.ParseValue();
            var obj = value as Dictionary<string, object>;
            if (obj == null)
                throw new Exception("JSON root is not an object");
            return obj;
        }

        private sealed class Parser
        {
            private readonly string _json;
            private int _index;

            public Parser(string json)
            {
                _json = json ?? string.Empty;
                _index = 0;
            }

            public object ParseValue()
            {
                SkipWs();
                if (_index >= _json.Length)
                    throw new Exception("Unexpected end of JSON");

                var c = _json[_index];
                if (c == '"') return ParseString();
                if (c == '{') return ParseObj();
                if (c == '[') return ParseArr();
                if (c == 't') return ParseLiteral("true", true);
                if (c == 'f') return ParseLiteral("false", false);
                if (c == 'n') return ParseLiteral("null", null);
                if (c == '-' || char.IsDigit(c)) return ParseNum();
                throw new Exception("Unexpected char at " + _index);
            }

            private Dictionary<string, object> ParseObj()
            {
                var dict = new Dictionary<string, object>(StringComparer.Ordinal);
                _index++;
                SkipWs();
                if (_index < _json.Length && _json[_index] == '}')
                {
                    _index++;
                    return dict;
                }

                while (true)
                {
                    SkipWs();
                    var key = ParseString();
                    SkipWs();
                    if (_index >= _json.Length || _json[_index] != ':')
                        throw new Exception("Expected ':' at " + _index);
                    _index++;
                    var value = ParseValue();
                    dict[key] = value;
                    SkipWs();
                    if (_index >= _json.Length)
                        throw new Exception("Unexpected end of object");
                    var ch = _json[_index++];
                    if (ch == '}') break;
                    if (ch != ',') throw new Exception("Expected ',' at " + (_index - 1));
                }

                return dict;
            }

            private List<object> ParseArr()
            {
                var list = new List<object>();
                _index++;
                SkipWs();
                if (_index < _json.Length && _json[_index] == ']')
                {
                    _index++;
                    return list;
                }

                while (true)
                {
                    var value = ParseValue();
                    list.Add(value);
                    SkipWs();
                    if (_index >= _json.Length)
                        throw new Exception("Unexpected end of array");
                    var ch = _json[_index++];
                    if (ch == ']') break;
                    if (ch != ',') throw new Exception("Expected ',' at " + (_index - 1));
                }

                return list;
            }

            private string ParseString()
            {
                if (_index >= _json.Length || _json[_index] != '"')
                    throw new Exception("Expected string at " + _index);
                _index++;
                var sb = new StringBuilder();
                while (_index < _json.Length)
                {
                    var c = _json[_index++];
                    if (c == '"')
                        return sb.ToString();
                    if (c != '\\')
                    {
                        sb.Append(c);
                        continue;
                    }

                    if (_index >= _json.Length)
                        throw new Exception("Unexpected end of string");
                    var esc = _json[_index++];
                    switch (esc)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (_index + 4 > _json.Length)
                                throw new Exception("Invalid unicode escape");
                            var hex = _json.Substring(_index, 4);
                            sb.Append((char)Convert.ToInt32(hex, 16));
                            _index += 4;
                            break;
                        default:
                            throw new Exception("Invalid escape");
                    }
                }

                throw new Exception("Unterminated string");
            }

            private object ParseNum()
            {
                var start = _index;
                if (_json[_index] == '-') _index++;
                while (_index < _json.Length && char.IsDigit(_json[_index])) _index++;
                if (_index < _json.Length && _json[_index] == '.')
                {
                    _index++;
                    while (_index < _json.Length && char.IsDigit(_json[_index])) _index++;
                }
                if (_index < _json.Length && (_json[_index] == 'e' || _json[_index] == 'E'))
                {
                    _index++;
                    if (_index < _json.Length && (_json[_index] == '+' || _json[_index] == '-')) _index++;
                    while (_index < _json.Length && char.IsDigit(_json[_index])) _index++;
                }
                var s = _json.Substring(start, _index - start);
                if (s.IndexOf('.') >= 0 || s.IndexOf('e') >= 0 || s.IndexOf('E') >= 0)
                    return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
                long l;
                if (long.TryParse(s, out l)) return l;
                return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
            }

            private object ParseLiteral(string literal, object value)
            {
                if (_index + literal.Length > _json.Length)
                    throw new Exception("Unexpected token");
                for (var i = 0; i < literal.Length; i++)
                {
                    if (_json[_index + i] != literal[i])
                        throw new Exception("Unexpected token");
                }
                _index += literal.Length;
                return value;
            }

            private void SkipWs()
            {
                while (_index < _json.Length && char.IsWhiteSpace(_json[_index]))
                    _index++;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RWCustom;
using RWModTransUtils.Misc;

namespace RWModTransUtils.Core
{
    [Credits(author: "选择部分")]
    public class InGameTranslatorPatch
    {
        // 条件检查器委托
        private delegate bool ConditionChecker(string data);

        // 已注册的条件类型
        private static Dictionary<string, ConditionChecker> _conditionCheckers = new Dictionary<string, ConditionChecker>
        {
            { "mod", CheckModEnabled },       // 条件：mod:ID
        };

        // 条件检查：模组是否启用
        private static bool CheckModEnabled(string modId)
        {
            return ModManager.ActiveMods.Any(m => m.id == modId);
        }

        // 自定义替换条目
        public class ExtTranslationData
        {
            public string matchText;          // 原始匹配文本（文件里的写法）
            public string replaceText;        // 替换文本
            public string processedMatch;     // 经过符号替换后的匹配文本（用于快速查找）
            public string conditionKey;       // 条件段原文，用于「同匹配 + 同条件」去重
            public List<Func<bool>> conditions; // 所有条件的检查函数列表
        }

        // 存储所有自定义翻译条目（键 = processedMatch，值 = 同一匹配文本的候选列表）
        public static Dictionary<string, List<ExtTranslationData>> datas = new Dictionary<string, List<ExtTranslationData>>();

        public static Dictionary<string, string> TranslationSymbol = new Dictionary<string, string>()
        {
            { "|" , "#SEPARATRIX#"},
            { "\t", "#TAB#"},
            { "\"" , "#QUOTE#"  },
            { "\\" , "#BACKSLASH#" },
            { "\n" , "#NL#" },
            { "\r" , "#CR#" }
        };

        private static readonly Dictionary<string, string> AntiTranslationSymbol = new Dictionary<string, string>
        {
            { "#SEPARATRIX#", "|" },
            { "#Environment.NewLine#", Environment.NewLine },
            { "#RainWorld.LINE#", "\r\n" },
            { "#REGEX.SEPARATRIX#", "|" },
            { "#TAB#", "\t" },
            { "#QUOTE#", "\"" },
            { "#BACKSLASH#", "\\" },
            { "#NL#", "\n" },
            { "#CR#", "\r" }
        };

        // 把文件里写的 C 风格转义解码成真实字符（\" \r \n \t \\ \|）
        private static string DecodeFileEscapes(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('\\') < 0) return text;

            var sb = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c != '\\' || i + 1 >= text.Length)
                {
                    sb.Append(c);
                    continue;
                }

                char next = text[i + 1];
                switch (next)
                {
                    case 'n': sb.Append('\n'); i++; break;
                    case 'r': sb.Append('\r'); i++; break;
                    case 't': sb.Append('\t'); i++; break;
                    case '"': sb.Append('"'); i++; break;
                    case '\'': sb.Append('\''); i++; break;
                    case '\\': sb.Append('\\'); i++; break;
                    case '|': sb.Append('|'); i++; break;
                    default: sb.Append(c); break; // 未知转义：保留反斜杠原样
                }
            }

            return sb.ToString();
        }

        // 真实字符 → 查找键（| \t " \ LF CR → #SEPARATRIX# / #TAB# / #QUOTE# / #BACKSLASH# / #NL# / #CR#）
        private static string Tokenize(string text)
        {
            string result = text;
            foreach (var kv in TranslationSymbol)
                result = result.Replace(kv.Key, kv.Value);
            return result;
        }

        // 查找键 / 译文里的记号 → 真实字符
        private static string Detokenize(string text)
        {
            string result = text;
            foreach (var kv in AntiTranslationSymbol)
                result = result.Replace(kv.Key, kv.Value);
            return result;
        }

        internal static void Apply()
        {
            HookManager.Register("InGameTranslator.Translate(InGameTranslatorPatch)",
                   new HookManager.HookData()
                   {
                       InitializeHooks = () => On.InGameTranslator.Translate += InGameTranslator_Translate,
                       UnInitializeHooks = () => On.InGameTranslator.Translate -= InGameTranslator_Translate,
                   });

            HookManager.Register("InGameTranslator.LoadShortStrings(InGameTranslatorPatch)",
                   new HookManager.HookData()
                   {
                       InitializeHooks = () => On.InGameTranslator.LoadShortStrings += InGameTranslator_LoadShortStrings,
                       UnInitializeHooks = () => On.InGameTranslator.LoadShortStrings -= InGameTranslator_LoadShortStrings,
                   });
        }

        private static void InGameTranslator_LoadShortStrings(On.InGameTranslator.orig_LoadShortStrings orig, InGameTranslator self)
        {
            orig?.Invoke(self);

            // 清空旧的扩展数据（避免重复累加）
            datas.Clear();

            // 收集所有可能的 extstrings.txt 文件路径
            List<string> filePaths = new List<string>();
            // 游戏根目录下的 Text/Text_语言/extstrings.txt
            string rootFile = Custom.RootFolderDirectory() + Path.DirectorySeparatorChar +
                              "Text" + Path.DirectorySeparatorChar +
                              "Text_" + LocalizationTranslator.LangShort(self.currentLanguage) +
                              Path.DirectorySeparatorChar + "extstrings.txt";
            filePaths.Add(rootFile.ToLowerInvariant());

            // 各模组目录下的 Text/Text_语言/extstrings.txt
            foreach (var mod in ModManager.ActiveMods)
            {
                string modFile = mod.path + Path.DirectorySeparatorChar +
                                 "Text" + Path.DirectorySeparatorChar +
                                 "Text_" + LocalizationTranslator.LangShort(self.currentLanguage) +
                                 Path.DirectorySeparatorChar + "extstrings.txt";
                filePaths.Add(modFile.ToLowerInvariant());
            }

            // 读取并解析每个文件
            foreach (string path in filePaths.Distinct())
            {
                if (!File.Exists(path)) continue;
                try
                {
                    string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                    foreach (string rawLine in lines)
                    {
                        string line = rawLine.Trim();
                        if (string.IsNullOrEmpty(line) || line.StartsWith("#") || line.StartsWith("//")) continue; // 忽略空行和注释

                        ParseLine(line);
                    }
                }
                catch (Exception ex)
                {
                    Plugin.Logger.LogError($"Failed to load extstrings from {path}: {ex.Message}");
                }
            }
        }

        // 解析单行规则
        private static void ParseLine(string line)
        {
            // 格式: 条件|匹配文本|替换文本
            string[] parts = line.Split('|');
            if (parts.Length < 3) return;

            string conditionPart = parts[0].Trim();
            string matchText = parts[1].Trim();
            string replaceText = parts[2].Trim();

            if (matchText.Length == 0) return;

            // 解析条件：只要有一项写错，整行跳过。
            var conditions = new List<Func<bool>>();
            if (!string.IsNullOrEmpty(conditionPart))
            {
                string[] conds = conditionPart.Split(',');
                foreach (string cond in conds)
                {
                    string trimmed = cond.Trim();
                    if (trimmed.Length == 0) continue;

                    bool negate = false;
                    if (trimmed.StartsWith("!"))
                    {
                        negate = true;
                        trimmed = trimmed.Substring(1);
                    }

                    // 只在第一个冒号处切分，避免 mod 数据里含冒号时被误判
                    int sep = trimmed.IndexOf(':');
                    if (sep <= 0 || sep + 1 >= trimmed.Length)
                    {
                        Plugin.Logger.LogWarning($"Malformed condition '{cond.Trim()}' in line: {line} skipped the line");
                        return;
                    }

                    string type = trimmed.Substring(0, sep).Trim().ToLowerInvariant();
                    string data = trimmed.Substring(sep + 1).Trim();

                    ConditionChecker checker;
                    if (!_conditionCheckers.TryGetValue(type, out checker))
                    {
                        Plugin.Logger.LogWarning($"Unknown condition type: {type} in line: {line} skipped the line");
                        return;
                    }

                    bool capturedNegate = negate;
                    string capturedData = data;
                    conditions.Add(() => capturedNegate ? !checker(capturedData) : checker(capturedData));
                }

                if (conditions.Count == 0)
                {
                    Plugin.Logger.LogWarning($"Empty condition '{conditionPart}' in line: {line} —— 整行已跳过");
                    return;
                }
            }

            // 没有条件 = 恒真（保留旧行为，但显式写出来，不与"条件写错"混淆）
            if (conditions.Count == 0)
                conditions.Add(() => true);

            // 先把文件里写的 C 风格转义解码成真实字符，再统一做符号替换得到查找键。
            // 这样 `\"`、`\r\n` 这类写法才可能命中
            string decodedMatch = DecodeFileEscapes(matchText)
                .Replace("#RainWorld.LINE#", "\r\n")
                .Replace("#Environment.NewLine#", Environment.NewLine);
            string processed = Tokenize(decodedMatch);

            // 创建条目
            var entry = new ExtTranslationData
            {
                matchText = matchText,
                replaceText = DecodeFileEscapes(replaceText),
                processedMatch = processed,
                conditionKey = conditionPart,
                conditions = conditions
            };

            // 同一个匹配文本可以有多条候选（不同条件）；
            // 只有「匹配文本 + 条件」都相同时才覆盖（保持旧的"最后加载者胜"）。
            List<ExtTranslationData> list;
            if (!datas.TryGetValue(processed, out list))
            {
                list = new List<ExtTranslationData>();
                datas[processed] = list;
            }

            int existing = list.FindIndex(e => e.conditionKey == entry.conditionKey);
            if (existing >= 0)
                list[existing] = entry;
            else
                list.Add(entry);
        }

        private static string InGameTranslator_Translate(On.InGameTranslator.orig_Translate orig, InGameTranslator self, string s)
        {
            if (string.IsNullOrEmpty(s)) return orig?.Invoke(self, s) ?? s;

            // 1. 对输入字符串进行转义，得到用于查找的键
            string key = Tokenize(s);

            // 2. 检查是否有自定义替换条目。
            //    同一个匹配文本可能有多条候选（不同模组各一条），按「后加载优先」逐个试条件。
            List<ExtTranslationData> candidates;
            if (datas.TryGetValue(key, out candidates))
            {
                for (int i = candidates.Count - 1; i >= 0; i--)
                {
                    var entry = candidates[i];

                    bool allMet = true;
                    foreach (var condition in entry.conditions)
                    {
                        if (!condition())
                        {
                            allMet = false;
                            break;
                        }
                    }

                    if (!allMet) continue;

                    // 3. 对替换文本进行解转义
                    return Detokenize(entry.replaceText);
                }
            }

            // 4. 没有匹配或条件不满足：调用原方法。
            string result = orig?.Invoke(self, s) ?? s;

            // 5. 对原方法的结果进行解转义
            foreach (var kv in AntiTranslationSymbol)
                result = result.Replace(kv.Key, kv.Value);

            return result;
        }
    }
}

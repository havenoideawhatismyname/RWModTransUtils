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
            public string matchText;          // 原始匹配文本
            public string replaceText;        // 替换文本
            public string processedMatch;     // 经过符号替换后的匹配文本（用于快速查找）
            public List<Func<bool>> conditions; // 所有条件的检查函数列表
        }

        // 存储所有自定义翻译条目（键为 processedMatch）
        public static Dictionary<string, ExtTranslationData> datas = new Dictionary<string, ExtTranslationData>();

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

            // 解析条件
            var conditions = new List<Func<bool>>();
            if (!string.IsNullOrEmpty(conditionPart))
            {
                string[] conds = conditionPart.Split(',');
                foreach (string cond in conds)
                {
                    string trimmed = cond.Trim();
                    bool negate = false;
                    if (trimmed.StartsWith("!"))
                    {
                        negate = true;
                        trimmed = trimmed.Substring(1);
                    }

                    string[] keyValue = trimmed.Split(':');
                    if (keyValue.Length != 2) continue; // 格式错误

                    string type = keyValue[0].ToLowerInvariant();
                    string data = keyValue[1];

                    if (_conditionCheckers.TryGetValue(type, out var checker))
                    {
                        // 包装检查器，添加取反逻辑
                        Func<bool> condition = () =>
                        {
                            bool result = checker(data);
                            return negate ? !result : result;
                        };
                        conditions.Add(condition);
                    }
                    else
                    {
                        Plugin.Logger.LogWarning($"Unknown condition type: {type} in line: {line}");
                    }
                }
            }

            // 如果没有条件（或条件为空），则视为总是启用
            if (conditions.Count == 0)
            {
                conditions.Add(() => true);
            }

            // 应用符号替换，生成 processedMatch
            string processed = matchText;
            foreach (var kv in TranslationSymbol)
                processed = processed.Replace(kv.Key, kv.Value);

            // 创建条目
            var entry = new ExtTranslationData
            {
                matchText = matchText,
                replaceText = replaceText,
                processedMatch = processed,
                conditions = conditions
            };

            // 存入字典（若键已存在则覆盖，以最后加载的为准）
            datas[processed] = entry;
        }

        private static string InGameTranslator_Translate(On.InGameTranslator.orig_Translate orig, InGameTranslator self, string s)
        {
            if (string.IsNullOrEmpty(s)) return orig?.Invoke(self, s) ?? s;

            // 1. 对输入字符串进行转义，得到用于查找的键
            string key = s;
            foreach (var kv in TranslationSymbol)
                key = key.Replace(kv.Key, kv.Value);

            // 2. 检查是否有自定义替换条目
            if (datas.TryGetValue(key, out var entry))
            {
                // 检查所有条件
                bool allMet = true;
                foreach (var condition in entry.conditions)
                {
                    if (!condition())
                    {
                        allMet = false;
                        break;
                    }
                }

                if (allMet)
                {
                    // 3. 对替换文本进行解转义
                    string replaceText = entry.replaceText;
                    foreach (var kv in AntiTranslationSymbol)
                        replaceText = replaceText.Replace(kv.Key, kv.Value);
                    return replaceText;
                }
            }

            // 4. 没有匹配或条件不满足：调用原方法
            string result = orig?.Invoke(self, key) ?? s;

            // 5. 对原方法的结果进行解转义
            foreach (var kv in AntiTranslationSymbol)
                result = result.Replace(kv.Key, kv.Value);

            return result;
        }
    }
}

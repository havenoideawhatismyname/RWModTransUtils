using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using BepInEx.Logging;
using HarmonyLib;
using RWCustom;
using RWModTransUtils.Core;
using RWModTransUtils.Misc;

namespace RWModTransUtils.Hooks
{
    [Credits(author: "选择部分")]
    internal class HuntChallengePatch
    {
        public static void Apply()
        {
            HookManager.Register("Expedition.HuntChallenge.UpdateDescription",
               new HookManager.HookData()
               {
                   RequireSingleThread = true,
                   InitializeHooks = () => Plugin.Harmony.Patch(AccessTools.Method(typeof(Expedition.HuntChallenge), nameof(Expedition.HuntChallenge.UpdateDescription)),
                transpiler: new HarmonyMethod(AccessTools.Method(typeof(HuntChallengePatch), "UpdateDescriptionTranspiler"))),
                   UnInitializeHooks = () => Plugin.Harmony.Unpatch(AccessTools.Method(typeof(Expedition.HuntChallenge), nameof(Expedition.HuntChallenge.UpdateDescription)),
                   HarmonyPatchType.Transpiler),
               });
        }

        private static IEnumerable<CodeInstruction> UpdateDescriptionTranspiler(
        IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            // 匹配那 6 条指令（Ldsfld, Ldarg_0, Ldfld, Callvirt, Ldelem_Ref, Stloc_0）
            matcher.MatchForward(false,
                new CodeMatch(OpCodes.Ldsfld),
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Ldfld),
                new CodeMatch(OpCodes.Callvirt),
                new CodeMatch(OpCodes.Ldelem_Ref),
                new CodeMatch(OpCodes.Stloc_0)
            );

            ManualLogSource manualLogSource = BepInEx.Logging.Logger.CreateLogSource("RWModTransUtils");

            if (matcher.IsInvalid)
            {
                manualLogSource.LogWarning("Match failed, skip transpiler.");
                return instructions;
            }

            // 匹配成功后，pos 指向第一条指令 (Ldsfld)
            // 向前移动 5 条，到 Ldelem_Ref 的位置
            matcher.Advance(5)
                   .InsertAndAdvance(new CodeInstruction(OpCodes.Call,
                       AccessTools.Method(typeof(HuntChallengePatch), "TranslateValue")));

            return matcher.InstructionEnumeration();
        }

        public static string TranslateValue(string s)
        {
            string text2 = Custom.rainWorld.inGameTranslator.Translate(s);
            if (!(string.IsNullOrEmpty(text2) || text2 == "!NO TRANSLATION!" || RemixMenu.disableAllCustomIGT.Value))
            {
                s = text2;
            }

            return s;
        }
    }
}

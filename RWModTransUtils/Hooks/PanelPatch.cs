using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using RWCustom;
using RWModTransUtils.Core;
using RWModTransUtils.Misc;

namespace RWModTransUtils.Hooks
{
    [Credits(author: "选择部分")]
    internal class PanelPatch
    {
        public static void Apply()
        {
            HookManager.Register("DevInterface.Panel.ctor",
               new HookManager.HookData()
               {
                   RequireSingleThread = true,
                   InitializeHooks = () => Plugin.Harmony.Patch(AccessTools.Constructor(
                   typeof(DevInterface.Panel),
                   new[] {
                       typeof(DevInterface.DevUI),
                       typeof(string),
                       typeof(DevInterface.DevUINode),
                       typeof(UnityEngine.Vector2),
                       typeof(UnityEngine.Vector2),
                       typeof(string)
                   }),
                transpiler: new HarmonyMethod(AccessTools.Method(typeof(PanelPatch), "PanelCtorTranspiler"))),
                   UnInitializeHooks = () => Plugin.Harmony.Unpatch(AccessTools.Constructor(typeof(DevInterface.Panel)),
                HarmonyPatchType.Transpiler),
               });
        }

        private static IEnumerable<CodeInstruction> PanelCtorTranspiler(
        IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            matcher.MatchForward(false,
                new CodeMatch(OpCodes.Ldstr, "font"));

            if (matcher.IsInvalid)
            {
                Plugin.Logger.LogWarning("Cannot find ldstr 'font' in Panel.ctor, skip transpiler.");
                return instructions;
            }

            matcher.Set(OpCodes.Call,
                AccessTools.Method(typeof(PanelPatch), "GetFont"));

            return matcher.InstructionEnumeration();
        }

        public static string GetFont()
        {
            return Custom.GetFont();
        }
    }
}

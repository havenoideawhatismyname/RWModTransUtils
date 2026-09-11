using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using RWModTransUtils.Core;
using RWModTransUtils.Misc;
using BepInEx.Logging;
using RWCustom;
using System.Reflection.Emit;

namespace RWModTransUtils.Hooks
{
    [Credits(author: "选择部分")]
    [Obsolete]
    internal class CustomSlugcatUtilsPatch
    {
        public static void Apply()
        {
            if (!ModManager.ActiveMods.Exists(mod => mod.id == "customslugcatutils"))
                return;

            Plugin.Logger.LogDebug("CustomSlugcatUtilsPatch active! Apply CustomSlugcatUtilsPatch IL hook");

            Assembly targetAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "CustomSlugcatUtils");
            Type targetType = targetAssembly?.GetType("CustomSlugcatUtils.Hooks");

            MethodInfo originalMethod = AccessTools.Method(targetType, "LoadChatLogID");

            MethodInfo transpilerMethod = AccessTools.Method(typeof(CustomSlugcatUtilsPatch), "LoadChatLogIDTranspiler");


            HookManager.Register("CustomSlugcatUtils.Hooks.LoadChatLogID",
                new HookManager.HookData()
                {
                    RequireSingleThread = true,
                    InitializeHooks = () => Plugin.Harmony.Patch(originalMethod, transpiler: new HarmonyMethod(transpilerMethod)),
                    UnInitializeHooks = () => Plugin.Harmony.Unpatch(originalMethod, HarmonyPatchType.Transpiler),
                });
        }

        private static IEnumerable<CodeInstruction> LoadChatLogIDTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return new CodeMatcher(instructions)
                 .MatchForward(false,
                 new CodeMatch(OpCodes.Brfalse_S),
                 new CodeMatch(OpCodes.Br),
                 new CodeMatch(OpCodes.Stloc_1),
                 new CodeMatch(OpCodes.Nop),
                 new CodeMatch(OpCodes.Ldloc_1)
        )
        .Advance(1)
        .InsertAndAdvance(
            new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(CustomSlugcatUtilsPatch), "ChangePath"))
        )
        .InstructionEnumeration();
        }

        public static string ChangePath()
        {
            string filePath = Path.Combine(Custom.rainWorld.inGameTranslator.SpecificTextFolderDirectory(), "chatlogs");

            if (File.Exists(filePath))
                return filePath;
            return "/text/chatlogs";
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RWModTransUtils.Core;
using RWModTransUtils.Misc;
using RWCustom;

namespace RWModTransUtils.Hooks
{
    [Credits(author: "选择部分")]
    internal class AssetManagerPatch
    {
        internal static void Apply()
        {
            HookManager.Register("AssetManager.ResolveFilePath_string_bool_bool",
                   new HookManager.HookData()
                   {
                       InitializeHooks = () => On.AssetManager.ResolveFilePath_string_bool_bool += AssetManager_ResolveFilePath_string_bool_bool,
                       UnInitializeHooks = () => On.AssetManager.ResolveFilePath_string_bool_bool -= AssetManager_ResolveFilePath_string_bool_bool,
                   });
        }

        private static string AssetManager_ResolveFilePath_string_bool_bool(On.AssetManager.orig_ResolveFilePath_string_bool_bool orig, string path, bool skipMergedMods, bool skipConsoleFiles)
        {
            string result = orig?.Invoke(path, skipMergedMods, skipConsoleFiles);
            try
            {
                string langPostfix = "";
                if (Custom.rainWorld != null && Custom.rainWorld.inGameTranslator != null)
                {
                    langPostfix = "-" + LocalizationTranslator.LangShort(Custom.rainWorld.inGameTranslator.currentLanguage);
                }
                string preferResult = orig?.Invoke(path + langPostfix, skipMergedMods, skipConsoleFiles);
                if (System.IO.File.Exists(preferResult))
                {
                    result = preferResult;
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError(ex);
            }

            return result;
        }
    }
}

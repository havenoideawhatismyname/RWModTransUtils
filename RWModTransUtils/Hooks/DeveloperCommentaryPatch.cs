using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RWModTransUtils.Core;
using RWModTransUtils.Misc;

namespace RWModTransUtils.Hooks
{
    [Credits(author: "选择部分")]
    internal class DeveloperCommentaryPatch
    {
        public static void Apply()
        {
            HookManager.Register("Options.DeveloperCommentaryLocalized",
               new HookManager.HookData()
               {
                   InitializeHooks = () => On.Options.DeveloperCommentaryLocalized += Options_DeveloperCommentaryLocalized,
                   UnInitializeHooks = () => On.Options.DeveloperCommentaryLocalized -= Options_DeveloperCommentaryLocalized,
               });
        }

        private static bool Options_DeveloperCommentaryLocalized(On.Options.orig_DeveloperCommentaryLocalized orig, Options self)
        {
            return orig(self) || self.language == InGameTranslator.LanguageID.Chinese;
        }
    }
}

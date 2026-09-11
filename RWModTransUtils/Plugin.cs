using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using RWModTransUtils.Core;
using RWModTransUtils.Hooks;
using RWModTransUtils.Misc;

namespace RWModTransUtils
{
	[BepInPlugin("Dreamstars.ModTranslation", "RWModTransUtils", "1.0.0")]
	public class Plugin : BaseUnityPlugin
	{
		public bool inited;
        public static RemixMenu optionsMenuInstance;

        public new static ManualLogSource Logger;
        public static Harmony Harmony { get; private set; }
        public void OnEnable()
		{
            Plugin.Logger = base.Logger;
            Harmony = new Harmony("com.Dreamstars.ModTranslation");
            On.RainWorld.OnModsInit += RainWorld_OnModsInit;
		}

		private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
		{
			orig.Invoke(self);
			if (inited) return;
            AddInGameTanslator.Hook();
            //ApplyCRSPatch.Patch();
            PanelPatch.Apply();
            DeveloperCommentaryPatch.Apply();
            HuntChallengePatch.Apply();
            //CustomSlugcatUtilsPatch.Apply();
            AssetManagerPatch.Apply();
            InGameTranslatorPatch.Apply();
            RegExModule.Apply();
            Plugin.optionsMenuInstance = new RemixMenu(this);
            global::MachineConnector.SetRegisteredOI("Dreamstars.ModTranslation", Plugin.optionsMenuInstance);

            HookManager.Initialize();

            this.inited = true;
        }
	}
}
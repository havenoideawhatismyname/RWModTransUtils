using System;
using Menu;
using Menu.Remix.MixedUI;
using RWCustom;
using RWModTransUtils.Core;
using RWModTransUtils.Misc;

namespace RWModTransUtils.Hooks
{
    public class AddInGameTanslator
    {
        public static void Hook()
        {
            HookManager.Register("Menu.Remix.MixedUI.OpLabel.ctor_float_float_string_bool",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpLabel.ctor_float_float_string_bool += OpLabel_ctor_float_float_string_bool,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpLabel.ctor_float_float_string_bool -= OpLabel_ctor_float_float_string_bool
                });

            HookManager.Register("Menu.Remix.MixedUI.OpLabel.ctor_Vector2_Vector2_string_FLabelAlignment_bool_FTextParams",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpLabel.ctor_Vector2_Vector2_string_FLabelAlignment_bool_FTextParams += OpLabel_ctor_Vector2_Vector2_string_FLabelAlignment_bool_FTextParams,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpLabel.ctor_Vector2_Vector2_string_FLabelAlignment_bool_FTextParams -= OpLabel_ctor_Vector2_Vector2_string_FLabelAlignment_bool_FTextParams,
                });

            HookManager.Register("Menu.Remix.MixedUI.UIelement.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.UIelement.DisplayDescription += UIelement_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.UIelement.DisplayDescription -= UIelement_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpCheckBox.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpCheckBox.DisplayDescription += OpCheckBox_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpCheckBox.DisplayDescription -= OpCheckBox_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpTextBox.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpTextBox.DisplayDescription += OpTextBox_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpTextBox.DisplayDescription -= OpTextBox_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpKeyBinder.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpKeyBinder.DisplayDescription += OpKeyBinder_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpKeyBinder.DisplayDescription -= OpKeyBinder_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpFloatSlider.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpFloatSlider.DisplayDescription += OpFloatSlider_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpFloatSlider.DisplayDescription -= OpFloatSlider_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpColorPicker.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpColorPicker.DisplayDescription += OpColorPicker_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpColorPicker.DisplayDescription -= OpColorPicker_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpComboBox.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpComboBox.DisplayDescription += OpComboBox_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpComboBox.DisplayDescription -= OpComboBox_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpRadioButton.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpRadioButton.DisplayDescription += OpRadioButton_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpRadioButton.DisplayDescription -= OpRadioButton_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpSimpleButton.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpSimpleButton.DisplayDescription += OpSimpleButton_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpSimpleButton.DisplayDescription -= OpSimpleButton_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpSlider.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpSlider.DisplayDescription += OpSlider_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpSlider.DisplayDescription -= OpSlider_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpDragger.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpDragger.DisplayDescription += OpDragger_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpDragger.DisplayDescription -= OpDragger_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpHoldButton.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpHoldButton.DisplayDescription += OpHoldButton_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpHoldButton.DisplayDescription -= OpHoldButton_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpUpdown.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpUpdown.DisplayDescription += OpUpdown_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpUpdown.DisplayDescription -= OpUpdown_DisplayDescription,
                });

            HookManager.Register("Menu.Remix.MixedUI.OpListBox.DisplayDescription",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.Remix.MixedUI.OpListBox.DisplayDescription += OpListBox_DisplayDescription,
                    UnInitializeHooks = () => On.Menu.Remix.MixedUI.OpListBox.DisplayDescription -= OpListBox_DisplayDescription,
                });

            HookManager.Register("Conversation.TextEvent.ctor",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Conversation.TextEvent.ctor += TextEvent_ctor,
                    UnInitializeHooks = () => On.Conversation.TextEvent.ctor -= TextEvent_ctor,
                });

            HookManager.Register("Menu.MenuLabel.ctor",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.Menu.MenuLabel.ctor += MenuLabel_ctor,
                    UnInitializeHooks = () => On.Menu.MenuLabel.ctor -= MenuLabel_ctor,
                });

            HookManager.Register("FLabel.ctor_string_string_FTextParams",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.FLabel.ctor_string_string_FTextParams += FLabel_ctor_string_string_FTextParams,
                    UnInitializeHooks = () => On.FLabel.ctor_string_string_FTextParams -= FLabel_ctor_string_string_FTextParams,
                });

            HookManager.Register("HUD.TextPrompt.InitNextMessage",
                new HookManager.HookData()
                {
                    InitializeHooks = () => On.HUD.TextPrompt.InitNextMessage += TextPrompt_InitNextMessage,
                    UnInitializeHooks = () => On.HUD.TextPrompt.InitNextMessage -= TextPrompt_InitNextMessage,
                });

            HookManager.Register("MultiplayerUnlocks.LevelDisplayName",
                new HookManager.HookData()
                {
                InitializeHooks = () => On.MultiplayerUnlocks.LevelDisplayName += MultiplayerUnlocks_LevelDisplayName,
                UnInitializeHooks = () => On.MultiplayerUnlocks.LevelDisplayName -= MultiplayerUnlocks_LevelDisplayName,
                });
        }
        private static string MultiplayerUnlocks_LevelDisplayName(On.MultiplayerUnlocks.orig_LevelDisplayName orig, string s)
        {
            string result = orig?.Invoke(s);
            try
            {
                result = Translate(result);
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError(ex);
            }
            return result;
        }
        private static void TextPrompt_InitNextMessage(On.HUD.TextPrompt.orig_InitNextMessage orig, HUD.TextPrompt self)
        {
            self.messages[0].text = Translate(self.messages[0].text);

            orig?.Invoke(self);
        }
        public static string Translate(string text)
        {
            string text2 = Custom.rainWorld.inGameTranslator.Translate(text);
            if (string.IsNullOrEmpty(text2) || text2 == "!NO TRANSLATION!" || RemixMenu.disableAllCustomIGT.Value)
            {
                return text;
            }
            return text2;
        }

        private static void OpLabel_ctor_Vector2_Vector2_string_FLabelAlignment_bool_FTextParams(On.Menu.Remix.MixedUI.OpLabel.orig_ctor_Vector2_Vector2_string_FLabelAlignment_bool_FTextParams orig, OpLabel self, UnityEngine.Vector2 pos, UnityEngine.Vector2 size, string text, FLabelAlignment alignment, bool bigText, FTextParams textParams)
        {
            string newText = Translate(text);
            orig.Invoke(self, pos, size, newText, alignment, bigText, textParams);
        }

        private static void OpLabel_ctor_float_float_string_bool(On.Menu.Remix.MixedUI.OpLabel.orig_ctor_float_float_string_bool orig, OpLabel self, float posX, float posY, string text, bool bigText)
        {
            string newText = Translate(text);
            orig.Invoke(self, posX, posY, newText, bigText);
        }

        private static void OpTab_ctor(On.Menu.Remix.MixedUI.OpTab.orig_ctor orig, OpTab self, OptionInterface owner, string name)
        {
            string newName = Translate(name);
            orig.Invoke(self, owner, newName);
        }

        private static void ConfigurableInfo_ctor(On.ConfigurableInfo.orig_ctor orig, ConfigurableInfo self, string description, ConfigAcceptableBase acceptable, string autoTab, object[] tags)
        {
            string newDescription = Translate(description);
            orig.Invoke(self, newDescription, acceptable, autoTab, tags);
        }

        private static void ConfigurableBase_ctor(On.ConfigurableBase.orig_ctor orig, ConfigurableBase self, OptionInterface OI, string key, Type settingType, string defaultValue, ConfigurableInfo info)
        {
            string newKey = Translate(key);
            orig.Invoke(self, OI, newKey, settingType, defaultValue, info);
        }

        private static void TextEvent_ctor(On.Conversation.TextEvent.orig_ctor orig, Conversation.TextEvent self, Conversation owner, int initialWait, string text, int textLinger)
        {
            string newText = Translate(text);
            orig.Invoke(self, owner, initialWait, newText, textLinger);
        }

        private static void MenuLabel_ctor(On.Menu.MenuLabel.orig_ctor orig, MenuLabel self, Menu.Menu menu, MenuObject owner, string text, UnityEngine.Vector2 pos, UnityEngine.Vector2 size, bool bigText, FTextParams textParams)
        {
            string newText = Translate(text);
            orig.Invoke(self, menu, owner, newText, pos, size, bigText, textParams);
        }

        private static void FLabel_ctor_string_string_FTextParams(On.FLabel.orig_ctor_string_string_FTextParams orig, FLabel self, string fontName, string text, FTextParams textParams)
        {
            string newText = RemixMenu.disableFLabelIGT.Value ? text : Translate(text);
            orig.Invoke(self, fontName, newText, textParams);
        }

        #region 控件描述
        private static string UIelement_DisplayDescription(On.Menu.Remix.MixedUI.UIelement.orig_DisplayDescription orig, UIelement self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpCheckBox_DisplayDescription(On.Menu.Remix.MixedUI.OpCheckBox.orig_DisplayDescription orig, OpCheckBox self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpTextBox_DisplayDescription(On.Menu.Remix.MixedUI.OpTextBox.orig_DisplayDescription orig, OpTextBox self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpKeyBinder_DisplayDescription(On.Menu.Remix.MixedUI.OpKeyBinder.orig_DisplayDescription orig, OpKeyBinder self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpFloatSlider_DisplayDescription(On.Menu.Remix.MixedUI.OpFloatSlider.orig_DisplayDescription orig, OpFloatSlider self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }


        private static string OpListBox_DisplayDescription(On.Menu.Remix.MixedUI.OpListBox.orig_DisplayDescription orig, OpListBox self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpUpdown_DisplayDescription(On.Menu.Remix.MixedUI.OpUpdown.orig_DisplayDescription orig, OpUpdown self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpHoldButton_DisplayDescription(On.Menu.Remix.MixedUI.OpHoldButton.orig_DisplayDescription orig, OpHoldButton self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpDragger_DisplayDescription(On.Menu.Remix.MixedUI.OpDragger.orig_DisplayDescription orig, OpDragger self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpSlider_DisplayDescription(On.Menu.Remix.MixedUI.OpSlider.orig_DisplayDescription orig, OpSlider self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpSimpleButton_DisplayDescription(On.Menu.Remix.MixedUI.OpSimpleButton.orig_DisplayDescription orig, OpSimpleButton self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpRadioButton_DisplayDescription(On.Menu.Remix.MixedUI.OpRadioButton.orig_DisplayDescription orig, OpRadioButton self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpComboBox_DisplayDescription(On.Menu.Remix.MixedUI.OpComboBox.orig_DisplayDescription orig, OpComboBox self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }

        private static string OpColorPicker_DisplayDescription(On.Menu.Remix.MixedUI.OpColorPicker.orig_DisplayDescription orig, OpColorPicker self)
        {
            if (!string.IsNullOrEmpty(self.description))
            {
                string newDescription = Translate(self.description);
                return newDescription;
            }
            else
            {
                return orig.Invoke(self);
            }
        }
        #endregion
    }
}

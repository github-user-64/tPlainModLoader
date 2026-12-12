using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using tContentPatch;
using tContentPatch.ModLoad;
using Terraria;
using Terraria.UI;

namespace QuickSetting.QuickSetting
{
    public class QuickSetting : Mod
    {
        public static Action<string> OnAddItem = null;
        public static Action<string, string> OnSwitchItem = null;
        private static UIQuickSetting ui_qs = null;
        private static List<string> keyOrder = null;

        public override void Load(ModObject mo)
        {
            if (Main.dedServ) return;

            float height = MathHelper.Clamp(MathHelper.Clamp(600f, 0f, Main.screenHeight / 3f * 2f),
             100f, 600f);

            ui_qs = new UIQuickSetting("设置", 350f, height);
            ui_qs.OnAddItem += (s1) =>
            {
                OnAddItem?.Invoke(s1);
                if (keyOrder != null) ui_qs.KeyOrder(keyOrder);
            };
            ui_qs.OnSwitchItem += (s1, s2) =>
            {
                OnSwitchItem?.Invoke(s1, s2);
                if (keyOrder != null) ui_qs.KeyOrder(keyOrder);
            };
        }

        public static void SwitchOpenOrClose()
        {
            if (ui_qs.IsOpen) ui_qs.Close();
            else ui_qs.Open(ModifyInterfaceLayers.ui_state);
        }

        public static void AddItem(Texture2D ico, string name, UIElement uie)
        {
            ui_qs.AddItem(ico, name, uie);
        }

        public static void SetKeyOrder(List<string> keyOrder)
        {
            QuickSetting.keyOrder = keyOrder;
        }
    }
}

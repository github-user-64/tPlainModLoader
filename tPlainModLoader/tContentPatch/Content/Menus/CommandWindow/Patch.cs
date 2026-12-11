using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace tContentPatch.Content.Menus.CommandWindow
{
    [HarmonyPatch(typeof(Main), "UpdateUIStates")]
    internal static class Patch
    {
        internal static void Postfix(GameTime gameTime)
        {
            if (Main.dedServ) return;
            if (Main.showSplash) return;

            //只按下'/'
            if (InputUtils.KeyDown.Count == 1 && InputUtils.IsClick(Keys.OemQuestion) && InputUtils.WritingText != true)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);

                UICommandWindow.OpenMenu(Main.MenuUI?.CurrentState);
            }
        }
    }
}

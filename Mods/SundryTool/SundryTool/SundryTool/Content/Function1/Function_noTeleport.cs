using CommandHelp;
using HarmonyLib;
using Microsoft.Xna.Framework;
using SundryTool.Utils;
using SundryTool.Utils.quickBuild;
using System.Collections.Generic;
using Terraria;
using Terraria.UI;

namespace SundryTool.Content.Function1
{
    /// <summary>
    /// //NoPublic
    /// </summary>
    [HarmonyPatch(typeof(Player))]
    internal static class Function_noTeleport
    {
        public static GetSetReset<bool> noTeleport = new GetSetReset<bool>();

        [HarmonyPatch(nameof(Player.Teleport))]
        [HarmonyPrefix]
        public static bool Teleport(Player __instance, Vector2 newPos, int Style = 0, int extraInfo = 0)
        {
            if (__instance != Main.LocalPlayer) return true;
            return noTeleport.val == false;
        }

        public static List<CommandObject> GetCO()
        {
            List<CommandObject> cos = new List<CommandObject>
            {
                CommandBuild.get2("noTeleport", noTeleport),
            };

            return cos;
        }

        public static List<UIElement> GetUI()
        {
            List<UIElement> uis = new List<UIElement>
            {
                UIBuild.get2(noTeleport, "重新加载模组后该功能会失控", "Images/Buff_88", "禁用传送"),
            };

            return uis;
        }
    }
}

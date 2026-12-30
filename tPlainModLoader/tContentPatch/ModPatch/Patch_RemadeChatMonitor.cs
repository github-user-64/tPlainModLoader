using HarmonyLib;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Chat;

namespace tContentPatch.ModPatch
{
    [HarmonyPatch(typeof(RemadeChatMonitor))]
    internal class Patch_RemadeChatMonitor : PatchLoader<PatchRemadeChatMonitor>
    {
        public static PatchRemadeChatMonitor[] mod = null;
        protected override PatchRemadeChatMonitor[] Patchs { get => mod; set => mod = value; }

        [HarmonyPatch("DrawChat")]
        [HarmonyPrefix]
        public static void DrawChatPrefix(bool drawingPlayerChat)
        {
            mod.ForTry(item => item.DrawChatPrefix(drawingPlayerChat));
        }

        [HarmonyPatch("DrawChat")]
        [HarmonyPostfix]
        public static void DrawChatPostfix(bool drawingPlayerChat)
        {
            mod.ForTry(item => item.DrawChatPostfix(drawingPlayerChat));
        }

        [HarmonyPatch("AddNewMessage")]
        [HarmonyPrefix]
        public static void AddNewMessagePrefix(ref string text, Color color, int widthLimitInPixels = -1)
        {
            string a1 = text;

            mod.ForTry(item => item.AddNewMessagePrefix(ref a1, color, widthLimitInPixels));

            text = a1;
        }
    }
}

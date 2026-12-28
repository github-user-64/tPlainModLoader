using HarmonyLib;
using Microsoft.Xna.Framework;
using System;
using tContentPatch.Utils;
using Terraria.GameContent.UI.Chat;

namespace tContentPatch.ModPatch
{
    [HarmonyPatch(typeof(RemadeChatMonitor))]
    internal class Patch_RemadeChatMonitor : PatchLoader<PatchRemadeChatMonitor>
    {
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
            foreach (PatchRemadeChatMonitor item in mod)
            {
                try
                {
                    item.AddNewMessagePrefix(ref text, color, widthLimitInPixels);
                }
                catch (Exception ex)
                {
                    OutputDebug.OutputException(ex);
                }
            }
        }
    }
}

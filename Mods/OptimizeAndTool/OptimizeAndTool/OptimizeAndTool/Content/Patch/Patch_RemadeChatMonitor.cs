using HarmonyLib;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using tContentPatch;
using Terraria.GameContent.UI.Chat;
using Terraria.UI.Chat;

namespace OptimizeAndTool.Content.Patch
{
    internal class Patch_RemadeChatMonitor : Mod
    {
        private const string patchId = "tPlainModLoader.Mod.OptimizeAndTool.RemadeChatMonitor";
        private Harmony harmony = null;

        private static List<ChatMessageContainer> __messages = null;
        public static List<ChatMessageContainer> _messages
        {
            get
            {
                if (__messages != null) return __messages;

                __messages = ReflectionHelp(nameof(_messages)) as List<ChatMessageContainer>;

                return __messages;
            }
        }
        private static int __showCount = 0;
        public static int _showCount
        {
            get
            {
                int? v = ReflectionHelp(nameof(_showCount)) as int?;
                if (v == null) return __showCount;
                __showCount = v.Value;

                return __showCount;
            }
        }
        private static int __startChatLine = 0;
        public static int _startChatLine
        {
            get
            {
                int? v = ReflectionHelp(nameof(_startChatLine)) as int?;
                if (v == null) return __startChatLine;
                __startChatLine = v.Value;

                return __startChatLine;
            }
        }

        private static object ReflectionHelp(string name)
        {
            Type type = typeof(RemadeChatMonitor);
            if (type == null) return null;

            System.Reflection.FieldInfo fieldInfo = type.GetField(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (fieldInfo == null) return null;

            return fieldInfo.GetValue(Terraria.Main.chatMonitor);
        }

        public override void AddPatch()
        {
            harmony = new Harmony(patchId);
            harmony.Patch(
                typeof(RemadeChatMonitor).GetMethod(nameof(RemadeChatMonitor.AddNewMessage)),
                prefix: new HarmonyMethod(typeof(Patch_RemadeChatMonitor).GetMethod(nameof(AddNewMessagePrefix))));
        }

        public override void Unload()
        {
            harmony?.UnpatchAll(patchId);
            harmony = null;
        }

        public static void AddNewMessagePrefix(ref string text, Color color, int widthLimitInPixels = -1)
        {
            try
            {
                CleanRepeatChat.OnAddNewMessage(ref text, color, widthLimitInPixels);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{nameof(Patch_RemadeChatMonitor)}.{nameof(AddNewMessagePrefix)}:{ex.Message}");
            }
        }
    }
}

using CommandHelp;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using tContentPatch.Command;
using tContentPatch.ModLoad;
using Terraria;

namespace tContentPatch
{
    public partial class ContentPatch
    {
        /// <summary>
        /// 加载器版本
        /// </summary>
        public readonly static string VersionTPlainModLoader = "1-beta19-t1.4.6.2";

        /// <summary/>
        public static bool Initialized { get; private set; } = false;
        /// <summary/>
        public static bool NoPublic = true;
        /// <summary/>
        public static bool IsDebug { get; protected set; } = false;
        /// <summary/>
        protected static ContentPatch Instance = null;
        /// <summary/>
        protected static Harmony harmony = null;

        /// <summary>
        /// 模组目录
        /// </summary>
        public static string ModDirectory { get; private set; } = null;
        /// <summary>
        /// 模组是否加载完成
        /// </summary>
        public static bool IsModLoaded => LoaderControl.IsLoaded;

        private static FieldInfo reflection_Terraria_Main_inRun = null;


        /// <summary>
        /// 不允许用正常方式创建
        /// </summary>
        private ContentPatch() { }


        /// <summary/>
        public bool CanInitialize()
        {
            if (Main.dedServ)
            {
                return Netplay.Disconnect == false;
            }
            else
            {
                //服务端的Main.instance被赋值前Main.dedServ会先为true
                if (Main.instance == null) return false;

                if (reflection_Terraria_Main_inRun == null)
                {
                    Type type = typeof(Main).BaseType;
                    reflection_Terraria_Main_inRun = type.GetField("inRun", BindingFlags.NonPublic | BindingFlags.Instance);

                }
                bool inRun = (bool)reflection_Terraria_Main_inRun.GetValue(Main.instance);

                return inRun;
            }
        }

        /// <summary>
        /// 返回复制的模组的列表, 加载失败时为<see langword="null"/>
        /// </summary>
        public static List<ModObject> GetModObjects()
        {
            List<ModObject> mos = LoaderControl.GetModObjects();
            if (mos == null) return null;

            List<ModObject> rmos = new List<ModObject>();

            foreach (ModObject mo in mos)
            {
                rmos.Add(ModObject.Copy(mo));
            }

            return rmos;
        }

        /// <summary>
        /// 输出到控制台和其它消息接收端
        /// </summary>
        public static void PrintTry(string s)
        {
            try
            {
                Console.WriteLine(s);
                MsgCommand.SendMsg(s);
                Content.Menus.CommandWindow.UICommandWindow.AddText(s);
            }
            catch { }
        }

        /// <summary>
        /// 用已有的指令列表运行指令, 包括模组
        /// </summary>
        public static void CommandRun(string command) => ProgramCommand.Run(command);

        /// <summary>
        /// 获取指令列表, 包括模组
        /// </summary>
        public static List<CommandObject> CommandGet() => ProgramCommand.GetCommands();
    }
}

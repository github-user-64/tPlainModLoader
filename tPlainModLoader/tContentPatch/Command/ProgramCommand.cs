using CommandHelp;
using System;
using System.Collections.Generic;
using tContentPatch.ModLoad;

namespace tContentPatch.Command
{
    internal class ProgramCommand
    {
        /// <summary>
        /// 用已有的指令列表运行指令, 包括模组
        /// </summary>
        public static void Run(string command)
        {
            List<CommandObject> cos = GetCommands();

            string msg = Utils.CommandRun(command, cos);
            if (msg == null) return;

            ContentPatch.PrintTry(msg);
        }

        /// <summary>
        /// 获取指令列表, 包括模组
        /// </summary>
        public static List<CommandObject> GetCommands()
        {
            List<CommandObject> cos = GetCommand();

            List<CommandObject> cosMod = GetModCommand();
            if (cosMod != null) cos.AddRange(cosMod);

            cos.Add(Utils.GetCO_OutputCOList(cos));

            return cos;
        }

        private static List<CommandObject> GetCommand()
        {
            List<CommandObject> cos = new List<CommandObject>();

            CommandObject console = new CommandObject("console");
            CommandMethod console_clear = new CommandMethod("clear");
            console_clear.Runing += args =>
            {
                tContentPatch.Utils.ConsoleUtils.Clear();
            };
            console.SubCommand.Add(console_clear);
            console.SubCommand.Add(Utils.GetCO_OutputCOList(console.SubCommand));
            cos.Add(console);

            CommandMethod mods = new CommandMethod("mods");
            mods.Runing += args =>
            {
                List<ModObject> mos = ContentPatch.GetModObjects();
                if (mos == null)
                {
                    ContentPatch.PrintTry("未加载");
                    return;
                }

                for (int i = 0; i < mos.Count; ++i) ContentPatch.PrintTry($"{i}:[{mos[i].info?.name ?? mos[i].config.key}]");
            };
            cos.Add(mods);

            return cos;
        }

        private static List<CommandObject> GetModCommand()
        {
            try
            {
                List<ModObject> mos = ContentPatch.GetModObjects();
                if (mos == null) return null;

                List<CommandObject> cos_mod = new List<CommandObject>();

                foreach (ModObject mo in mos)
                {
                    for (int i = 0; i < mo?.inheritance_mod?.Count; ++i)
                    {
                        List<CommandObject> cosMod = mo.inheritance_mod[i].GetCommands();
                        if (cosMod == null) continue;
                        cos_mod.AddRange(cosMod);
                    }
                }

                return cos_mod;
            }
            catch (Exception ex)
            {
                ContentPatch.PrintTry($"获取模组指令列表失败:{ex.Message}");
                return null;
            }
        }
    }
}

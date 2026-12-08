using CommandHelp;
using CommandHelp.Exceptions;
using System.Collections.Generic;

namespace tContentPatch.Command
{
    /// <summary>
    /// 指令工具
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// 运行指令
        /// </summary>
        /// <param name="command">一段指令</param>
        /// <param name="cos"></param>
        /// <returns>异常信息</returns>
        public static string CommandRun(string command, List<CommandObject> cos)
        {
            if (command == null) return "指令为null";
            CommandException ex = RunCommand.ParseRun(command, cos);

            if (ex == null) return null;

            string msg = tContentPatch.Utils.Command.Utils.GetTipExText(ex, command);

            return msg;
        }

        /// <summary/>
        public static CommandObject GetCO_OutputCOList(List<CommandObject> cos, string tip = null)
        {
            return new CommandPrintList(cos, tip, ContentPatch.PrintTry);
        }
    }
}

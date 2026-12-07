using CommandHelp;
using CommandHelp.Exceptions;
using System;
using System.Collections.Generic;

namespace tContentPatch.Utils.Command
{
    /// <summary>
    /// 指令提示
    /// </summary>
    public class CommandTip
    {
        /// <summary>
        /// 解析后的指令对象列表
        /// </summary>
        public List<CommandObject> ParsedCommands = null;
        /// <summary>
        /// 异常
        /// </summary>
        public CommandException Ex = null;

        /// <summary>
        /// 提示文本
        /// </summary>
        public string Tip = null;
        /// <summary>
        /// 提示异常文本
        /// </summary>
        public string TipEx = null;
        /// <summary>
        /// 补全指令
        /// </summary>
        public List<CommandObject> Complete = null;

        /// <summary>
        /// 是指令缺失
        /// </summary>
        public virtual bool IsCommandLack => Ex as CommandLackException != null || Ex?.InnerException as CommandLackException != null;

        /// <exception cref="Exception"></exception>
        public CommandTip(string command, List<CommandObject> cos)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (cos == null) throw new ArgumentNullException(nameof(cos));

            Initialize(command, cos);
        }

        /// <exception cref="Exception"></exception>
        protected virtual void Initialize(string command, List<CommandObject> cos)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (cos == null) throw new ArgumentNullException(nameof(cos));

            (List<CommandObject> cos, CommandException cex) v = ParseCommand.Parse(command, cos);
            ParsedCommands = v.cos;
            Ex = v.cex;

            Complete = GetComplete(this, command, cos);

            Tip = GetTipText(Complete);
            TipEx = GetTipExText(this, command);
        }

        /// <summary>
        /// <see cref="Utils.GetComplete(CommandTip, string, List{CommandObject})"/>
        /// </summary>
        protected virtual List<CommandObject> GetComplete(CommandTip tip, string command, List<CommandObject> def = null) => Utils.GetComplete(tip, command, def);

        /// <summary>
        /// <see cref="Utils.GetTipText(List{CommandObject})"/>
        /// </summary>
        protected virtual string GetTipText(List<CommandObject> subs) => Utils.GetTipText(subs);

        /// <summary>
        /// <see cref="Utils.GetTipExText(CommandTip, string)"/>
        /// </summary>
        protected virtual string GetTipExText(CommandTip tip, string command) => Utils.GetTipExText(tip, command);
    }
}

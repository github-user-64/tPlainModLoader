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
        /// 原指令
        /// </summary>
        public string OriginCommand = null;
        /// <summary>
        /// 解析后的指令对象列表
        /// </summary>
        public List<CommandObject> ParsedCommands = null;
        /// <summary>
        /// 异常
        /// </summary>
        public CommandException Ex = null;

        /// <summary>
        /// 补全指令
        /// </summary>
        public List<CommandObject> Complete = null;
        /// <summary>
        /// 提示文本
        /// </summary>
        public string Tip = null;
        /// <summary>
        /// 提示异常文本
        /// </summary>
        public string TipEx = null;

        /// <summary>
        /// 是指令缺失
        /// </summary>
        public virtual bool IsCommandLack => Ex as CommandLackException != null || Ex?.InnerException as CommandLackException != null;

        /// <summary/>
        public CommandTip() { }
        /// <exception cref="ArgumentNullException"></exception>
        public CommandTip(string command, List<CommandObject> cos)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (cos == null) throw new ArgumentNullException(nameof(cos));

            InitializeParse(command, cos);
        }

        /// <exception cref="ArgumentNullException"></exception>
        protected virtual void InitializeParse(string command, List<CommandObject> cos)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (cos == null) throw new ArgumentNullException(nameof(cos));

            OriginCommand = command;

            (List<CommandObject> cos, CommandException cex) v = ParseCommand.Parse(OriginCommand, cos);
            ParsedCommands = v.cos;
            Ex = v.cex;

            Complete = GetComplete(OriginCommand, cos);

            Tip = GetTipText(Complete);
            TipEx = GetTipExText(OriginCommand);
        }

        /// <summary>
        /// <see cref="Utils.GetComplete(CommandTip, string, List{CommandObject})"/>
        /// </summary>
        protected virtual List<CommandObject> GetComplete(string command, List<CommandObject> def = null)
        {
            return Utils.GetComplete(this, command, def);
        }

        /// <summary>
        /// <see cref="Utils.GetTipText(List{CommandObject})"/>
        /// </summary>
        protected virtual string GetTipText(List<CommandObject> subs) => Utils.GetTipText(subs);

        /// <summary>
        /// <see cref="Utils.GetTipExText(CommandException, string)"/><para/>
        /// <see cref="Ex"/>为<see langword="null"/>时返回<see langword="null"/>
        /// </summary>
        protected virtual string GetTipExText(string command)
        {
            if (Ex == null) return null;

            return Utils.GetTipExText(Ex, command);
        }
    }
}

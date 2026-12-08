using CommandHelp;
using CommandHelp.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace tContentPatch.Utils.Command
{
    /// <summary>
    /// 指令工具
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// 获取指令异常提示文本
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public static string GetTipExText(CommandException ex, string command)
        {
            if (ex == null) throw new ArgumentNullException(nameof(ex));
            if (command == null) throw new ArgumentNullException(nameof(command));

            string text = null;

            if (ex as CommandLackException != null || ex.InnerException as CommandLackException != null)
            {
                try
                {
                    text = "指令缺失";
                    if (ex.Line > -1) text += $", 位于: {command.Substring(0, ex.Line)}<";
                }
                catch { }
            }
            else if (ex as CommandParseException != null || ex.InnerException as CommandParseException != null)
            {
                try
                {
                    text = "指令错误";
                    if (ex.Line > -1) text += $", 位于: {command.Substring(0, ex.Line)}>{command.Substring(ex.Line).TrimStart()}<";
                    if (ex.ExceptionCommand != null) text += $"\n错误的指令:>{ex.ExceptionCommand.TrimStart()}<";
                }
                catch { }
            }
            else
            {
                try
                {
                    text = "指令错误";
                    if (ex.Line > -1) text += $", 位于: {command.Substring(0, ex.Line)}>{command.Substring(ex.Line).TrimStart()}<";
                    if (ex.ExceptionMessage != null) text += $"\n{ex.ExceptionMessage}";
                }
                catch { }
            }

            return text;
        }

        /// <summary>
        /// 获取<see cref="CommandTip.ParsedCommands"/>中用于展示子指令的指令对象<br/>
        /// <see cref="CommandTip.ParsedCommands"/>为<see langword="null"/>或数量小于<see langword="1"/>时返回<see langword="null"/><br/>
        /// 没有符合的条件返回<see langword="null"/><para/>
        /// 条件:<br/>
        /// 1:指令缺失时, <paramref name="command"/>最后为空格<br/>
        /// 2:指令异常时, <see cref="CommandException.ExceptionCommand"/>不为空字符串<br/>
        /// 3:没异常时, 无条件. 如果<paramref name="command"/>最后为空格则往前找<see cref="CommandValue.IsDefault"/>不为<see langword="true"/>的指令对象<br/>
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public static CommandObject GetTipCommandObject(CommandTip tip, string command)
        {
            if (tip == null) throw new ArgumentNullException(nameof(tip));
            if (command == null) throw new ArgumentNullException(nameof(command));

            List<CommandObject> cos = tip.ParsedCommands;
            if (cos?.Count > 0 != true) return null;

            CommandObject c = cos.LastOrDefault();
            bool isEndSpace = command.Length > 0 == true && command[command.Length - 1] == ' ';

            if (tip.IsCommandLack)//指令缺失
            {
                if (isEndSpace != true) return null;
            }
            else if (tip.Ex != null)//指令异常
            {
                int exCmdLen = tip.Ex.ExceptionCommand?.TrimStart().Length ?? 0;
                if (exCmdLen < 1) return null;
            }
            else if (isEndSpace == true)//没异常, 最后是空格
            {
                for (int i = cos.Count - 1; i > -1; --i)
                {
                    c = cos[i];

                    if ((c as CommandValue)?.IsDefault != true) break;//IsDefault不为true
                }
            }

            return c;
        }

        /// <summary>
        /// 获取补全指令<br/>
        /// <see cref="CommandTip.ParsedCommands"/>为<see langword="null"/>或小于<see langword="1"/>时返回<paramref name="def"/><br/>
        /// 不会返回<see langword="null"/>
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public static List<CommandObject> GetComplete(CommandTip tip, string command, List<CommandObject> def = null)
        {
            if (tip == null) throw new ArgumentNullException(nameof(tip));
            if (command == null) throw new ArgumentNullException(nameof(command));

            if (tip.ParsedCommands?.Count > 0 != true) return def ?? new List<CommandObject>();

            CommandObject tipco = GetTipCommandObject(tip, command);

            return tipco?.SubCommand ?? new List<CommandObject>();
        }

        /// <summary>
        /// 获取补全提示文本<br/>
        /// 没有可用补全时返回<see langword="null"/>
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public static string GetTipText(List<CommandObject> subs)
        {
            if (subs == null) throw new ArgumentNullException(nameof(subs));

            if (subs.Count < 1) return null;

            string text = string.Empty;
            char n = '\n';

            foreach (CommandObject sub in subs)
            {
                if (sub == null) continue;

                string isVariable = (sub as CommandValue)?.IsVariable == true ? "(可不填)" : string.Empty;

                if (sub is CommandeEnum ce)//处理枚举
                {
                    for (int i = 0; i < ce.Enums.Length; ++i)
                    {
                        text += $"{n}>{ce.Enums[i]}";

                        if (i < ce.TipTexts?.Length) text += $"//{ce.TipTexts[i]}{isVariable}";
                    }
                }
                else
                {
                    text += $"{n}>{sub.Text}";

                    if (sub.TipText != null) text += $"//{sub.TipText}{isVariable}";
                }
            }

            text = text.TrimStart(n);

            return text.Length > 0 ? text : null;
        }

        /// <summary>
        /// 获取补全提示文本<br/>
        /// 没有可用补全时返回<see langword="null"/><br/>
        /// <see cref="CommandTip.ParsedCommands"/>小于<see langword="1"/>时使用<paramref name="def"/>
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public static string GetTipText(CommandTip tip, string command, List<CommandObject> def = null)
        {
            if (tip == null) throw new ArgumentNullException(nameof(tip));
            if (command == null) throw new ArgumentNullException(nameof(command));

            List<CommandObject> subs = GetComplete(tip, command, def);

            return GetTipText(subs);
        }
    }
}

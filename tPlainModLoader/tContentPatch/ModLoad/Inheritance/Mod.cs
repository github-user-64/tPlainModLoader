using CommandHelp;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using tContentPatch.ModLoad;
using Terraria.UI;

namespace tContentPatch
{
    /// <summary/>
    public abstract class Mod : ModType
    {
        /// <summary>
        /// 注意! 如果使用了该方法修补内容并要重新加载模组时, 建议直接重启tPlainModLoader<para/>
        /// 添加修补<br/>
        /// 修补方法的详细方式请访问<para/>
        /// <a href="https://harmony.pardeike.net/articles/intro.html"/><para/>
        /// <a href="https://harmony.pardeike.net"/><para/>
        /// <a href="https://github.com/pardeike/Harmony/wiki"/></summary>
        public virtual void AddPatch() { }
        /// <summary>
        /// 在<see cref="ModType.Loaded"/>后进行修补
        /// </summary>
        public virtual void LoadedAddPatch() { }
        /// <summary>
        /// 获取指令用于添加指令<para/>
        /// <see cref="CommandHelp"/>项目地址<a href="https://github.com/github-user-64/CommandHelp"/>
        /// </summary>
        public virtual List<CommandObject> GetCommands() => null;
        /// <summary>
        /// 获取用于显示版本号的UI
        /// </summary>
        public virtual UIElement GetVersionNumberUI(Func<Color> menuColor, Func<Color> textColor) => null;
    }
}

using System;
using System.Collections.Generic;
using System.Reflection;
using tContentPatch.Content;
using Terraria;
using Terraria.UI;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 游戏内容加载器
    /// </summary>
    internal class GameContentLoader : LoaderTemplate
    {
        /// <exception cref="ArgumentNullException"></exception>
        public GameContentLoader(Loader child) : base(child) { }

        /// <exception cref="Exception"></exception>
        protected override List<ModObject> OnChildLoaded(List<ModObject> mos)
        {
            Initialize_SetupDrawInterfaceLayers();
            CheckLoadCancel();

            Initialize_VersionNumberUI();
            CheckLoadCancel();

            return mos;
        }

        /// <exception cref="Exception"></exception>
        protected override void OnUnload()
        {
            TitleInfo.Clear();
            Set_needToSetupDrawInterfaceLayers(false);
        }

        /// <exception cref="Exception"></exception>
        protected virtual void Set_needToSetupDrawInterfaceLayers(bool v)
        {
            FieldInfo fi = typeof(Main).GetField("_needToSetupDrawInterfaceLayers", BindingFlags.NonPublic | BindingFlags.Instance);
            fi.SetValue(Main.instance, v);
        }

        /// <exception cref="Exception"></exception>
        protected virtual void Initialize_SetupDrawInterfaceLayers()
        {
            if (Main.dedServ != false) return;
            ProgressReset("初始化UI", 1);

            Set_needToSetupDrawInterfaceLayers(true);

            ProgressNext();
        }

        /// <exception cref="Exception"></exception>
        protected virtual void Initialize_VersionNumberUI()
        {
            if (Main.dedServ != false) return;
            ProgressReset("初始化版本号UI", ModInstances<Mod>.Count);

            List<UIElement> list = new List<UIElement>();

            ModInstances<Mod>.For(i =>
            {
                UIElement ui = i.GetVersionNumberUI(TitleInfo.GetMenuColor, TitleInfo.GetTextColor);

                if (ui != null) list.Add(ui);

                ProgressNext();
            });

            TitleInfo.Add(list);
        }
    }
}

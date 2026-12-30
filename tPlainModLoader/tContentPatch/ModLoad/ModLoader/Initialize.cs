using System;
using System.Collections.Generic;
using System.Reflection;
using tContentPatch.Content;
using Terraria;
using Terraria.UI;

namespace tContentPatch.ModLoad
{
    internal partial class ModLoader
    {
        private void ProgressReset(string text, int max = 1)
        {
            progressV = 0;
            progressMax = max < 1 ? 1 : max;
            stateText = text ?? string.Empty;
        }

        private void ProgressNext()
        {
            if (progressV + 1 <= progressMax) ++progressV;
        }

        private void ModAction(ModType mod, string text, Action action)
        {
            CheckLoadCancel();

            stateText = $"{text}:{mod.Mod.DisplayName}";

            action();

            ProgressNext();
        }

        private void ModFor<T>(string text, Action<T> action) where T : ModType
        {
            ProgressReset(text, ModInstances<T>.Count);

            ModInstances<T>.For(i => ModAction(i, text, () => action(i)));
        }
        private void ModFor(string text, Action<ModType> action)
        {
            ProgressReset(text, ModInstances.AllCount);

            ModInstances.For(i => ModAction(i, text, () => action(i)));
        }

        private void Initialize_Mod()
        {
            ProgressReset("加载模组");

            //状态文本:模组自己处理的把"模组"放在前面

            ModFor<Mod>("模组修补", i => i.AddPatch());

            ModFor<ModNetPacket>("注册网络包", i => Content.Network.ModNetworkPacket.Register(i));

            ModFor("模组加载", i => i.Load());

            ModFor<ModSetting>("模组加载设置", i => LoadModSet(i));

            ProgressReset("添加修补", 1);
            ModInstances.LoadPatch();
            ProgressNext();

            ModFor("模组初始化", i => i.Initialize());

            ModFor("模组加载完成", i => i.Loaded());
        }

        private void Initialize_SetupDrawInterfaceLayers()
        {
            ProgressReset("初始化UI");

            FieldInfo fi = typeof(Main).GetField("_needToSetupDrawInterfaceLayers", BindingFlags.NonPublic | BindingFlags.Instance);
            fi.SetValue(Main.instance, true);

            ProgressNext();
        }

        private void Initialize_VersionNumberUI()
        {
            ProgressReset("初始化版本号UI", ModInstances<Mod>.Count);

            if (Main.dedServ != false) return;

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

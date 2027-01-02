using System;
using System.Collections.Generic;
using tContentPatch.Utils;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 模组加载器
    /// </summary>
    internal class ModLoader : LoaderTemplate
    {
        /// <exception cref="ArgumentNullException"></exception>
        public ModLoader(Loader child) : base(child) { }

        /// <exception cref="Exception"></exception>
        protected override List<ModObject> OnChildLoaded(List<ModObject> mos)
        {
            LoadMod();
            CheckLoadCancel();

            return mos;
        }

        /// <exception cref="Exception"></exception>
        protected override void OnUnload()
        {
            ProgressReset("卸载", ModInstances.AllCount);

            ModInstances.ForReverse(i =>
            {
                ProgressText($"模组卸载:{i.MO.DisplayName}");

                try
                {
                    i.Unload();
                }
                catch (Exception ex)
                {
                    Log.Add($"卸载失败:[{i?.MO?.DisplayName}]:{ex}");
                    throw ex;
                }

                ProgressNext();
            });

            //

            ProgressReset("清理", 1);

            ModInstances.UnloadPatch();

            Content.Network.ModNetworkPacket.Clear();

            ProgressNext();
        }

        private void ModAction(ModType mod, string text, Action action)
        {
            ProgressText($"{text}:{mod.MO.DisplayName}");

            try
            {
                action();
            }
            catch (Exception ex)
            {
                throw new Exception($"加载失败:{text}:[{mod?.MO?.DisplayName}]:[{mod?.GetType()}]", ex);
            }

            CheckLoadCancel();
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

        protected virtual void LoadMod()
        {
            ProgressReset("加载模组");

            //状态文本:模组自己处理的把"模组"放在前面

            ModFor<Mod>("模组修补", i => i.AddPatch());

            ModFor<ModNetPacket>("注册网络包", i => Content.Network.ModNetworkPacket.Register(i));

            ModFor("模组加载", i => i.Load());

            ModFor<ModSetting>("模组加载设置", i => i.ReadLoad());

            ModFor("模组初始化", i => i.Initialize());

            ProgressReset("添加修补", 1);
            ModInstances.LoadPatch();
            ProgressNext();

            ModFor("模组加载完成", i => i.Loaded());

            ModFor<Mod>("模组最后修补", i => i.LoadedAddPatch());
        }
    }
}

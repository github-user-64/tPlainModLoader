using System;
using System.Collections.Generic;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 有子加载器的加载器的模板
    /// </summary>
    internal abstract class LoaderTemplate : Loader
    {
        protected readonly Loader Child = null;

        /// <exception cref="ArgumentNullException"></exception>
        public LoaderTemplate(Loader child)
        {
            Child = child ?? throw new ArgumentNullException(nameof(child));

            SetState(v => LoadState.CanLoad);
        }

        /// <summary>
        /// 调用<see cref="Child"/>再调用<see cref="OnChildLoaded(List{ModObject})"/>
        /// </summary>
        /// <returns></returns>
        protected override List<ModObject> OnLoad()
        {
            List<ModObject> mos = Child.Load();
            CheckLoadCancel();

            return OnChildLoaded(mos);
        }

        protected virtual List<ModObject> OnChildLoaded(List<ModObject> mos) => mos;

        /// <summary>
        /// 先卸载自己再卸载<see cref="Child"/>
        /// </summary>
        public override void Unload()
        {
            base.Unload();

            Child.Unload();
        }

        /// <summary>
        /// 先取消自己再取消<see cref="Child"/>
        /// </summary>
        public override void CancelLoad()
        {
            base.CancelLoad();

            Child.CancelLoad();
        }

        /// <summary>
        /// <see cref="Child"/>的<see cref="Loader.IsRuning"/>为<see langword="true"/>时调用<see cref="Child"/>
        /// </summary>
        public override void ProgressGet(out int val, out int max, out string text)
        {
            if (Child.IsRuning) Child.ProgressGet(out val, out max, out text);
            else base.ProgressGet(out val, out max, out text);
        }
    }
}

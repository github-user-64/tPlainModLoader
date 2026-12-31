using System;
using System.Collections.Generic;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 加载拦截器
    /// </summary>
    internal class LoadInterceptor : LoaderTemplate
    {
        public Action<List<ModObject>> OnLoaded = null;
        public Action<Exception> OnLoadException = null;

        public override bool IsRuning => Child.IsRuning;

        /// <exception cref="ArgumentNullException"></exception>
        public LoadInterceptor(Loader child) : base(child) { }

        /// <exception cref="Exception"></exception>
        protected override List<ModObject> OnLoad()
        {
            try
            {
                return OnChildLoaded(Child.Load());
            }
            catch (Exception ex)
            {
                OnLoadException?.Invoke(ex);
                throw ex;
            }
        }

        protected override List<ModObject> OnChildLoaded(List<ModObject> mos)
        {
            OnLoaded?.Invoke(mos);

            return mos;
        }

        public override void Unload() => Child.Unload();
        public override void ProgressGet(out int val, out int max, out string text) => Child.ProgressGet(out val, out max, out text);
    }
}

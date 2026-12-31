using System;
using System.Collections.Generic;

namespace tContentPatch.ModLoad
{
    internal class Intercept : Loader
    {
        public Action<List<ModObject>> OnLoaded = null;
        public Action<Exception> OnLoadException = null;
        private Loader ml = null;
        private List<ModObject> mos = null;

        public Intercept(Loader ml)
        {
            this.ml = ml;
        }

        public List<ModObject> Load()
        {
            try
            {
                mos = ml.Load();
            }
            catch (Exception ex)
            {
                OnLoadException?.Invoke(ex);
                throw ex;
            }
            OnLoaded?.Invoke(mos);
            return mos;
        }

        public void Unload() => ml.Unload();

        public void CancelLoad() => ml.CancelLoad();

        public string GetTip() => ml.ProgressGet();

        public bool IsLoading() => ml.IsLoading();

        public void ProgressBar(out int val, out int max) => ml.ProgressGet(out val, out max);
    }
}

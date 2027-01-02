using System;
using System.Collections.Generic;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 实例加载器
    /// </summary>
    internal class InstanceLoader : LoaderTemplate
    {
        public Action<List<ModObject>> OnLoaded = null;

        /// <exception cref="ArgumentNullException"></exception>
        public InstanceLoader(Loader child) : base(child) { }

        /// <exception cref="Exception"></exception>
        protected override List<ModObject> OnChildLoaded(List<ModObject> mos)
        {
            CreateModInstances(mos);
            CheckLoadCancel();

            OnLoaded?.Invoke(mos);

            return mos;
        }

        /// <exception cref="Exception"></exception>
        protected virtual void CreateModInstances(List<ModObject> mos)
        {
            ProgressReset("创建模组实例", mos.Count);

            foreach (ModObject mo in mos)
            {
                if (mo.assembly == null) continue;

                ProgressText($"创建模组实例:{mo.DisplayName}");

                ModInstances.TypeFor(type =>
                {
                    CheckLoadCancel();

                    try
                    {
                        List<ModType> objs = LoaderUtils.CreateInstance(type, mo.assembly);
                        if (objs == null) return;

                        foreach (ModType obj in objs) obj.MO = mo;

                        ModInstances.Register(type, objs);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"创建模组实例失败:[{mo.DisplayName}]:[{type}]", ex);
                    }
                });

                ProgressNext();
            }
        }
    }
}

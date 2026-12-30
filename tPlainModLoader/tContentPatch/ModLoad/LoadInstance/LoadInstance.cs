using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace tContentPatch.ModLoad
{
    internal partial class LoadInstance
    {
        private readonly IModLoader loadAssembly = null;

        private bool isCancel = false;
        private LoadState state = LoadState.None;

        private string stateText = string.Empty;
        private int progressV = 0;
        private int progressMax = 0;

        public LoadInstance(IModLoader loadAssembly)
        {
            if (loadAssembly == null) throw new ArgumentNullException(nameof(loadAssembly));
            this.loadAssembly = loadAssembly;
        }

        private void CreateModInstance(List<ModObject> mos)
        {
            progressV = 0;
            progressMax = mos.Count;
            stateText = "创建模组实例";

            foreach (ModObject mo in mos)
            {
                if (mo.assembly == null) continue;

                stateText = $"创建模组实例:{mo.info?.name ?? mo.config.key}";

                ModInstances.TypeFor(type =>
                {
                    CheckLoadCancel();

                    try
                    {
                        List<ModType> objs = LoaderUtils.CreateInstance(type, mo.assembly);
                        if (objs == null) return;

                        foreach (ModType obj in objs) obj.Mod = mo;

                        ModInstances.Register(type, objs);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"创建模组实例失败:{stateText}", ex);
                    }
                });

                ++progressV;
            }
        }

        private void CheckLoadCancel()
        {
            if (isCancel) throw new TaskCanceledException();
        }
    }
}

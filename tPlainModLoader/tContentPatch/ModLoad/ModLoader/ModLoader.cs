using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using tContentPatch.Patch;

namespace tContentPatch.ModLoad
{
    internal partial class ModLoader
    {
        private readonly IModLoader loadInstance = null;
        private readonly string patchId = null;
        private readonly IAddPatch modPatch = null;
        private List<ModObject> modObjects = null;

        private bool isCancel = false;
        private LoadState state = LoadState.None;

        private string stateText = string.Empty;
        private int progressV = 0;
        private int progressMax = 0;

        public ModLoader(IModLoader loadInstance, string patchId)
        {
            if (loadInstance == null) throw new ArgumentNullException(nameof(loadInstance));
            if (patchId == null) throw new ArgumentNullException(nameof(patchId));
            this.loadInstance = loadInstance;
            this.patchId = patchId;

            modPatch = new AddPatch(this.patchId);
        }

        private void UnloadMod(List<ModObject> mods)
        {
            progressV = 0;
            progressMax = (mods?.Count ?? 0) + 1;
            stateText = "卸载";

            try
            {
                if (mods != null)
                {
                    foreach (ModObject mo in mods)
                    {
                        stateText = $"卸载模组:{GetModName(mo)}";

                        Utils.ForHelp(mo.inheritance_mod, item => item.Unload(), mo, "卸载模组时失败:[{0}]:{1}");

                        ++progressV;
                    }
                }
            }
            finally
            {
                progressV = 0;
                progressMax = 1;
                stateText = "清理";

                Content.TitleInfo.Clear();

                Content.Network.ModNetworkPacket.Clear();

                ContentPatch.typePatch.ClearAllPatch();
                PatchUtil.ClearPathc(patchId);

                tContentPatch.Utils.AssemblyResource.Reset();

                ++progressV;
            }
        }

        private void CheckLoadCancel()
        {
            if (isCancel) throw new TaskCanceledException();
        }

        private void LoadModSet(ModObject mo, ModSetting ms)
        {
            ms.Load(ms.Read());
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace tContentPatch.ModLoad
{
    internal partial class ModLoader
    {
        private readonly IModLoader loadInstance = null;
        private List<ModObject> modObjects = null;

        private bool isCancel = false;
        private LoadState state = LoadState.None;

        private string stateText = string.Empty;
        private int progressV = 0;
        private int progressMax = 0;

        public ModLoader(IModLoader loadInstance)
        {
            if (loadInstance == null) throw new ArgumentNullException(nameof(loadInstance));
            this.loadInstance = loadInstance;
        }

        private void UnloadMod(List<ModObject> mods)
        {
            progressV = 0;
            progressMax = ModInstances.AllCount;
            stateText = "卸载";

            try
            {
                ModInstances.ForReverse(i =>
                {
                    stateText = $"模组卸载:{i.Mod.DisplayName}";

                    i.Unload();

                    ++progressV;
                });
            }
            finally
            {
                progressV = 0;
                progressMax = 1;
                stateText = "清理";

                ModInstances.UnloadPatch();

                Content.TitleInfo.Clear();

                Content.Network.ModNetworkPacket.Clear();

                tContentPatch.Utils.AssemblyResource.Reset();

                ++progressV;
            }
        }

        private void CheckLoadCancel()
        {
            if (isCancel) throw new TaskCanceledException();
        }

        private void LoadModSet(ModSetting ms)
        {
            ms.Load(ms.Read());
        }
    }
}

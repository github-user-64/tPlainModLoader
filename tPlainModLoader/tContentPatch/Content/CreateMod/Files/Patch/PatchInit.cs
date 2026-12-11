using HarmonyLib;
using tContentPatch;
using tContentPatch.Patch;

namespace {{ModName}}.Patch
{
    /// <summary>
    /// 初始化修补
    /// </summary>
    internal class PatchInit : Mod
    {
        private const string patchId = "tPlainModLoader.Mod.{{ModName}}";//修补的id, 写啥都行
        private Harmony harmony = null;

        public override void AddPatch(IAddPatch addPatch)
        {
            //被注释掉了, 如果需要修补就取消注释
            //harmony = new Harmony(patchId);
            //harmony.PatchAll();//修补全部
        }

        public override void Unload()
        {
            harmony?.UnpatchAll(patchId);//卸载修补
            harmony = null;
        }
    }
}

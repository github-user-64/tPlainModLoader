using HarmonyLib;
using tContentPatch;

namespace SundryTool
{
    internal class PatchInit : Mod
    {
        public const string PatchId = "tPlainModLoader.Mod.SundryTool.GamePatch";//修补的id
        protected Harmony harmony = null;

        public override void AddPatch()//添加修补
        {
            harmony = new Harmony(PatchId);
            harmony.PatchAll();//修补全部
        }

        public override void Unload()
        {
            harmony?.UnpatchAll(PatchId);//卸载修补
            harmony = null;
        }
    }
}

using HarmonyLib;
using Terraria;

namespace tContentPatch.ModPatch
{
    [HarmonyPatch(typeof(Terraria.IO.WorldFile))]
    internal class Patch_WorldFile : PatchLoader<PatchWorldFile>
    {
        public static PatchWorldFile[] mod = null;
        protected override PatchWorldFile[] Patchs { get => mod; set => mod = value; }

        [HarmonyPatch("_SaveWorld")]
        [HarmonyPrefix]
        public static void SaveWorldPrefix(bool useCloudSaving, bool resetTime, bool useTemps, bool canBeSkipped)
        {
            if (Main.netMode != 0 && Main.dedServ == false) return;

            mod.ForTry(item => item.SaveWorldPrefix(useCloudSaving, resetTime, useTemps, canBeSkipped));
        }

        [HarmonyPatch("_SaveWorld")]
        [HarmonyPostfix]
        public static void SaveWorldPostfix(bool useCloudSaving, bool resetTime, bool useTemps, bool canBeSkipped)
        {
            if (Main.netMode != 0 && Main.dedServ == false) return;

            mod.ForTry(item => item.SaveWorldPostfix(useCloudSaving, resetTime, useTemps, canBeSkipped));
        }
    }
}

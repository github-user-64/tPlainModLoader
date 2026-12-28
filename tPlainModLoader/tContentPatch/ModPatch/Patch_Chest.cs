using HarmonyLib;
using Terraria;

namespace tContentPatch.ModPatch
{
    [HarmonyPatch(typeof(Chest))]
    internal class Patch_Chest : PatchLoader<PatchChest>
    {
        [HarmonyPatch("SetupShop")]
        [HarmonyPostfix]
        public static void SetupShopPostfix(Chest __instance, int type)
        {
            mod.ForTry(item => item.SetupShop(__instance, type));
        }
    }
}

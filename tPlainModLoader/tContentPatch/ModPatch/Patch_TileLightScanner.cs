using HarmonyLib;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Light;
using Terraria.Utilities;

namespace tContentPatch.ModPatch
{
    [HarmonyPatch(typeof(TileLightScanner))]
    internal class Patch_TileLightScanner : PatchLoader<PatchTileLightScanner>
    {
        public static PatchTileLightScanner[] mod = null;
        protected override PatchTileLightScanner[] Patchs { get => mod; set => mod = value; }

        [HarmonyPatch("ApplyTileLight")]
        [HarmonyPrefix]
        public static void ApplyTileLightPrefix(Tile tile, int x, int y, ref FastRandom localRandom, ref Vector3 lightColor)
        {
            FastRandom a1 = localRandom;
            Vector3 a2 = lightColor;

            mod.ForTry(item => item.ApplyTileLightPrefix(tile, x, y, ref a1, ref a2));

            localRandom = a1;
            lightColor = a2;
        }

        [HarmonyPatch(nameof(TileLightScanner.GetTileLight))]
        [HarmonyPostfix]
        private static void GetTileLightPostfix(int x, int y, ref Vector3 outputColor)
        {
            Vector3 a1 = outputColor;

            mod.ForTry(item => item.GetTileLightPostfix(x, y, ref a1));

            outputColor = a1;
        }
    }
}

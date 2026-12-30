using HarmonyLib;
using Terraria;

namespace tContentPatch.ModPatch
{
    [HarmonyPatch(typeof(RemoteClient))]
    internal class Patch_RemoteClient : PatchLoader<PatchRemoteClient>
    {
        public static PatchRemoteClient[] mod = null;
        protected override PatchRemoteClient[] Patchs { get => mod; set => mod = value; }

        [HarmonyPatch("Reset")]
        [HarmonyPrefix]
        public static void ResetPrefix(RemoteClient __instance)
        {
            mod.ForTry(item => item.ResetPrefix(__instance));
        }
    }
}

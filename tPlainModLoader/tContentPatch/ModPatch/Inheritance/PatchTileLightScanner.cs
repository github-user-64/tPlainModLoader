using Microsoft.Xna.Framework;
using tContentPatch.ModLoad;
using Terraria;
using Terraria.Utilities;

namespace tContentPatch
{
    /// <summary/>
    public abstract class PatchTileLightScanner : ModType
    {
        /// <summary/>
        public virtual void ApplyTileLightPrefix(Tile tile, int x, int y, ref FastRandom localRandom, ref Vector3 lightColor) { }
        /// <summary/>
        public virtual void GetTileLightPostfix(int x, int y, ref Vector3 outputColor) { }
    }
}

using tContentPatch.ModLoad;
using Terraria;

namespace tContentPatch
{
    /// <summary/>
    public abstract class PatchChest : ModType
    {
        /// <summary>
        /// 设置商店时, <paramref name="type"/>是商店类型
        /// </summary>
        public virtual void SetupShop(Chest This, int type) { }
    }
}

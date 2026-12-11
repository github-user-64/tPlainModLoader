using tContentPatch;
using tContentPatch.ModLoad;

namespace {{ModName}}
{
    /// <summary>
    /// 原版游戏的ReLogic.dll文件无法直接引用, 可以用tModLoader那的dll替代<br/>
    /// 或者反编译Terraria.exe的资源拿到<br/>
    /// 修改引用位置只需在ConfigPublic.targets文件中修改DllReLogic的值即可<para/>
    /// 如果解决方案已打开则需要重新打开才生效
    /// </summary>
    internal class ThisMod : Mod
    {
        public static ModObject mo = null;

        public override void Load(ModObject mo)
        {
            ThisMod.mo = mo;
        }
    }
}

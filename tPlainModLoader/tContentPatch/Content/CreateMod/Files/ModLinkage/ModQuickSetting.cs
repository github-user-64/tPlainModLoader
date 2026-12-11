using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Linq;
using System.Reflection;
using tContentPatch;
using tContentPatch.Content.UI.Item1;
using Terraria;
using Terraria.GameContent.UI.Elements;

namespace {{ModName}}.ModLinkage
{
    /// <summary>
    /// 联动快速设置
    /// </summary>
    internal class ModQuickSetting : Mod
    {
        /// <summary>
        /// 是否联动
        /// </summary>
        public static bool IsLinkage = true;

        public override void Loaded()
        {
            if (Main.dedServ) return;
            if (IsLinkage != true) return;

            MethodInfo add =
                //拿到所有模组对象
                ContentPatch.GetModObjects()
                //拿到快速设置的ModObject
                ?.FirstOrDefault(i => i.assembly?.GetName().Name == "QuickSetting")
                //找到Type
                ?.assembly?.GetType("QuickSetting.QuickSetting.QuickSetting")
                //找到添加UI的方法
                ?.GetMethod("AddItem", BindingFlags.Static | BindingFlags.Public);

            if (add == null) return;//找不到

            Texture2D img = Main.Assets.Request<Texture2D>("Images/Item_1", AssetRequestMode.ImmediateLoad).Value;

            //创建UI
            UIItem item = new UIItem(img, "联动");
            UIText text = new UIText("这文本可太文本了", large: true);

            //调用添加UI的方法
            add.Invoke(null, new object[] { img, "添添又加加", item });
            add.Invoke(null, new object[] { img, "添添又加加", text });
        }
    }
}

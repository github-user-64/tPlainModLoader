using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Linq;
using System.Reflection;
using tContentPatch;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;

namespace {{ModName}}.ModLinkage
{
    /// <summary>
    /// 联动快速按钮
    /// </summary>
    internal class ModQuickButton : Mod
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
                //拿到快速按钮的ModObject
                ?.FirstOrDefault(i => i.assembly?.GetName().Name == "QuickButton")
                //找到Type
                ?.assembly?.GetType("QuickButton.QuickButton.QuickButton")
                //找到添加按钮的方法
                ?.GetMethod("Add", BindingFlags.Static | BindingFlags.Public);

            if (add == null) return;//找不到

            //创建一个按钮
            UIImage button = new UIImage(Main.Assets.Request<Texture2D>("Images/Item_1", AssetRequestMode.ImmediateLoad));
            button.Width.Set(32f, 0f);
            button.Height.Set(32f, 0f);
            button.ScaleToFit = true;
            button.OnUpdate += _ =>
            {
                if (button.IsMouseHovering) Main.instance.MouseText("按钮");
            };
            button.OnLeftClick += (e, s) =>
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                ModifyInterfaceLayers.SwitchWindow();//开关窗口
            };

            //调用添加按钮的方法
            add.Invoke(null, new object[] { "{{ModName}}.SwitchWindow", button });
        }
    }
}

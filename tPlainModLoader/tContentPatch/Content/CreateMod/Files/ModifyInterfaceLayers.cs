using Microsoft.Xna.Framework;
using System.Collections.Generic;
using tContentPatch;
using tContentPatch.Content;
using tContentPatch.Content.UI;
using Terraria;
using Terraria.UI;

namespace {{ModName}}
{
    /// <summary>
    /// 处理UI的类
    /// </summary>
    internal class ModifyInterfaceLayers : PatchMain
    {
        /// <summary>
        /// 物品栏图层的名称
        /// </summary>
        private const string LayersName_Inventory = "Vanilla: Inventory";
        /// <summary>
        /// 你的图层名称, 只要不重名写什么都可以
        /// </summary>
        private const string LayersName_My = "{{ModName}}: Inventory Prefix UI";

        private static UserInterface ui = null;
        private static UIState state = null;
        private static UIWindow window = null;

        public override void SetupDrawInterfaceLayersPostfix(List<GameInterfaceLayer> gameInterfaceLayers)
        {
            ui = new UserInterface();
            state = new UIState();

            window = new UIWindow(":D", 400, 300);//一个窗口
            window.Child.Append(new UIButton1("巨大按钮", large: true)
            {
                Width = StyleDimension.Fill,
                Height = StyleDimension.Fill,
            });

            //物品栏的位置
            int index = gameInterfaceLayers.FindIndex(i => i.Name == LayersName_Inventory);
            if (index == -1) return;

            //物品栏的位置前插入绘制
            gameInterfaceLayers.Insert(index, new LegacyGameInterfaceLayer(LayersName_My, () =>
            {
                ui.Draw(Main.spriteBatch, Main.gameTimeCache);
                return true;
            },
            InterfaceScaleType.UI));
        }

        public override void UpdateUIStatesPostfix(GameTime gameTime)
        {
            if (ui == null) return;

            if (GameUitl.CanGameUI() != true)//在游戏外或打开大地图或打开菜单时
            {
                ui.SetState(null);//禁用ui
                return;
            }

            ui.SetState(state);//启用ui
            ui.Update(gameTime);//更新ui

            //快捷键'P'开关窗口
            if (InputUtils.IsClick(Microsoft.Xna.Framework.Input.Keys.P)) SwitchWindow();
        }

        public static void SwitchWindow()
        {
            if (window == null) return;

            if (window.IsOpen) window.Close();//从state删除
            else window.Open(state);//添加到state
        }
    }
}

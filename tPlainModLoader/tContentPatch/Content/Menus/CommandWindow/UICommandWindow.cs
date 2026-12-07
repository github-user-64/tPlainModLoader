using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using tContentPatch.Content.UI;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace tContentPatch.Content.Menus.CommandWindow
{
    internal partial class UICommandWindow : UIMenuPanel
    {
        protected static UICommandWindow Current = null;
        protected readonly List<string> WaitAddText = new List<string>();

        public readonly UIScrollViewer2 UISV = null;
        public readonly UITextBox UIInputText = null;

        public UICommandWindow(UIState backUi = null) : base(title: "指令窗口", backUi: backUi)
        {
            NoGamepadSupport = true;//不支持游戏手柄, 取消按移动键鼠标会定位到ui上的功能
            Width.Set(-400f, 1f);
            MaxWidth.Set(0f, 1f);

            UIButton1 back = new UIButton1("返回");
            back.MouseText = "按/打开";
            back.OnLeftClick += (e, s) => Back(BackUI);
            AddBtn(back, 2);

            UIButton1 clear = new UIButton1("清空");
            clear.OnLeftClick += (e, s) =>
            {
                SoundEngine.PlaySound(SoundID.MenuTick);

                UISV.ClearChild();
            };
            AddBtn(clear, 2);

            UIButton1 open = new UIButton1("打开指令控制台");
            open.OnLeftClick += (e, s) =>
            {
                SoundEngine.PlaySound(SoundID.MenuTick);

                OpenCommandConsole();
            };
            AddBtn(open, 1);

            UIPanel panel = new UIPanel();
            panel.Width.Set(0f, 1f);
            panel.Height.Set(0f, 1f);
            panel.BackgroundColor = Color.MidnightBlue * 0.8f;
            UIPanel.Append(panel);

            UISV = new UIScrollViewer2();
            UISV.Width.Set(0f, 1f);
            UISV.Height.Set(0f, 1f);
            UISV.ItemMargin = 4f;
            panel.Append(UISV);

            UIInputText = new UITextBox();
            UIInputText.Width.Set(0f, 1f);
            UIInputText.VAlign = 1f;
            UIInputText.DefaultDisplayText = $"{Keys.Enter}发送, 默认指令帮助\"?\"";
            UIPanel.Append(UIInputText);
            panel.Height.Set(-(UIInputText.Height.Pixels + 5f), 1f);
        }

        public override void Update(GameTime gameTime)
        {
            Current = this;

            base.Update(gameTime);

            foreach (string s in WaitAddText) Add(s);
            WaitAddText.Clear();

            Recalculate();//得加这个不然UITextBox输入的时候文本会鬼畜

            UpdateUIInputText();
            UpdateTip();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);

            DrawTip(spriteBatch);
        }

        public override void Back(UIState back = null)
        {
            base.Back(back);

            Current = null;
        }

        protected virtual void UpdateUIInputText()
        {
            if (InputUtils.KeyDown.Count != 1) return;

            if (InputUtils.IsClick(Keys.Enter))
            {
                if (UIInputText.Text == null) return;
                if (UIInputText.Text.Length < 1) return;

                InputCommand(UIInputText.Text);

                UIInputText.Text = null;
            }
            else if (InputUtils.IsClick(Keys.Tab))
            {
                if (UIInputText.Text == null) return;
                if (UIInputText.Text.Length < 1) return;

                try
                {
                    int select = UIInputText.Select;
                    //UIInputText.Text = CompleteCommand.Completes(UIInputText.Text, ref select);
                    UIInputText.Select = select;
                }
                catch { }
            }
        }
    }
}

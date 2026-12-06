using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using tContentPatch.Content.UI;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

namespace tContentPatch.Content.Menus.CommandWindow
{
    internal class UICommandWindow : UIMenuPanel
    {
        public static UICommandWindow Current = null;

        public readonly UIScrollViewer2 UISV = null;
        protected readonly List<string> WaitAddText = new List<string>();

        public UICommandWindow(UIState backUi = null) : base(title: "指令窗口", backUi: backUi)
        {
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

            UITextBox text = new UITextBox();
            text.Width.Set(0f, 1f);
            text.VAlign = 1f;
            text.DefaultDisplayText = $"{Keys.Enter}发送, 默认指令帮助\"?\"";
            text.OnUpdate += _ =>
            {
                if (text.Text == null) return;
                if (text.Text.Length < 1) return;
                if (InputUtils.IsClick(Keys.Enter) != true) return;

                ContentPatch.CommandRun(text.Text);

                text.Text = null;
            };
            UIPanel.Append(text);
            panel.Height.Set(-(text.Height.Pixels + 5f), 1f);
        }

        public override void Update(GameTime gameTime)
        {
            Current = this;

            base.Update(gameTime);

            foreach (string s in WaitAddText) Add(s);
            WaitAddText.Clear();

            Recalculate();//得加这个不然UITextBox输入的时候文本会鬼畜
        }

        public override void Back(UIState back = null)
        {
            base.Back(back);

            Current = null;
        }

        public void OpenCommandConsole()
        {
            try
            {
                string path = Path.GetDirectoryName(typeof(ContentPatch).Assembly.Location);
                path = Path.Combine(path, "tPlainModLoaderInjector.exe");

                Exception ex = Command.MsgCommand.StartCommandClient(path);
                if (ex != null) throw ex;
            }
            catch (Exception ex)
            {
                string s = $"启动指令控制台失败:{ex}";

                Debug.WriteLine(s);
                Add(s);
            }
        }

        protected virtual void Add(string s)
        {
            if (s == null) return;

            string[] ss = s.Split('\n');

            float pos = UISV.UIScrollViewer.UIScrollbar.ViewPosition;
            UISV.UIScrollViewer.UIScrollbar.ViewPosition = float.MaxValue;
            bool bottom = Math.Abs(UISV.UIScrollViewer.UIScrollbar.ViewPosition - pos) < 1f;
            UISV.UIScrollViewer.UIScrollbar.ViewPosition = pos;

            foreach (string i in ss)
            {
                UIText text = new UIText(i);
                UISV.AddChild(text);

                if (UISV.UIStackPanel.Count < 100) continue;

                UISV.DelChild(UISV.UIStackPanel.GetElements[0]);
            }

            if (bottom)
            {
                UISV.UIStackPanel.RecalculateChildren();
                UISV.UIStackPanel.UpdateContainer_Height();
                UISV.UIScrollViewer.UIList.Recalculate();
                UISV.UIScrollViewer.UIScrollbar.GoToBottom();
            }
        }

        public static void AddText(string s)
        {
            Current?.WaitAddText.Add(s);
        }

        public static void OpenMenu(UIState back = null)
        {
            if (Main.dedServ) return;
            if (Main.showSplash) return;

            GameUitl.OpenMenu(new UICommandWindow(back));
        }
    }
}

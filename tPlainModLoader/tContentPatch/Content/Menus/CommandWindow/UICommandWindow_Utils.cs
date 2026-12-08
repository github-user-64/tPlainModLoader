using System;
using System.Diagnostics;
using System.IO;
using tContentPatch.Content.UI;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace tContentPatch.Content.Menus.CommandWindow
{
    internal partial class UICommandWindow
    {
        public static void OpenMenu(UIState back = null)
        {
            if (Main.dedServ) return;
            if (Main.showSplash) return;

            UICommandWindow ui = new UICommandWindow(back);
            GameUitl.OpenMenu(ui);

            ui.UIInputText.Focus = true;
        }

        public static void AddText(string s)
        {
            Current?.WaitAddText.Add(s);
        }

        //

        public virtual void CommandInput(string s)
        {
            if (s == null) return;

            ContentPatch.CommandRun(s);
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

        public virtual void OpenCommandConsole()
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
                AddText(s);
            }
        }
    }
}

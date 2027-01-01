using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Terraria;
using Terraria.UI;

namespace tContentPatch.Content.Menus.ModLoadException
{
    internal class ModLoadException : UIState
    {
        private static UIModLoadException uistate = null;

        public static void OpenModLoadExceptionMenu(Exception ex)
        {
            if (Main.dedServ) return;
            if (Main.showSplash) return;

            if (uistate == null)
            {
                uistate = new UIModLoadException();
            }

            uistate.InitializeException(ex);
            GameUitl.OpenMenu(uistate);
        }

        public static void WaitMenuClose()
        {
            while (true)
            {
                UserInterface ui = Main.gameMenu ? Main.MenuUI : Main.InGameUI;

                if (ui?.CurrentState?.GetType() != typeof(UIModLoadException)) return;

                Thread.Sleep(1);
            }
        }

        public static void OpenModDirectory()
        {
            if (Directory.Exists(ContentPatch.ModDirectory) == false) return;

            try
            {
                Process.Start(ContentPatch.ModDirectory);
            }
            catch { }
        }
    }
}

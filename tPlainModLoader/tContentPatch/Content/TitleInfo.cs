using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.OS;
using System;
using System.Collections.Generic;
using tContentPatch.Content.UI;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.UI;

namespace tContentPatch.Content
{
    internal static class TitleInfo
    {
        [HarmonyPatch(typeof(Main), "DrawSocialMediaButtons")]
        private static class MainPatch_DrawSocialMediaButtons
        {
            private static TitleLinkButton[] buttons = null;

            internal static void Postfix(Color menuColor, float upBump)
            {
                if (buttons == null)
                {
                    buttons = new TitleLinkButton[1];
                    buttons[0] = new TitleLinkButton("https://github.com/github-user-64/tPlainModLoader", "GitHub", 0);
                }

                float off = 6f;
                if (!WorldGen.drunkWorldGen)
                {
                    off += 20;
                }
                if (!WorldGen.drunkWorldGen && Main.menuMode == MenuID.Title)
                {
                    off += 32;
                    off += 32;

                    Vector2 pos = new Vector2(3, Main.screenHeight - off);
                    foreach (TitleLinkButton button in buttons) button.Draw(Main.spriteBatch, pos);
                }
            }
        }

        [HarmonyPatch(typeof(Main), "DrawVersionNumber")]
        private static class MainPatch_DrawVersionNumber
        {
            internal static void Postfix(Color menuColor, float upBump)
            {
                float off = 6f;
                if (!WorldGen.drunkWorldGen && Main.menuMode == MenuID.Title)
                {
                    off += 32;
                    off += 32;
                }
                if (!WorldGen.drunkWorldGen)
                {
                    off += 20;
                    off += 2;
                    DrawVersionNumber(menuColor, off);
                }
            }
        }

        private static UserInterface UI = null;
        private static UIStackPanel UISP = null;
        private static UIStackPanel UIMod = null;
        private static UIText UIVersionNumber = null;

        private static List<UIElement> ConsoleAdd = null;
        private static bool ConsoleClear = false;

        private static Color MenuColor;
        private static Color TextColor;

        private static void DrawVersionNumber(Color menuColor, float upBump)
        {
            if (UI == null)
            {
                UI = new UserInterface();

                UIState state = new UIState();
                state.IgnoresMouseInteraction = true;
                UI.SetState(state);

                UISP = new UIStackPanel();
                UISP.VAlign = 1f;
                UISP.MarginLeft = 10f;
                UISP.ItemMargin = 2f;
                UISP.IsAutoUpdateSize = true;
                state.Append(UISP);

                UIMod = new UIStackPanel();
                UIMod.ItemMargin = 2f;
                UIMod.IsAutoUpdateSize = true;
                UISP.Append(UIMod);

                UIVersionNumber = new UIText(string.Empty);
                UISP.Append(UIVersionNumber);
            }

            UISP.MarginBottom = upBump;

            //

            string text = $"tPlainModLoader v{ContentPatch.VersionTPlainModLoader}";
            if (ContentPatch.NoPublic == false) text += " NoPublic";
            if (UIVersionNumber.Text != text) UIVersionNumber.SetText(text);

            MenuColor = menuColor;
            TextColor = MenuColor;
            TextColor.R = (byte)((byte.MaxValue + TextColor.R) / 2);
            TextColor.G = (byte)((byte.MaxValue + TextColor.R) / 2);
            TextColor.B = TextColor.G;
            TextColor.A = (byte)(TextColor.A * 0.3f);

            //

            if (ConsoleClear)
            {
                UIMod.RemoveAllChildren();
                ConsoleClear = false;
            }
            List<UIElement> list = ConsoleAdd;
            if (list != null)
            {
                ConsoleAdd = null;
                foreach (UIElement i in list) UIMod.Append(i);
            }

            UIVersionNumber.TextColor = TextColor;

            UIMod.UpdateContainer_Width();
            UISP.UpdateContainer_Width();
            UI.Update(Main.gameTimeCache);
            UI.Recalculate();
            UI.Draw(Main.spriteBatch, Main.gameTimeCache);
        }

        public static void Add(List<UIElement> uis)
        {
            ConsoleAdd = uis;
        }

        public static void Clear()
        {
            ConsoleAdd = null;
            ConsoleClear = true;
        }

        public static Color GetMenuColor() => MenuColor;
        public static Color GetTextColor() => TextColor;

        private class TitleLinkButton
        {
            private static Texture2D texture = null;
            private static int width = -1;
            private static int height = -1;
            static TitleLinkButton()
            {
                texture = Utils.AssemblyResource.LoadNew<Texture2D>($"{nameof(tContentPatch)}.Resources.TitleLinkButtons.png");
                width = texture.Width / 1;
                height = texture.Height / 2;
            }

            public string URL = null;
            public string Tip = null;
            private int index = -1;

            public TitleLinkButton(string url, string tip, int index)
            {
                URL = url;
                Tip = tip;
                this.index = index;
            }

            public void Draw(SpriteBatch spriteBatch, Vector2 pos)
            {
                bool isMouse = false;

                pos.X += width * index;

                if (Main.MouseScreen.Between(pos, pos + new Vector2(width, height)))
                {
                    Main.LocalPlayer.mouseInterface = true;
                    isMouse = true;
                    DrawTip.SetDraw(new Color(23, 25, 81, 255) * 0.925f, Color.Yellow, Tip);
                    TryClicking();
                }

                spriteBatch.Draw(texture,
                    new Rectangle((int)pos.X, (int)pos.Y, width, height),
                    new Rectangle(width * index, isMouse ? height : 0, width, height),
                    Color.White);
            }

            private void TryClicking()
            {
                if (PlayerInput.IgnoreMouseInterface) return;
                if (!Main.mouseLeft || !Main.mouseLeftRelease) return;
                SoundEngine.PlaySound(SoundID.MenuOpen, -1, -1, 1, 1f, 0f);
                Main.mouseLeftRelease = false;
                try
                {
                    Platform.Get<IPathService>().OpenURL(URL);
                }
                catch
                {
                    Console.WriteLine("Failed to open link");
                }
            }
        }
    }
}

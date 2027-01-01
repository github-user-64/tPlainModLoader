using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using tContentPatch.Content.UI;
using tContentPatch.ModLoad.Loaders;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace tContentPatch.Content.Menus
{
    internal class UILoadProgressBar : UIState
    {
        internal class UIProgressBar : UIElement
        {
            protected int Val = 0;
            protected int Max = 1;

            protected override void DrawSelf(SpriteBatch spriteBatch)
            {
                CalculatedStyle dimensions = GetDimensions();
                Vector2 off = new Vector2(dimensions.X, dimensions.Y);
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, off, new Rectangle(0, 0, (int)dimensions.Width, (int)dimensions.Height), Color.MidnightBlue);

                float len = (dimensions.Width - 4) / Max * Val;

                Vector2 start = new Vector2(2, 2);
                Rectangle rect = new Rectangle(0, 0, (int)len, (int)dimensions.Height - 4);

                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, start + off, rect, Color.Yellow);
            }

            public void SetVal(int val, int max)
            {
                if (max < 1) max = 1;
                if (val > max) val = max;
                Val = val;
                Max = max;
            }
        }

        protected readonly UIPanel UIPanel = null;
        protected readonly UIText UITip = null;
        protected readonly UIProgressBar UIBar = null;
        protected readonly UIButton1 UICancel = null;

        protected readonly ILoaderState State = null;
        protected readonly Action Cancel = null;

        public UILoadProgressBar(ILoaderState state = null, Action cancel = null)
        {
            State = state;
            Cancel = cancel;

            UIPanel = new UIPanel();
            UIPanel.Width.Set(0f, 1f);
            UIPanel.Height.Set(0f, 1f);
            UIPanel.MaxWidth.Set(650f, 0f);
            UIPanel.MaxHeight.Set(180f, 0f);
            UIPanel.HAlign = 0.5f;
            UIPanel.VAlign = 0.5f;
            UIPanel.OverflowHidden = true;
            Append(UIPanel);

            UITip = new UIText(string.Empty, 0.6f, true);
            UITip.Width.Set(0f, 1f);
            UITip.Top.Set(20f, 0f);
            UIPanel.Append(UITip);

            UIBar = new UIProgressBar();
            UIBar.Width.Set(-20f, 1f);
            UIBar.Height.Set(15f, 0f);
            UIBar.HAlign = 0.5f;
            UIBar.VAlign = 0.5f;
            UIPanel.Append(UIBar);

            if (cancel != null)
            {
                UICancel = new UIButton1("取消");
                UICancel.Top.Set(-1f, 0f);
                UICancel.HAlign = 0.5f;
                UICancel.VAlign = 1f;
                UICancel.OnLeftClick += (e, s) => Cancel?.Invoke();
                UIPanel.Append(UICancel);
            }
        }

        public static void OpenMenu(ILoaderState loaderState, Action cancel)
        {
            if (Main.dedServ) return;
            if (Main.showSplash) return;

            GameUitl.OpenMenu(new UILoadProgressBar(loaderState, cancel));
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (State == null) return;

            State.ProgressGet(out int val, out int max, out string text);
            UIBar.SetVal(val, max);
            UITip.SetText(text ?? string.Empty);
        }
    }
}

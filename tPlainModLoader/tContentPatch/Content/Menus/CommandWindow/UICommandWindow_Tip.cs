using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using tContentPatch.Utils.Command;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;
using Terraria.UI.Chat;

namespace tContentPatch.Content.Menus.CommandWindow
{
    internal partial class UICommandWindow
    {
        /// <summary>
        /// 指令提示
        /// </summary>
        protected CommandTip Tip = null;

        protected virtual void UpdateTip()
        {
            Tip = null;

            if (UIInputText.Text == null || UIInputText.Focus != true) return;
            if (UIInputText.Select < 1) return;

            string text = UIInputText.Text.Substring(0, UIInputText.Select);
            CommandTip tip = new CommandTip(text, ContentPatch.CommandGet());

            Tip = tip;
        }

        protected virtual void DrawTip(SpriteBatch spriteBatch)
        {
            if (Tip == null) return;

            CalculatedStyle dim = UIPanel.GetDimensions();

            Vector2 pos = dim.Position();
            pos.X += dim.Width + 4f;
            pos.Y += dim.Height;

            DrawTipList(pos, Tip.Tip);
            DrawTipEx(pos, Tip.TipEx);
        }

        /// <summary>
        /// 绘制指令提示
        /// </summary>
        protected virtual void DrawTipList(Vector2 pos, string text = null)
        {
            if (text?.Length > 0 != true) return;

            Vector2 size = ChatManager.GetStringSize(FontAssets.MouseText.Value, text, Vector2.One);
            pos.Y -= size.Y;

            ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, text,
                pos, Color.White, 0f, Vector2.Zero, Vector2.One);
        }

        /// <summary>
        /// 绘制异常提示
        /// </summary>
        protected virtual void DrawTipEx(Vector2 pos, string text = null)
        {
            if (text?.Length > 0 != true) return;

            ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, text,
                pos, Color.Red, 0f, Vector2.Zero, Vector2.One);
        }
    }
}

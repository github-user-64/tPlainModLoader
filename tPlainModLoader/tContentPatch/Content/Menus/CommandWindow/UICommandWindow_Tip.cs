using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;
using Terraria.UI.Chat;

namespace tContentPatch.Content.Menus.CommandWindow
{
    internal partial class UICommandWindow
    {
        /// <summary>
        /// 提示指令列表
        /// </summary>
        private string TipList = null;
        /// <summary>
        /// 提示异常信息
        /// </summary>
        private string TipEx = null;

        protected virtual void UpdateTip()
        {
            TipList = null;
            TipEx = null;

            if (UIInputText.Text == null || UIInputText.Focus != true) return;

            (string textList, string textEx) = CompleteCommand.GetTip(UIInputText.Text);

            TipList = textList;
            TipEx = textEx;
        }

        protected virtual void DrawTip(SpriteBatch spriteBatch)
        {
            CalculatedStyle dim = UIPanel.GetDimensions();

            Vector2 pos = dim.Position();
            pos.X += dim.Width + 10f;
            pos.Y += dim.Height;

            DrawTipList(pos, TipList);
            DrawTipEx(pos, TipEx);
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

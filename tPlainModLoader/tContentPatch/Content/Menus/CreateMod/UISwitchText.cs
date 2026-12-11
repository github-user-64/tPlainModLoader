using Microsoft.Xna.Framework;
using tContentPatch.Content.UI;
using Terraria.GameContent.UI.Elements;

namespace tContentPatch.Content.Menus.CreateMod
{
    internal class UISwitchText : UIStackPanel
    {
        public readonly UISwitch UISwitch = null;
        public readonly UIText UIText = null;

        public virtual bool IsChecked { get => UISwitch.IsChecked; set => UISwitch.IsChecked = value; }

        public UISwitchText(string text, string mouseText)
        {
            IsAutoUpdateSize = true;
            Horizontal = true;
            ItemMargin = 2f;

            UISwitch = new UISwitch();
            UISwitch.MouseText = mouseText;
            UISwitch.Style = UISwitch.Style2;
            UISwitch.MouseTextStyle = UIMouseText.MouseTextStyle2;
            Append(UISwitch);

            UIText = new UIText(text);
            UIText.VAlign = 0.5f;
            Append(UIText);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            this.UpdateContainer_Height();

            UIText.TextColor = IsChecked ? Color.Gold : Color.Gray;
        }
    }
}

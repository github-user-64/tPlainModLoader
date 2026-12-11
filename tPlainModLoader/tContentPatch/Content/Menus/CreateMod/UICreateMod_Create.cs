using Microsoft.Xna.Framework;
using System;
using System.Threading.Tasks;
using tContentPatch.Content.UI;

namespace tContentPatch.Content.Menus.CreateMod
{
    internal partial class UICreateMod : UIMenuPanel
    {
        private readonly object _lock_Createing = new object();
        private bool Createing = false;

        protected async void TryCreate()
        {
            try
            {
                lock (_lock_Createing)
                {
                    if (Createing) return;
                    Createing = true;
                }

                SetTip("创建中", Color.Yellow);

                Content.CreateMod.Info info = new Content.CreateMod.Info();
                info.DisplayName = UIDisplayName.UITextBox.Text;
                info.ModName = UIModName.UITextBox.Text;
                info.FullPath = UIPath.UITextBox.Text;
                info.QuickButton = UILinkage_QuickButton.IsChecked;
                info.QuickSetting = UILinkage_QuickSetting.IsChecked;
                info.PatchInit = UIPatchInit.IsChecked;

                await Task.Run(() =>
                {
                    Content.CreateMod.Create(info);
                });

                SetTip("创建完成", Color.Green);
                TryOpenDirectory(info.FullPath);
            }
            catch (Exception ex)
            {
                SetTip($"创建失败:{ex.Message}", Color.Red);
            }
            finally
            {
                Createing = false;
            }
        }
    }
}

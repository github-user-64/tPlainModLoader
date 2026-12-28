using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using tContentPatch.Content.UI;
using tContentPatch.ModLoad;
using Terraria.UI;

namespace tContentPatch.Content.Menus.ModSetSwitch
{
    internal class UIModSetSwitch : UIMenuPanel
    {
        private Action<List<(string, Action, bool)>> initModList = null;
        private Action<List<(string, Action, bool)>> initModSet = null;

        public UIModSetSwitch() : base("模组设置")
        {
            NoGamepadSupport = true;//不支持游戏手柄, 取消按移动键鼠标会定位到ui上的功能
            MinWidth.Set(700f, 0f);
            MaxWidth.Set(900f, 0f);

            UIPanel.BackgroundColor = Color.MidnightBlue * 0.8f;

            UIModScrollViewer ui_modList = new UIModScrollViewer("模组管理", true);
            ui_modList.Width.Set(-5f, 0.5f);
            ui_modList.Height.Set(0f, 1f);
            ui_modList.HAlign = 0f;
            UIPanel.Append(ui_modList);
            initModList = ui_modList.InitializeList;

            UIModScrollViewer ui_modSet = new UIModScrollViewer("设置", false);
            ui_modSet.Width.Set(-5f, 0.5f);
            ui_modSet.Height.Set(-5f, 1f);
            ui_modSet.HAlign = 1f;
            UIPanel.Append(ui_modSet);
            initModSet = ui_modSet.InitializeList;

            UIButton1 ui_back = new UIButton1("返回");
            ui_back.OnLeftClick += (e, s) => Back(BackUI);
            AddBtn(ui_back, 2);

            UIButton1 ui_open = new UIButton1("指令窗口");
            ui_open.OnLeftClick += (e, s) => CommandWindow.UICommandWindow.OpenMenu(this);
            AddBtn(ui_open, 2);
        }

        public void InitializeModList(UIState backUI, List<ModObject> mos, ModObject open = null)
        {
            BackUI = backUI;

            initModSet(null);

            if (mos == null)
            {
                initModList(null);
                return;
            }

            List<(string, Action, bool)> list = new List<(string, Action, bool)>();

            foreach (ModObject mo in mos)
            {
                (string, Action, bool) v = (null, null, false);

                v.Item1 = $"{mo.info?.name ?? mo.config.key}";

                //bool? hasui = mo.inheritance_setting?.Exists(i => i.HasUI);
                bool? hasui = ModInstances.Get<ModSetting>(mo)?.Exists(i => i.HasUI);

                if (hasui == true)
                {
                    v.Item2 = () => InitializeModSetList(mo);

                    if (mo == open) v.Item3 = true;
                }

                list.Add(v);
            }

            initModList(list);
        }

        private void InitializeModSetList(ModObject mo)
        {
            //List<ModSetting> mss = mo.inheritance_setting.Where(i => i.HasUI).ToList();
            List<ModSetting> mss = ModInstances.Get<ModSetting>(mo)?.Where(i => i.HasUI).ToList();
            List<(string, Action, bool)> list = new List<(string, Action, bool)>();

            foreach (ModSetting ms in mss)
            {
                (string, Action, bool) v = (ms.Name, null, false);
                v.Item2 = () => ModSetSwitch.OpenModSet(mss, ms);

                list.Add(v);
            }

            initModSet(list);
        }
    }
}

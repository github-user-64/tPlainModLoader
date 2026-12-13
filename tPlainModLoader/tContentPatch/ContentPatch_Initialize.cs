using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using tContentPatch.Content;
using tContentPatch.Content.Menus.ModLoadException;
using tContentPatch.Content.Menus.ModManager;
using tContentPatch.ModLoad;
using tContentPatch.ModPatch;
using tContentPatch.Patch;
using tContentPatch.Utils;
using Terraria;

namespace tContentPatch
{
    /// <summary/>
    public partial class ContentPatch
    {
        /// <summary>
        /// 在修补前启动的线程使用的方法还是修补前的, 最好在有线程启动前修补
        /// </summary>
        /// <exception cref="Exception"></exception>
        public void Initialize(bool isDebug)
        {
            IsDebug = isDebug;

            Log.Add($"{nameof(ContentPatch)}:初始化");
            string p = $"{nameof(ContentPatch)}:{nameof(tContentPatch)}版本:{VersionTPlainModLoader}";
            Log.Add(p);
            PrintTry(p);

            p = $"{nameof(ContentPatch)}:{nameof(Terraria)}版本:{typeof(Main).Assembly.GetName().Version}";
            Log.Add(p);
            PrintTry(p);

            if (Instance == null) Instance = this;
            else throw new Exception("不可重复初始化");

            Initialized = false;
            Log.Add($"{nameof(ContentPatch)}:是否调试:{IsDebug}");
            Log.Add($"{nameof(ContentPatch)}:是否是服务端:{Main.dedServ}");

            Initialize_Debugger();
            Initialize_CommandMsg();
            Initialize_ModDirectory();
            Initialize_AddPatch();
            Initialize_ModLoader();
            Initialize_CMD();

            Initialized = true;

            Log.Add($"{nameof(ContentPatch)}:初始化完成");

            if (Main.dedServ)
            {
                LoaderControl.Load();
            }
        }

        private void Initialize_Debugger()
        {
            if (IsDebug != true) return;
            if (Main.dedServ != true) return;

            _ = Task.Run(() =>
            {
                while (true)
                {
                    Thread.Sleep(1);
                    if (Debugger.IsAttached == true) continue;

                    Log.Add($"{nameof(ContentPatch)}:调试器未连接, 执行退出");
                    Environment.Exit(0);
                }
            });
        }

        private void Initialize_CommandMsg()
        {
            Command.MsgCommand.Initialize();
        }

        private void Initialize_ModLoader()
        {
            LoadConfig lc = new LoadConfig(ModDirectory);
            LoadAssembly la = new LoadAssembly(lc);
            Intercept intercept = new Intercept(la);
            LoadInstance li = new LoadInstance(intercept);//在实例化模组对象前拦截
            ModLoader ml = new ModLoader(li, patchId_mod);

            LoaderControl.SetModLoader(ml, intercept);
            //加载时
            LoaderControl.OnModLoad_Start += (e) => Content.Menus.ModLoadingMenu.ModLoadingMenu.OpenLoadMenu(e, LoaderControl.CancelLoad);
            //加载完成时
            LoaderControl.OnModLoad_Ok += () =>
            {
                if (Main.dedServ != true) GameUitl.BackMenu();
            };
            //取消时
            LoaderControl.OnModLoad_Cancel += (e) => Content.Menus.ModLoadingMenu.ModLoadingMenu.OpenLoadMenu(e, LoaderControl.CancelLoad);
            //取消完成
            LoaderControl.OnModLoad_Canceled += () => ModManager.OpenModManagerMenu(null);
            //加载异常时
            LoaderControl.OnModLoad_Exception += (e) =>
            {
                ModLoadException.OpenModLoadExceptionMenu(e);
                ModLoadException.WaitMenuClose();
                ModManager.OpenModManagerMenu(null);
            };
            //卸载异常时
            LoaderControl.OnModUnload_Exception += (e) =>
            {
                Environment.Exit(0);
            };
        }

        private void CheckNetplayConnect()
        {
            bool has = false;
            if (Netplay.TcpListener != null) has = true;
            else if (Main.netMode == 1) has = true;

            if (has == false) return;

            string s = $"{nameof(ContentPatch)}:在修补前已有线程启动(在多人游戏中或服务端已启动),一些功能会失效";
            Log.Add(s);
            PrintTry(s);
        }

        private void Initialize_AddPatch()
        {
            CheckNetplayConnect();

            gamePatch = new AddPatch(patchId_tContentPatch);
            gamePatch.AllPatch();

            typePatch = new TypePatch();
            typePatch.AddPatch(new Patch_Main());
            typePatch.AddPatch(new Patch_Player());
            typePatch.AddPatch(new Patch_NPC());
            typePatch.AddPatch(new Patch_Item());
            typePatch.AddPatch(new Patch_Projectile());
            typePatch.AddPatch(new Patch_TileLightScanner());
            typePatch.AddPatch(new Patch_RemadeChatMonitor());
            typePatch.AddPatch(new Patch_WorldFile());
            typePatch.AddPatch(new Patch_NetMessage());
            typePatch.AddPatch(new Patch_MessageBuffer());
            typePatch.AddPatch(new Patch_Chest());
            typePatch.AddPatch(new Patch_RemoteClient());
            typePatch.AddPatch(new Patch_WorldGen());
        }

        private void Initialize_ModDirectory()
        {
            Log.Add($"{nameof(ContentPatch)}:初始化模组目录");

            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (Directory.Exists(path) == false) throw new Exception($"目录不存在[{path}]");

            ModDirectory = Path.Combine(path, InfoList.Directorys.Mods);

            if (Directory.Exists(ModDirectory) == false)
            {
                Directory.CreateDirectory(ModDirectory);
            }

            if (Directory.Exists(ModDirectory) == false) throw new Exception($"目录不存在[{ModDirectory}]");

            Log.Add($"{nameof(ContentPatch)}:模组目录[{ModDirectory}]");
        }

        private void Initialize_CMD()
        {
            if (Main.dedServ)
            {
                DedServConsoleCommand.Enable = true;
                return;
            }

            _ = Task.Run(() =>
            {
                while (true)
                {
                    try
                    {
                        Thread.Sleep(1);
                        string s = Console.ReadLine();//注入的没有控制台时这玩意会直接返回null
                        if (s == null) continue;
                        CommandRun(s);
                    }
                    catch (Exception ex)
                    {
                        PrintTry($"指令运行失败:{ex.Message}");
                    }
                }
            });
        }
    }
}

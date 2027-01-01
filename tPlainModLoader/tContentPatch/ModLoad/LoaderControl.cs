using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using tContentPatch.ModLoad.Loaders;
using tContentPatch.Utils;

namespace tContentPatch.ModLoad
{
    internal static class LoaderControl
    {
        public static bool CanLoad => ContentPatch.Initialized;

        public static Action<ILoaderState> OnLoading = null;
        public static Action<ILoaderState> OnUnloading = null;
        public static Action OnLoaded = null;
        public static Action OnLoadFailed = null;
        public static Action<Exception> OnLoadException = null;
        public static Action<Exception> OnUnloadException = null;

        private static Loader Loader = null;
        private static List<ModObject> Mods = null;

        public static void SetModLoader(Loader loader, InstanceLoader instanceLoader)
        {
            instanceLoader.OnLoaded += mos => Mods = mos;

            Loader = loader;
        }

        /// <summary>
        /// 获取加载的模组, 加载失败时为null, 需要修改内容建议使用返回复制内容的<see cref="ContentPatch.GetModObjects"/>
        /// </summary>
        public static List<ModObject> GetModObjects()
        {
            return Mods?.ToList();
        }

        /// <summary>
        /// 已加载过再调用会先卸载
        /// </summary>
        public static void Load()
        {
            if (CanLoad == false)
            {
                Print("当前不可加载模组");
                return;
            }

            ConsoleUtils.Clear();
            Print("加载模组");

            Task.Run(() =>
            {
                try
                {
                    if (Mods != null)
                    {
                        if (Unload() != true) return;
                    }

                    OnLoading?.Invoke(Loader);

                    Mods = null;
                    Mods = Loader.Load();

                    Print("加载模组成功");
                    OnLoaded?.Invoke();
                    return;
                }
                catch (ModLoadCancelException)
                {
                    Mods = null;

                    Print("模组加载取消");

                    if (Unload() != true) return;
                }
                catch (Exception ex)
                {
                    Mods = null;

                    Print($"模组加载失败:{ex}");

                    OnLoadException?.Invoke(ex);

                    if (Unload() != true) return;
                }

                OnLoadFailed?.Invoke();
            });
        }

        public static void CancelLoad()
        {
            ConsoleUtils.Clear();
            Print("取消模组加载");

            Loader.CancelLoad();
        }

        private static bool Unload()
        {
            try
            {
                ConsoleUtils.Clear();
                Print("卸载模组");

                OnUnloading?.Invoke(Loader);

                Mods = null;
                Loader.Unload();

                Print("卸载模组完成");

                return true;
            }
            catch (Exception ex)
            {
                Print($"卸载模组失败:{ex}");

                OnUnloadException?.Invoke(ex);

                return false;
            }
        }

        private static void Print(string s = null)
        {
            try
            {
                if (s == null) return;

                string ss = $"{nameof(LoaderControl)}:{s}";

                Log.Add(ss);
                Debug.WriteLine(ss);
                ContentPatch.PrintTry(s);
            }
            catch { }
        }
    }
}

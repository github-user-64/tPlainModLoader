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
        private static readonly object _lock = new object();

        public static bool CanLoad => ContentPatch.Initialized;
        /// <summary>
        /// 模组是否加载成功
        /// </summary>
        public static bool IsLoaded { get; private set; } = false;
        /// <summary>
        /// 是否在流程中
        /// </summary>
        public static bool IsRuning { get; private set; } = false;

        /// <summary>加载时</summary>
        public static Action<ILoaderState> OnLoading = null;
        /// <summary>卸载时</summary>
        public static Action<ILoaderState> OnUnloading = null;
        /// <summary>加载完成后</summary>
        public static Action OnLoaded = null;
        /// <summary>加载未完成后</summary>
        public static Action OnLoadFailed = null;
        /// <summary>加载异常时</summary>
        public static Action<Exception> OnLoadException = null;
        /// <summary>卸载异常时</summary>
        public static Action<Exception> OnUnloadException = null;

        private static Loader Loader = null;
        private static List<ModObject> Mods = null;

        public static void SetModLoader(Loader loader, InstanceLoader instanceLoader)
        {
            if (loader == null) throw new ArgumentNullException(nameof(loader));
            if (instanceLoader == null) throw new ArgumentNullException(nameof(instanceLoader));
            if (Loader != null) throw new Exception("重复赋值");

            Loader = loader;
            instanceLoader.OnLoaded += mos => Mods = mos;
        }

        /// <summary>
        /// 获取加载的模组的复制列表, 加载失败时为<see langword="null"/>
        /// <br/>需要修改内容建议使用返回复制内容的<see cref="ContentPatch.GetModObjects"/>
        /// </summary>
        public static List<ModObject> GetModObjects() => Mods?.ToList();

        /// <summary>
        /// 已加载过再调用会先卸载
        /// </summary>
        public static void Load()
        {
            lock (_lock)
            {
                if (IsRuning == true || CanLoad != true)
                {
                    Print("当前不可加载模组");
                    return;
                }

                IsRuning = true;
                IsLoaded = false;
            }

            ConsoleUtils.Clear();
            Print("加载模组");

            Task.Run(() =>
            {
                try
                {
                    if (Mods != null)
                    {
                        Mods = null;
                        if (Unload() != true) return;
                        Mods = null;
                    }

                    OnLoading?.Invoke(Loader);

                    Mods = Loader.Load();
                    if (Mods == null) throw new Exception("模组对象为空");

                    Print("加载模组成功");
                    OnLoaded?.Invoke();

                    IsLoaded = true;
                    IsRuning = false;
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

                Mods = null;
                OnLoadFailed?.Invoke();

                IsRuning = false;
            });
        }

        public static void CancelLoad()
        {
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

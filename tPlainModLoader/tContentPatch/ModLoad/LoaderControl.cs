using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using tContentPatch.ModLoad.Loaders;
using tContentPatch.Utils;

namespace tContentPatch.ModLoad
{
    internal class LoaderControl
    {
        public static Action<Loader> OnModLoad_Start = null;
        public static Action OnModLoad_Ok = null;
        public static Action<Loader> OnModLoad_Cancel = null;
        public static Action OnModLoad_Canceled = null;
        public static Action<Exception> OnModLoad_Exception = null;
        public static Action<Exception> OnModUnload_Exception = null;
        public static bool CanLoad => ContentPatch.Initialized;

        private static List<ModObject> loadedMod = null;
        private static Loader modLoader = null;

        internal static void SetModLoader(Loader modLoader, LoadInterceptor intercept)
        {
            intercept.OnLoaded += mos => loadedMod = mos;

            LoadInterceptor ml = new LoadInterceptor(modLoader);
            ml.OnLoadException += ex => loadedMod = null;

            LoaderControl.modLoader = ml;
        }

        /// <summary>
        /// 获取加载的模组, 加载失败时为null, 需要修改内容建议使用返回复制内容的<see cref="ContentPatch.GetModObjects"/>
        /// </summary>
        internal static List<ModObject> GetModObjects()
        {
            return loadedMod?.ToList();
        }

        /// <summary>
        /// 已加载过再调用会先卸载
        /// </summary>
        internal static void Load()
        {
            if (CanLoad == false)
            {
                Print("当前不可加载模组");
                return;
            }

            ConsoleUtils.Clear();
            Print("加载模组");

            OnModLoad_Start?.Invoke(modLoader);

            Task.Run(() =>
            {
                try
                {
                    if (loadedMod != null)
                        if (Unload() == false) return;
                    loadedMod = null;

                    _ = modLoader.Load();

                    Print("加载模组成功");
                    OnModLoad_Ok?.Invoke();//成功
                }
                catch (ModLoadCancelException)
                {
                    Print("加载模组取消");

                    OnModLoad_Cancel?.Invoke(modLoader);//取消

                    if (Unload() == false) return;

                    OnModLoad_Canceled?.Invoke();
                }
                catch (Exception ex)
                {
                    Print($"加载模组失败:{ex}");

                    OnModLoad_Exception?.Invoke(ex);//失败

                    if (Unload() == false) return;
                }
            });
        }

        internal static void CancelLoad()
        {
            ConsoleUtils.Clear();
            Print("取消加载模组");

            modLoader.CancelLoad();
        }

        private static bool Unload()
        {
            try
            {
                Print("卸载模组");

                loadedMod = null;
                modLoader.Unload();

                Print("卸载模组完成");

                return true;
            }
            catch (Exception ex)
            {
                Print($"卸载模组失败:{ex}");

                OnModUnload_Exception?.Invoke(ex);

                return false;
            }
        }

        public static void Print(string s = null)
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

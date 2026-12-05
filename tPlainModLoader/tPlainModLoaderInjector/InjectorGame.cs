using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using tContentPatch;
using tContentPatch.Utils;

namespace tPlainModLoaderInjector
{
    internal static class InjectorGame
    {
        public static int Injector(int pid, string dll, Program.ProgramArg args)
        {
            if (File.Exists(dll) == false) throw new FileNotFoundException($"找不到注入用文件[{dll}]");

            if (pid == -1) throw new Exception("找不到目标程序");

            string arg = MyJson1.ObjToString(args);

            return tPlainModLoaderInjector.Injector.InjectManaged((uint)pid, dll, typeof(InjectorGame), InjectorAction, arg);
        }

        private static int InjectorAction(string args)
        {
            Program.ProgramArg arg = null;
            try
            {
                arg = MyJson1.StringToObj<Program.ProgramArg>(args);
            }
            catch
            {
                arg = new Program.ProgramArg();
                arg.ProgramPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            }

            if (Log.File == null)
            {
                Log.SetPath(Path.Combine(arg.ProgramPath, InfoList.Files.Log));
                Log.Clear();

                DateTime time = DateTime.Now;
                ProgramInjector.Print($"初始化:{time.Year}.{time.Month}.{time.Day}");
            }

            try
            {
                ProgramInjector.Print($"已附加到程序");
                ProgramInjector.Print($"日志位置:[{Log.File}]");

                if (ContentPatch.Initialized) return -2;//如果已注入

                Initialize_AssemblyResolveEvent(arg);

                Type type = typeof(ContentPatch);
                ContentPatch cp = (ContentPatch)Activator.CreateInstance(type, true);

                while (cp.CanInitialize() == false) Thread.Sleep(1);//等待可以初始化

                try
                {
                    ProgramInjector.Print($"初始化内容补丁");
                    cp.Initialize(arg.IsDebug);
                    ProgramInjector.Print($"初始化内容补丁成功");

                    return 0;
                }
                catch (Exception ex)
                {
                    ProgramInjector.Print($"初始化内容补丁失败:{ex}");
                    return -3;
                }
            }
            catch (Exception ex)
            {
                ProgramInjector.Print($"未知异常:{ex}");
                return -1;
            }
        }

        public static void Initialize_AssemblyResolveEvent(Program.ProgramArg arg)
        {
            Initialize_AssemblyResolveEvent_Repeat();
            Initialize_AssemblyResolveEvent_AutoAdd(arg);
            Initialize_AssemblyResolveEvent_RepeatName();
        }

        public static void Initialize_AssemblyResolveEvent_Repeat()//用来处理重复加载程序集的问题
        {
            FieldInfo field = typeof(AppDomain).GetField("_AssemblyResolve", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            if (field == null) return;

            MulticastDelegate eventDelegate = field.GetValue(AppDomain.CurrentDomain) as MulticastDelegate;
            if (eventDelegate == null) return;

            Delegate[] eventDelegates = eventDelegate.GetInvocationList();
            List<ResolveEventHandler> events = new List<ResolveEventHandler>();

            for (int i = 0; i < eventDelegates?.Length; ++i)
            {
                ResolveEventHandler resolveEventHandler = eventDelegates[i] as ResolveEventHandler;
                if (resolveEventHandler == null) continue;

                events.Add(resolveEventHandler);
            }

            for (int i = 0; i < events.Count; ++i)
            {
                AppDomain.CurrentDomain.AssemblyResolve -= events[i];
            }

            AppDomain.CurrentDomain.AssemblyResolve += (s, e) =>
            {
                Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
                if (assemblies == null) return null;

                for (int i = 0; i < assemblies.Length; ++i)
                {
                    if (e.Name != assemblies[i].FullName) continue;

                    return assemblies[i];
                }

                return null;
            };

            for (int i = 0; i < events.Count; ++i)
            {
                AppDomain.CurrentDomain.AssemblyResolve += events[i];
            }
        }

        private static void Initialize_AssemblyResolveEvent_AutoAdd(Program.ProgramArg arg)//从目录找匹配的dll
        {
            string path = arg.ProgramPath;

            AppDomain.CurrentDomain.AssemblyResolve += (s, e) =>
            {
                string filePath = Path.Combine(path, new AssemblyName(e.Name).Name + ".dll");

                if (File.Exists(filePath) == false) return null;

                return Assembly.LoadFile(filePath);
            };
        }

        private static void Initialize_AssemblyResolveEvent_RepeatName()//处理服务端名称不同问题
        {
            AppDomain.CurrentDomain.AssemblyResolve += (s, e) =>
            {
                string[] ns = new string[] { "TerrariaServer", "Terraria" };

                if (new AssemblyName(e.Name).Name == "Terraria")
                    return AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(i => ns.Contains(i.GetName().Name));
                else return null;
            };
        }
    }
}

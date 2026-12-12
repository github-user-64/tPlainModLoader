using System;
using System.IO;

namespace tPlainModLoaderInjector
{
    internal static class ProgramInjector
    {
        private static Program.ProgramArg Arg = null;

        private static string InjectDllFilePath = null;

        private static LauncherConfig Config = null;
        private static string[] InjectorProgramName => Config?.GameProgramNames;

        /// <exception cref="Exception"></exception>
        public static void Start(Program.ProgramArg arg)
        {
            if (arg == null) throw new ArgumentNullException(nameof(arg));
            Arg = arg;
            Config = null;
            InjectDllFilePath = null;

            try
            {
                DateTime time = DateTime.Now;
                Program.Print($"初始化:{time.Year}.{time.Month}.{time.Day}");

                InitializeConfig();
                InitializeInject();

                Program.Print("初始化完成");
            }
            catch (Exception ex)
            {
                Program.Print($"初始化失败:{ex}");

                Console.ReadKey(true);
                return;
            }

            Console.Title = "tPlainModLoaderInjector";
            int pid = Arg.InjectorId;

            try
            {
                if (pid < 0)
                {
                    Program.Print("选择目标程序pid");
                    pid = ProcessUtils.SwitchPID(InjectorProgramName);
                }
            }
            catch (Exception ex)
            {
                Program.Print($"选择失败:{ex}");

                Console.ReadKey(true);
                return;
            }

            try
            {
                Program.Print($"尝试注入:{pid}");

                int state = InjectorGame.Injector(pid, InjectDllFilePath, Arg);
                string stateString = null;
                switch (state)
                {
                    case Program.InjectorState.Ok: stateString = "注入成功"; break;
                    case Program.InjectorState.OkOld: stateString = "已注入"; break;
                    case Program.InjectorState.InitFailure: stateString = "初始化内容失败"; break;
                    case Program.InjectorState.UnknownException: stateString = "未知异常"; break;
                    default: stateString = $"未知状态[{state}]"; break;
                }

                Program.Print(stateString);
            }
            catch (Exception ex)
            {
                Program.Print($"注入失败:{ex}");

                Console.ReadKey(true);
                return;
            }
        }

        private static void InitializeConfig()
        {
            Config = LauncherConfig.ReadOrSave(() =>
            {
                Program.Print("初始化配置失败,进行恢复");
                return new LauncherConfig();
            }, Arg.ProgramPath);

            //

            if (InjectorProgramName == null) throw new Exception("注入程序名列表为[null]");
            if (InjectorProgramName.Length < 1) throw new Exception($"注入程序名列表数量为[{InjectorProgramName.Length}]");

            string s = null;
            foreach (string i in InjectorProgramName)
            {
                if (s == null) s = $"[{i}]";
                else s = $"{s},[{i}]";
            }
            s = $"注入程序名列表:{s}";

            Program.Print(s);
        }

        private static void InitializeInject()
        {
            InjectDllFilePath = Path.Combine(Arg.ProgramPath, "tPlainModLoaderInjector.exe");
        }
    }
}

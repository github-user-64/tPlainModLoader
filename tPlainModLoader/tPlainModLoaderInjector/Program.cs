using System;
using System.IO;
using System.Reflection;
using System.Text;
using tContentPatch;
using tContentPatch.Utils;

namespace tPlainModLoaderInjector
{
    public static class Program
    {
        private static LauncherConfig LaunchConfig = null;
        private static string[] InjectorProgramName => LaunchConfig?.InjectorProgramName;

        public static string InjectDllFilePath = null;

        public static ProgramArg Arg = null;
        public class ProgramArg
        {
            public string ProgramPath = null;
            public int InjectorId = -1;

            public bool IsDebug = false;
            public bool IsEndExit = false;
            public bool IsNoInitLog = false;
            public bool IsAutoSwitch = false;
        }

        public static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            for (int i = 0; i < args?.Length; ++i)
            {
                try
                {
                    Arg = MyJson1.StringToObj<ProgramArg>(args[i]);
                    if (Arg != null) break;
                }
                catch { }
            }
            if (Arg == null) Arg = new ProgramArg();

            try
            {
                if (Arg.ProgramPath == null) Arg.ProgramPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (Directory.Exists(Arg.ProgramPath) != true)
                {
                    Console.WriteLine($"路径不存在:[{Arg.ProgramPath}]");
                    Console.ReadKey(true);
                    return;
                }

                if (Arg.IsNoInitLog != true)
                {
                    Log.SetPath(Path.Combine(Arg.ProgramPath, InfoList.Files.Log));
                    Log.Clear();
                }

                DateTime time = DateTime.Now;
                Print($"初始化:{time.Year}.{time.Month}.{time.Day}");

                Initialize_Config();
                Initialize_Inject();

                Print("初始化完成");
            }
            catch (Exception ex)
            {
                Print($"初始化失败:{ex}");

                Console.ReadKey(true);
                return;
            }

            Console.Title = "tPlainModLoaderInjector";
            int pid = Arg.InjectorId;

            try
            {
                if (pid < 0)
                {
                    Print("选择目标程序pid");
                    pid = ProcessUtils.SwitchPID(InjectorProgramName);
                }
            }
            catch (Exception ex)
            {
                Print($"选择失败:{ex}");

                Console.ReadKey(true);
                return;
            }

            int commandPort = -1;//接收指令的端口

            try
            {
                Print($"尝试注入:{pid}");

                int state = InjectorGame.Injector(pid, InjectDllFilePath, Arg);
                string stateString = null;
                switch (state)
                {
                    case 0: stateString = "注入失败"; break;
                    //case 1: stateString = "注入成功"; break;
                    //case 2: stateString = "已注入"; break;
                    case -1: stateString = "附加到进程失败"; break;
                    case -2: stateString = "初始化内容失败"; break;
                    case -3: stateString = "注入成功或已注入,但未启用指令接收"; break;
                    default: stateString = $"未知状态[{state}]"; break;
                }
                if (state > 1)
                {
                    stateString = $"注入成功或已注入,接收指令的端口[{state}]";
                    commandPort = state;
                }

                Print(stateString);
            }
            catch (Exception ex)
            {
                Print($"注入失败:{ex}");

                Console.ReadKey(true);
                return;
            }

            if (Arg.IsEndExit)
            {
                Console.WriteLine("注入结束自动关闭");
                return;
            }

            CommandTCP.Initialize(commandPort);
            CommandTCP.Run();
        }

        private static void Initialize_Config()
        {
            string path = Path.Combine(Arg.ProgramPath ?? string.Empty, "launchConfig.json");

            try
            {
                LaunchConfig = MyJson1.Get2<LauncherConfig>(path);

                return;
            }
            catch { }

            LaunchConfig = new LauncherConfig();

            try
            {
                MyJson1.Save(LaunchConfig, path);
            }
            catch { }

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

            Print(s);
        }

        private static void Initialize_Inject()
        {
            InjectDllFilePath = Path.Combine(Arg.ProgramPath, "tPlainModLoaderInjector.exe");
        }

        public static void Print(string s = null)
        {
            try
            {
                if (s == null) return;

                Log.Add($"{nameof(tPlainModLoaderInjector)}:{s}");
                Console.WriteLine(s);
            }
            catch { }
        }
    }
}

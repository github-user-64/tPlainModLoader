using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using tContentPatch;
using tContentPatch.Utils;

namespace tPlainModLoaderInjector
{
    public static class Program
    {
        public static string[] InjectorProgramName => launchConfig?.config?.InjectorProgramName;
        private static ConfigHelp<LauncherConfig> launchConfig = null;
        public static string ProgramPath = null;
        public static string InjectDllFilePath = null;

        public static bool IsAutoSwitch = false;
        public static bool IsDebug = false;

        public static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            IsAutoSwitch = args?.FirstOrDefault(i => i == "AutoSwitch") == "AutoSwitch";
            IsDebug = args?.FirstOrDefault(i => i == "Debug") == "Debug";
            bool IsNoInitLog = args?.FirstOrDefault(i => i == "NoInitLog") == "NoInitLog";
            bool IsEndExit = args?.FirstOrDefault(i => i == "EndExit") == "EndExit";

            try
            {
                ProgramPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (Directory.Exists(ProgramPath) == false)
                {
                    Console.WriteLine($"路径不存在:[{ProgramPath}]");
                    Console.ReadKey(true);
                    return;
                }

                if (IsNoInitLog != true)
                {
                    Log.SetPath(Path.Combine(ProgramPath, InfoList.Files.Log));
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
            int pid = -1;

            try
            {
                Print("选择目标程序pid");
                pid = ProcessUtils.SwitchPID(InjectorProgramName);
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

                Dictionary<string, object> injectorArg = new Dictionary<string, object>();
                injectorArg.Add("ProgramPath", ProgramPath);
                if (IsDebug) injectorArg.Add("Debug", null);

                int state = InjectorGame.Injector(pid, InjectDllFilePath, injectorArg);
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

            if (IsEndExit) return;

            CommandTCP.Initialize(commandPort);
            CommandTCP.Run();
        }

        private static void Initialize_Config()
        {
            launchConfig = new ConfigHelp<LauncherConfig>(Path.Combine(ProgramPath, "launchConfig.json"));
            launchConfig.UpdateConfig(() => new LauncherConfig());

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
            InjectDllFilePath = Path.Combine(ProgramPath, "tPlainModLoaderInjector.exe");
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

using System;
using System.IO;
using System.Reflection;
using tContentPatch;
using tContentPatch.Utils;

namespace tPlainModLoaderInjector
{
    public static class Program
    {
        public static class InjectorState
        {
            public const int None = 0;
            public const int Ok = -1;
            public const int OkOld = -2;
            public const int InitFailure = -3;
            public const int UnknownException = -4;
        }

        public class ProgramArg : tContentPatch.Command.MsgCommand.StartCommandClientArg_Injector
        {
            public bool IsDebug = false;

            public bool IsInjector = false;
            public int InjectorId = -1;
        }

        public static void Main(string[] args)
        {
            ProgramArg arg = InitializeArg(args);

            if (arg.ProgramPath == null) arg.ProgramPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (Directory.Exists(arg.ProgramPath) != true)
            {
                Console.WriteLine($"路径不存在[{arg.ProgramPath}]");
                Console.ReadKey(true);
                return;
            }

            if (Log.File == null) Log.SetPath(Path.Combine(arg.ProgramPath, InfoList.Files.Log));
            if (arg.IsNoInitLog != true) Log.Clear();

            //

            if (arg.IsInjector != true && arg.IsCommand != true)
            {
                Print("无操作");
                Console.ReadKey(true);
                return;
            }

            if (arg.IsInjector == true)
            {
                try
                {
                    ProgramInjector.Start(arg);
                }
                catch (Exception ex)
                {
                    Print($"注入操作失败:{ex}");

                    Console.ReadKey(true);
                    return;
                }
            }

            if (arg.IsCommand == true)
            {
                try
                {
                    Console.Title = $"{nameof(tPlainModLoaderInjector)}:指令窗口";

                    ProgramCommand.Start(arg, () =>
                    {
                        if (arg.IsEndExit) Environment.Exit(0);
                    });
                }
                catch (Exception ex)
                {
                    Print($"启动指令失败:{ex}");

                    Console.ReadKey(true);
                    return;
                }
            }

            Console.WriteLine("完成操作");
            if (arg.IsEndExit == true) return;
            Console.ReadKey(true);
        }

        private static ProgramArg InitializeArg(string[] args = null)
        {
            if (args == null || args.Length > 0 != true)
            {
                return new ProgramArg()
                {
                    IsInjector = true,
                };
            }

            for (int i = 0; i < args.Length; ++i)
            {
                try
                {
                    ProgramArg arg = MyJson1.StringToObj<ProgramArg>(args[i]);
                    if (arg != null) return arg;
                }
                catch { }
            }

            return new ProgramArg();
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

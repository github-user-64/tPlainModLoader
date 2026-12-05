using System;
using System.IO;
using System.Reflection;
using tContentPatch;
using tContentPatch.Utils;

namespace tPlainModLoaderInjector
{
    public static class Program
    {
        public class ProgramArg : tContentPatch.Command.MsgCommand.StartCommandClientArg_Injector
        {
            public bool IsDebug = false;
            
            public bool IsInjector = false;
            public int InjectorId = -1;
        }

        public static void Main(string[] args)
        {
            //Console.InputEncoding = Encoding.UTF8;
            //Console.OutputEncoding = Encoding.UTF8;

            ProgramArg arg = null;
            for (int i = 0; i < args?.Length; ++i)
            {
                try
                {
                    arg = MyJson1.StringToObj<ProgramArg>(args[i]);
                    if (arg != null) break;
                }
                catch { }
            }
            if (arg == null)
            {
                arg = new ProgramArg();
                arg.IsInjector = true;
            }

            if (arg.ProgramPath == null) arg.ProgramPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (Directory.Exists(arg.ProgramPath) != true)
            {
                Console.WriteLine($"路径不存在[{arg.ProgramPath}]");
                Console.ReadKey(true);
                return;
            }

            Log.SetPath(Path.Combine(arg.ProgramPath, InfoList.Files.Log));
            if (arg.IsNoInitLog != true) Log.Clear();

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
                    ProgramCommand.Start(arg);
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

using System;
using System.Diagnostics;
using System.Text;
using tContentPatch.Utils;

namespace tPlainModLoaderInjector
{
    public static class Program
    {
        public class ProgramArg
        {
            public string ProgramPath = null;
            public bool IsDebug = false;
            public bool IsNoInitLog = false;

            public bool IsInjector = false;
            public int InjectorId = -1;

            public bool IsCommand = false;
            public int CommandPort = -1;
        }

        public static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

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
            if (arg == null) arg = new ProgramArg();

            try
            {
                if (arg.IsInjector) ProgramInjector.Start(arg);
            }
            catch (Exception ex)
            {
                Print($"注入操作失败:{ex}");

                Console.ReadKey(true);
                return;
            }

            try
            {
                if (arg.IsCommand) ProgramCommand.Start(arg);
            }
            catch (Exception ex)
            {
                Print($"启动指令失败:{ex}");

                Console.ReadKey(true);
                return;
            }
        }

        public static void Print(string s = null)
        {
            try
            {
                if (s == null) return;

                Debug.WriteLine($"{nameof(tPlainModLoaderInjector)}:{s}");
                Console.WriteLine(s);
            }
            catch { }
        }
    }
}

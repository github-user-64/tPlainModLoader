using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using tContentPatch.Utils;
using tContentPatch.Utils.TCPUtils;

namespace tPlainModLoaderInjector
{
    internal static class ProgramCommand
    {
        private static TCPC tcpc = null;

        /// <exception cref="Exception"></exception>
        public static void Start(Program.ProgramArg arg)
        {
            if (arg == null) throw new ArgumentNullException(nameof(arg));

            //Console.InputEncoding = Encoding.Unicode;
            //Console.OutputEncoding = Encoding.Unicode;

            tcpc = new TCPC();
            tcpc.OnGot += s =>
            {
                if (s != null) Console.WriteLine(s);
            };

            _ = Task.Run(() =>
            {
                string s = "指令接收断开连接,现在无法发送和接收消息";

                try
                {
                    tcpc.Start(arg.IP, arg.Port);
                    Program.Print(s);
                }
                catch (Exception ex)
                {
                    Program.Print($"{s}:{ex}");
                }
                finally
                {
                    tcpc = null;
                }
            });

            while (tcpc != null)
            {
                try
                {
                    Thread.Sleep(1);

                    string s = Console.ReadLine();
                    if (s == null) continue;

                    tcpc.SendToServer(s);
                }
                catch (Exception ex)
                {
                    Program.Print($"发送消息时发生未知异常:{ex.Message}");
                }
            }
        }
    }
}

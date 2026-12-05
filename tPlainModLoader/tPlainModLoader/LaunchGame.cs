using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace tPlainModLoader
{
    internal static class LaunchGame
    {
        /// <exception cref="Exception"></exception>
        public static void Run(string injectorFilePath, string gameFilePath = null)
        {
            CheckPath(ref injectorFilePath, ref gameFilePath);

            Program.Print($"启动游戏程序[{gameFilePath}]");
            Process game = LaunchGame_(gameFilePath);
            Program.Print("启动游戏程序成功");

            Thread.Sleep(100);

            #region 附加调试器
            bool isDebug = Debugger.IsAttached;
            Program.Print($"是否调试:{isDebug}");

            if (isDebug)//在调试
            {
                //启动调试
                Exception ex = AttachDebugger.TryLaunchDebug(game);

                if (ex == null) Program.Print($"已将调试器附加到游戏进程:{game.Id}");
                else Program.Print($"将调试器附加到游戏进程失败:{ex}");
            }
            #endregion

            Program.Print($"启动注入程序[{injectorFilePath}]");
            LauncInjector(injectorFilePath, game, isDebug);
        }

        /// <exception cref="Exception"></exception>
        private static Process LaunchGame_(string gameFilePath)
        {
            Process game = new Process();
            game.StartInfo.FileName = gameFilePath;
            game.StartInfo.WorkingDirectory = Path.GetDirectoryName(gameFilePath);
            game.StartInfo.UseShellExecute = true;
            game.Start();

            return game;
        }

        /// <exception cref="Exception"></exception>
        private static void LauncInjector(string injectorFilePath, Process game, bool isDebug)
        {
            try
            {
                tPlainModLoaderInjector.Program.ProgramArg arg = new tPlainModLoaderInjector.Program.ProgramArg();
                arg.IsDebug = isDebug;
                arg.IsEndExit = true;
                arg.IsNoInitLog = true;
                arg.ProgramPath = Path.GetDirectoryName(injectorFilePath);

                arg.IsInjector = true;
                arg.InjectorId = game.Id;

                string s = tContentPatch.Utils.MyJson1.ObjToString(arg);
                tPlainModLoaderInjector.Program.Main(new string[] { s });
            }
            catch (Exception ex)
            {
                Program.Print($"参数转字符串失败:{ex}");

                tPlainModLoaderInjector.Program.Main(new string[0]);
            }
        }

        /// <exception cref="Exception"></exception>
        private static void CheckPath(ref string injectorFilePath, ref string gameFilePath)
        {
            if (File.Exists(injectorFilePath) != true) throw new FileNotFoundException($"注入程序不存在[{injectorFilePath}]");

            if (gameFilePath != null)
            {
                if (File.Exists(gameFilePath) != true) throw new FileNotFoundException($"游戏文件不存在[{gameFilePath}]");
                return;
            }

            string dir = Path.GetFullPath("../Terraria");

            string[] fileNames = { "Terraria.exe", "Terraria_v1.4.6.1.exe", "Terraria_v1.4.6.exe" };
            foreach (string i in fileNames)
            {
                string s = Path.Combine(dir, i);

                if (File.Exists(s) != true) continue;

                gameFilePath = s;
                return;
            }

            throw new Exception($"在目录中找不到游戏文件[{dir}]");
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using tContentPatch;
using tContentPatch.Utils;
using tPlainModLoaderInjector;

namespace tPlainModLoader
{
    internal partial class Program
    {
        private static LauncherConfig Config = null;

        private static string ProgramPath = null;
        private static string InjectorFilePath = null;
        private static string GameFilePath = null;

        public static void Main(string[] args)
        {
            string[] titles = new string[] { "tPlainModLoader", "固态泰拉瑞亚", "固态地面:)", "static tile", "this is 固态硬盘", "泰拉瑞亚!启动!",
                "简易模组加载器的意思是做的很简陋", "试试tModLoader", "你知道吗?传说有个叫tModLoader的比这个好一万倍!",
                "如果tPML崩溃了请冷静, 这是正常现象", "你让我怎么棱镜!", "按[Alt]和[F4]免费领取天顶剑", "Null", "1.4.6现已更新!",
                "修修补补又一年", "传奇BUG王[c/FF69B4:404]", "世纪之花灯泡", "希望新的启动方式不出bug",
                "哈!哈!你发现了彩蛋!"};
            Console.Title = titles[new Random().Next(0, titles.Length - 1)];

            try
            {
                ProgramPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                if (Directory.Exists(ProgramPath) != true)
                {
                    Console.WriteLine($"路径不存在:[{ProgramPath}]");
                    Console.ReadKey(true);
                    return;
                }

                Log.SetPath(Path.Combine(ProgramPath, InfoList.Files.Log));
                Log.Clear();
                DateTime time = DateTime.Now;
                Print($"初始化:{time.Year}.{time.Month}.{time.Day}");

                InitializeConfig();
                InitializeFilePath();

                Print("初始化完成");
            }
            catch (Exception ex)
            {
                Print($"初始化失败:{ex}");

                Console.ReadKey(true);
                return;
            }

            try
            {
                Print("启动");

                LaunchGame.Run(InjectorFilePath, GameFilePath);

                Console.WriteLine("启动完成自动关闭");
                return;
            }
            catch (Exception ex)
            {
                Print($"启动失败:{ex}");

                Console.ReadKey(true);
                return;
            }
        }

        /// <exception cref="Exception"></exception>
        private static void InitializeConfig()
        {
            Config = LauncherConfig.ReadOrSave(() =>
            {
                Print("初始化配置失败,进行恢复");
                return new LauncherConfig();
            }, ProgramPath);
        }

        /// <exception cref="Exception"></exception>
        private static void InitializeFilePath()
        {
            InjectorFilePath = Path.Combine(ProgramPath, "tPlainModLoaderInjector.exe");
            if (File.Exists(InjectorFilePath) != true) throw new FileNotFoundException($"注入程序不存在[{InjectorFilePath}]");

            GameFilePath = Config.GameFilePath;
            if (File.Exists(GameFilePath) == true) return;

            List<string> paths = new List<string>();
            if (GameFilePath != null)
            {
                Print($"游戏文件不存在[{GameFilePath}]");
                paths.Add(GameFilePath);
            }
            paths.Add("../Terraria/");
            paths.Add("../");

            foreach (string i in paths)
            {
                if (SearchSaveGameFile(Path.Combine(ProgramPath, i)) == true) return;
            }

            Print("找不到游戏文件,手动输入");
            InputGameFile();
        }

        private static bool SearchSaveGameFile(string path)
        {
            try
            {
                path = Path.GetFullPath(path);
                if (Directory.Exists(path) != true) throw new DirectoryNotFoundException($"目录不存在[{path}]");
                Print($"在目录查找[{path}]");

                if (Config.GameProgramNames == null) throw new Exception($"{nameof(LauncherConfig.GameProgramNames)}为[{Config.GameProgramNames}]");

                foreach (string i in Config.GameProgramNames)
                {
                    GameFilePath = Path.Combine(path, $"{i}.exe");

                    if (File.Exists(GameFilePath) != true)
                    {
                        Print($"不存在[{GameFilePath}]");
                        continue;
                    }

                    Print($"存在[{GameFilePath}]");

                    Config.GameFilePath = GameFilePath;
                    Config.TrySave(ProgramPath);

                    return true;
                }
            }
            catch (Exception ex)
            {
                Print(ex.Message);
            }
            return false;
        }

        /// <exception cref="Exception"></exception>
        private static void InputGameFile()
        {
            while (true)
            {
                Console.WriteLine("输入游戏文件或游戏目录:");
                GameFilePath = Console.ReadLine();

                Console.Clear();

                if (GameFilePath == null || GameFilePath == string.Empty) continue;

                if (File.Exists(GameFilePath) == true)
                {
                    Config.GameFilePath = GameFilePath;
                    Config.TrySave(ProgramPath);
                    return;
                }

                if (SearchSaveGameFile(GameFilePath) == true) return;

                Thread.Sleep(100);
            }
        }

        public static void Print(string s = null)
        {
            try
            {
                if (s == null) return;

                Log.Add($"{nameof(tPlainModLoader)}:{s}");
                Console.WriteLine(s);
            }
            catch { }
        }
    }
}

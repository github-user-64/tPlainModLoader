using System;
using System.IO;
using System.Reflection;
using tContentPatch;
using tContentPatch.Utils;

namespace tPlainModLoader
{
    internal partial class Program
    {
        private static LauncherConfig LaunchConfig = null;

        private static string ProgramPath = null;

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

                Initialize_Config();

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

                LaunchGame.Run(Path.Combine(ProgramPath, "tPlainModLoaderInjector.exe"), LaunchConfig.LauncherFilePath);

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

        private static void Initialize_Config()
        {
            string path = Path.Combine(ProgramPath ?? string.Empty, "launchConfig.json");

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

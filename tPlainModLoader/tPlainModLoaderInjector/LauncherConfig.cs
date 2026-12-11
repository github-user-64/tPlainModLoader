using System;
using System.IO;
using System.Text;
using tContentPatch.Utils;

namespace tPlainModLoaderInjector
{
    public class LauncherConfig
    {
        public string GameFilePath = null;
        public string[] GameProgramNames = { "Terraria", "Terraria_v1.4.6.2", "Terraria_v1.4.6", "TerrariaServer" };

        public static LauncherConfig ReadOrSave(Func<LauncherConfig> getSave, string path = null)
        {
            path = Path.Combine(path ?? string.Empty, "LaunchConfig.txt");
            LauncherConfig data = null;

            try
            {
                data = MyJson1.Get2<LauncherConfig>(path);
                if (data == null) throw new Exception("启动配置为空");

                return data;
            }
            catch { }

            try
            {
                string v = File.ReadAllText(path, Encoding.UTF8);
                v = v.Replace('\\', '/');

                data = MyJson1.StringToObj<LauncherConfig>(v);
                if (data == null) throw new Exception("启动配置为空");

                return data;
            }
            catch { }

            data = getSave();
            if (data == null) throw new Exception("启动配置为空,这里怎么可能为空,是不是改代码了! >:[");

            try
            {
                MyJson1.Save(data, path);
            }
            catch { }

            return data;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using tContentPatch.Utils;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 配置加载器
    /// </summary>
    internal class ConfigLoader : Loader
    {
        public readonly string ConfigDirectory = null;

        public ConfigLoader(string configDirectory) { ConfigDirectory = configDirectory; }

        /// <exception cref="Exception"></exception>
        protected override List<ModObject> OnLoad()
        {
            List<ModObject> mos = LoadModConfigList(ConfigDirectory);
            CheckLoadCancel();

            LoadModInfo(mos);
            CheckLoadCancel();

            return mos;
        }

        protected override void OnUnload() { }

        /// <exception cref="Exception"></exception>
        protected virtual List<ModObject> LoadModConfigList(string modsRootPath)
        {
            if (Directory.Exists(modsRootPath) != true) return new List<ModObject>();

            DirectoryInfo[] dis = new DirectoryInfo(modsRootPath).GetDirectories();
            if (dis?.Length > 0 != true) return new List<ModObject>();

            ProgressReset("加载模组配置", dis.Length);

            List<ModObject> mos = new List<ModObject>();

            foreach (DirectoryInfo di in dis)
            {
                try
                {
                    if (di == null) continue;

                    ProgressText($"加载模组配置:{di.Name}");

                    string filePath = Path.Combine(di.FullName, InfoList.Files.ModLoadConfig);

                    ModConfig config = LoadModConfig(filePath);

                    if (config == null) continue;
                    if (config.key == null) continue;
                    //未启用的也存着

                    mos.Add(new ModObject(config) { modPath = di.FullName });
                }
                catch { }

                CheckLoadCancel();
                ProgressNext();
            }

            return mos;
        }

        protected virtual void LoadModInfo(List<ModObject> mos)
        {
            foreach (ModObject mo in mos)
            {
                try
                {
                    string filePath = Path.Combine(mo.modPath, InfoList.Files.ModInfo);
                    if (File.Exists(filePath) != true) continue;

                    mo.info = MyJson1.Get2<ModInfo>(filePath);
                }
                catch { }
            }
        }

        protected virtual ModConfig LoadModConfig(string filePath)
        {
            try
            {
                return MyJson1.Get2<ModConfig>(filePath);
            }
            catch { }

            return null;
        }
    }
}

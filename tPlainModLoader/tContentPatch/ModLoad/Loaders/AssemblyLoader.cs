using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 程序集加载器
    /// </summary>
    internal class AssemblyLoader : Loader
    {
        protected readonly Loader configLoader = null;

        /// <exception cref="ArgumentNullException"></exception>
        public AssemblyLoader(Loader configLoader)
        {
            this.configLoader = configLoader ?? throw new ArgumentNullException(nameof(configLoader));
        }

        /// <exception cref="Exception"></exception>
        protected override List<ModObject> OnLoad()
        {
            List<ModObject> mos = configLoader.Load();
            mos = mos.Where(i => i.config.isEnable).ToList();
            CheckLoadCancel();

            CheckFrontMod(mos);
            CheckLoadCancel();

            LoadModAssembly(mos);
            CheckLoadCancel();

            return mos;
        }

        protected override void OnUnload() { }

        public override void ProgressGet(out int val, out int max, out string text)
        {
            if (configLoader.IsRuning) configLoader.ProgressGet(out val, out max, out text);
            else base.ProgressGet(out val, out max, out text);
        }

        /// <exception cref="Exception"></exception>
        protected virtual void CheckFrontMod(List<ModObject> mos)
        {
            ProgressReset("检查前置模组", mos.Count);

            foreach (ModObject mo in mos)
            {
                ContentPatch.PrintTry($"已加载模组配置:{mo.DisplayName}");

                ProgressText($"检查前置模组:{mo.DisplayName}");

                if (mo.config.frontModKeys == null) continue;

                foreach (string key in mo.config.frontModKeys)
                {
                    if (mos.Exists(i => i.config.key == key)) continue;

                    throw new Exception($"模组[{mo.DisplayName}]的前置未加载:[{key}]");
                }

                CheckLoadCancel();
                ProgressNext();
            }
        }

        /// <exception cref="Exception"></exception>
        protected virtual void LoadModAssembly(List<ModObject> mos)
        {
            ProgressReset("加载程序集", mos.Count);

            foreach (ModObject mo in mos)
            {
                string dllPath = mo.config.dllPath;
                if (dllPath == null) continue;
                string filePath = Path.Combine(mo.modPath, dllPath);

                if (File.Exists(filePath) != true) throw new Exception($"dll文件缺失:[{filePath}]");
                if (mo.config.dllPath == null) mo.config.dllPath = dllPath;

                ProgressText($"加载程序集:{mo.DisplayName}");

                //Assembly.LoadFile加载的程序集如果是同一个文件的话, 在当前应用程序域里就不会有重复的程序集
                //但在模组加载器为主项目的情况下, 重复加载模组会出现模组的state变量没变, 还是重新加载模组之前的值
                //应该是Assembly.LoadFile加载的文件没变化时就直接返回已有的程序集
                //而用模组为主项目的情况下没出现这情况, 因该是运行时模组文件重新生成, 所以Assembly.LoadFile就会重新加载
                //所以使用Assembly.Load(File.ReadAllBytes())加载, 防止出现这情况
                //注意, 使用Assembly.Load(File.ReadAllBytes())加载会导致加载的程序集获取不到Location

                //mo.assembly = Assembly.LoadFile(filePath);
                mo.assembly = Assembly.Load(File.ReadAllBytes(filePath));

                ContentPatch.PrintTry($"已加载程序集:{filePath}");

                CheckLoadCancel();
                ProgressNext();
            }
        }
    }
}

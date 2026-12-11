using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using tContentPatch.ModLoad;

namespace tContentPatch.Content
{
    internal static class CreateMod
    {
        public static readonly HashSet<string> TextExtension = new HashSet<string>()
        {
            ".slnx",
            ".csproj",
            ".user",
            ".cs",
            ".targets",
        };

        public static readonly Dictionary<string, string> ResourceNames = new Dictionary<string, string>()
        {
            { "{{ModName}}.slnx", "{{ModName}}.slnx" },
            { "{{ModName}}.csproj", "{{ModName}}.csproj" },
            { "{{ModName}}.csproj.user", "{{ModName}}.csproj.user" },
            { "ConfigPublic.targets", "ConfigPublic.targets" },
            { "ico.png", "ico.png" },
            { "ThisMod.cs", "ThisMod.cs" },
            { "ModifyInterfaceLayers.cs", "ModifyInterfaceLayers.cs" },
        };

        public class Info
        {
            public string DisplayName = null;
            public string ModName = null;
            public string FullPath = null;

            public bool QuickButton = false;
            public bool QuickSetting = false;

            public bool PatchInit = false;
        }

        /// <exception cref="Exception"></exception>
        public static void Create(Info info)
        {
            Check(info);
            ContentPatch.PrintTry($"{nameof(CreateMod)}:创建路径:{info.FullPath}");

            if (Directory.Exists(info.FullPath))
            {
                if (Directory.GetDirectories(info.FullPath).Length > 0) throw new Exception("目录不为空");
                if (Directory.GetFiles(info.FullPath).Length > 0) throw new Exception("目录不为空");
            }
            else
            {
                Directory.CreateDirectory(info.FullPath);
            }

            CreateFile(info);
        }

        /// <exception cref="Exception"></exception>
        public static void Check(Info info)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            if (string.IsNullOrEmpty(info.ModName)) throw new Exception("模组名称不可为空");
            if (string.IsNullOrEmpty(info.FullPath)) throw new Exception("创建路径不可为空");

            info.ModName = info.ModName.Trim();
            info.FullPath = Path.Combine(info.FullPath.Trim(), info.ModName);
            info.FullPath = Path.GetFullPath(info.FullPath);

            CodeDomProvider cdp = CodeDomProvider.CreateProvider("C#");

            if (cdp.IsValidIdentifier(info.ModName) != true) throw new Exception($"模组名称不可用:[{info.ModName}]");

            Assembly[] ass = AppDomain.CurrentDomain.GetAssemblies();
            foreach (Assembly i in ass)
            {
                if (i.GetName().Name == info.ModName) throw new Exception($"模组名称和已有的程序集重名:[{info.ModName}]和[{i.FullName}]");
            }
        }

        /// <exception cref="Exception"></exception>
        public static void CreateFile(Info info)
        {
            Assembly assembly = typeof(CreateMod).Assembly;

            Dictionary<string, string> kvs = GetFormat(info.ModName, info);
            string namePr = $"{typeof(CreateMod).FullName}.Files.";

            foreach (KeyValuePair<string, string> i in GetResourceNames(info))
            {
                string name = $"{namePr}{i.Key}";

                string file = Format(i.Value, kvs, "{{", "}}");
                file = Path.Combine(info.FullPath, file);

                ContentPatch.PrintTry($"{nameof(CreateMod)}:复制文件到:{file}");

                Directory.CreateDirectory(Path.GetDirectoryName(file));

                using (Stream stream = assembly.GetManifestResourceStream(name))
                {
                    if (TextExtension.Contains(Path.GetExtension(name)))
                    {
                        using (StreamReader sr = new StreamReader(stream))
                        {
                            string content = sr.ReadToEnd();
                            content = Format(content, kvs, "{{", "}}");
                            File.WriteAllText(file, content);
                        }
                    }
                    else
                    {
                        using (FileStream fs = File.Create(file))
                        {
                            stream.CopyTo(fs);
                        }
                    }
                }
            }

            //

            ModConfig modconfig = new ModConfig();
            modconfig.key = info.ModName;
            modconfig.version = "1.0";
            modconfig.isEnable = true;
            modconfig.dllPath = $"{info.ModName}.dll";
            Utils.MyJson1.Save(modconfig, Path.Combine(info.FullPath, InfoList.Files.ModLoadConfig));

            ModInfo modinfo = new ModInfo();
            modinfo.name = info.DisplayName;
            Utils.MyJson1.Save(modinfo, Path.Combine(info.FullPath, InfoList.Files.ModInfo));
        }

        public static Dictionary<string, string> GetResourceNames(Info info)
        {
            Dictionary<string, string> names = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> i in ResourceNames) names.Add(i.Key, i.Value);

            if (info.PatchInit) names.Add("Patch.PatchInit.cs", "Patch/PatchInit.cs");
            if (info.QuickButton) names.Add("ModLinkage.ModQuickButton.cs", "ModLinkage/ModQuickButton.cs");
            if (info.QuickSetting) names.Add("ModLinkage.ModQuickSetting.cs", "ModLinkage/ModQuickSetting.cs");

            return names;
        }

        /// <exception cref="Exception"></exception>
        public static Dictionary<string, string> GetFormat(string modName, Info info)
        {
            Dictionary<string, string> kvs = new Dictionary<string, string>();
            kvs.Add("ModName", modName);
            kvs.Add("DllTerraria", typeof(Terraria.Main).Assembly.Location);
            kvs.Add("tPMLDllPath", Path.GetDirectoryName(typeof(ContentPatch).Assembly.Location));

            string CompileFiles = string.Empty;
            Func<string, string> get = s => $"\n    <Compile Include=\"{s}\" />";

            if (info.PatchInit) CompileFiles += get("Patch\\PatchInit.cs");
            if (info.QuickButton) CompileFiles += get("ModLinkage\\ModQuickButton.cs");
            if (info.QuickSetting) CompileFiles += get("ModLinkage\\ModQuickSetting.cs");

            kvs.Add("CompileFiles", CompileFiles);

            return kvs;
        }

        public static string Format(string s, Dictionary<string, string> kvs, string left, string right)
        {
            List<string> ss = new List<string>();

            int index = 0;
            while (index < s.Length)
            {
                int index1 = s.IndexOf(left, index);
                if (index1 < 0)
                {
                    ss.Add(GetRange(s, index, s.Length - 1));
                    break;
                }
                ss.Add(GetRange(s, index, index1 - 1));
                index1 += left.Length;

                int index2 = s.IndexOf(right, index1);
                if (index2 < 0) throw new Exception($"未找到right:{right}");
                index2 -= 1;

                string key = GetRange(s, index1, index2);
                if (kvs.TryGetValue(key, out string val) != true) throw new Exception($"找不到{key}的值");

                index = index2 + right.Length + 1;
                ss.Add(val);
            }

            StringBuilder sb = new StringBuilder();
            foreach (string i in ss) sb.Append(i);

            return sb.ToString();
        }

        private static string GetRange(string s, int index1, int index2)
        {
            int len = index2 + 1 - index1;
            if (len < 1) return string.Empty;

            return s.Substring(index1, len);
        }
    }
}
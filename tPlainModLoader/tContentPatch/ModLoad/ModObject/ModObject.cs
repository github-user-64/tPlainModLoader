using System;
using System.Reflection;
using tContentPatch.Utils;

namespace tContentPatch.ModLoad
{
    /// <summary>
    /// 模组对象
    /// </summary>
    public class ModObject
    {
        /// <exception cref="ArgumentNullException"></exception>
        public ModObject(ModConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            this.config = config;
        }

        /// <summary>
        /// 返回<see cref="ModInfo.name"/>, 为<see langword="null"/>时返回<see cref="ModConfig.key"/>
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public string DisplayName => info?.name ?? config.key ?? throw new NullReferenceException();

        /// <summary>
        /// 模组文件夹
        /// </summary>
        public string modPath = null;
        /// <summary>
        /// 模组程序集, 未加载时为<see langword="null"/>
        /// </summary>
        public Assembly assembly = null;
        /// <summary>
        /// 模组加载配置
        /// </summary>
        public ModConfig config = null;
        /// <summary>
        /// 模组信息
        /// </summary>
        public ModInfo info = null;

        /// <summary>
        /// 复制模组对象的字段, <see cref="config"/>,<see cref="info"/>也为复制对象
        /// </summary>
        /// <param name="mo"></param>
        /// <returns></returns>
        public static ModObject Copy(ModObject mo)
        {
            mo = CopyClass.CopyField(mo, mo.config);
            if (mo.config != null) mo.config = ModConfig.Copy(mo.config);
            if (mo.info != null) mo.info = ModInfo.Copy(mo.info);

            return mo;
        }
    }
}

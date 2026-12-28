using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace tContentPatch.ModLoad
{
    internal static class LoaderUtils
    {
        internal static List<targetType> CreateInstance<targetType>(Assembly assembly)
        {
            //Type[] type = assembly.GetExportedTypes();
            Type[] type = assembly.GetTypes();

            List<Type> types = type.ToList().FindAll(
                t => t.IsClass && t.IsAbstract == false &&
                typeof(targetType).IsAssignableFrom(t));

            if (types.Count < 1) return null;

            List<targetType> instance = new List<targetType>();

            foreach (Type t in types)
            {
                targetType obj = (targetType)Activator.CreateInstance(t);
                instance.Add(obj);
            }

            return instance;
        }

        /// <summary>
        /// 从程序集中加载对应类型, <paramref name="type"/>为<see cref="ModType"/><br/>
        /// 如果是<see langword="abstract"/>或<see cref="ModType.CanLoad"/>返回<see langword="false"/>则不加载<br/>
        /// 找不到返回<see langword="null"/>
        /// </summary>
        public static List<ModType> CreateInstance(Type type, Assembly assembly)
        {
            List<Type> types = assembly.GetTypes().ToList().FindAll(t =>
            t.IsAbstract == false &&
            type.IsAssignableFrom(t));

            if (types.Count < 1) return null;

            List<ModType> instance = new List<ModType>();

            foreach (Type t in types)
            {
                ModType obj = (ModType)Activator.CreateInstance(t);

                if (obj.CanLoad() == true) instance.Add(obj);
            }

            return instance;
        }

        internal static void ForHelp<T>(List<T> list, Action<T> item, ModObject mo, string exMsg)
        {
            if (list == null) return;

            for (int i = 0; i < list.Count; ++i)
            {
                try
                {
                    item.Invoke(list[i]);
                }
                catch (Exception ex)
                {
                    string msg = string.Format(exMsg, mo.info?.name ?? mo.config.key, ex.Message);

                    throw new Exception(msg, ex);
                }
            }
        }
    }
}

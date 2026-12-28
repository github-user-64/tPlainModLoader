using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using tContentPatch.ModPatch;

namespace tContentPatch.ModLoad
{
    /// <summary>
    /// 已加载的继承了<typeparamref name="T"/>的实例
    /// </summary>
    public static class ModInstances<T> where T : ModType
    {
        /// <summary/>
        public static readonly List<T> Instances = new List<T>();
        /// <summary/>
        public static int Count => Instances.Count;

        /// <exception cref="Exception"></exception>
        public static void For(Action<T> action)
        {
            foreach (T i in Instances) action(i);
        }
    }

    internal static class ModInstances
    {
        private static readonly Dictionary<Type, IList> Lists = new Dictionary<Type, IList>();
        public static int Count => Lists.Count;

        private static readonly List<Type> _Types = new List<Type>();
        public static IEnumerable<Type> Types => _Types;

        private static readonly List<Action> Loads = new List<Action>();
        private static readonly List<Action> Unloads = new List<Action>();

        #region 删除
        public static readonly Dictionary<string, Dictionary<Type, IList>> Objs = new Dictionary<string, Dictionary<Type, IList>>();
        #endregion

        /// <exception cref="Exception"></exception>
        static ModInstances()
        {
            RegistLoad<Mod>();
            RegistLoad<ModSetting>();
            RegistLoad<ModNetPacket>();
            RegistLoad(new Patch_Main());
            RegistLoad(new Patch_Player());
            RegistLoad(new Patch_NPC());
            RegistLoad(new Patch_Item());
            RegistLoad(new Patch_Projectile());
            RegistLoad(new Patch_Chest());
            RegistLoad(new Patch_WorldFile());
            RegistLoad(new Patch_WorldGen());
            RegistLoad(new Patch_TileLightScanner());
            RegistLoad(new Patch_RemadeChatMonitor());
            RegistLoad(new Patch_RemoteClient());
            RegistLoad(new Patch_NetMessage());
            RegistLoad(new Patch_MessageBuffer());
        }

        /// <exception cref="Exception"></exception>
        private static void RegistLoad<T>(PatchLoader<T> loader = null) where T : ModType
        {
            Type type = typeof(T);

            Lists.Add(type, ModInstances<T>.Instances);
            _Types.Add(type);

            if (loader == null) return;

            Loads.Add(() => loader.Load(ModInstances<T>.Instances));
            Unloads.Add(() => loader.Unload());
        }

        /// <exception cref="Exception"></exception>
        public static void Load()
        {
            foreach (Action i in Loads) i();
        }

        /// <exception cref="Exception"></exception>
        public static void Unload()
        {
            foreach (Action i in Unloads) i();

            foreach (KeyValuePair<Type, IList> i in Lists)
            {
                i.Value.Clear();
            }
        }

        /// <exception cref="Exception"></exception>
        public static void Add(Type type, List<ModType> instances)
        {
            foreach (ModType i in instances) Lists[type].Add(i);

            #region 删除
            foreach (ModType i in instances)
            {
                Objs.TryGetValue(i.Mod.config.key, out var obj);
                if (obj == null)
                {
                    obj = new Dictionary<Type, IList>();
                    Objs[i.Mod.config.key] = obj;
                }

                obj.TryGetValue(type, out var list);
                if (list == null)
                {
                    list = new List<ModType>();
                    obj[type] = list;
                }

                list.Add(i);
            }
            #endregion
        }

        #region 删除
        /// <exception cref="Exception"></exception>
        public static List<T> Get<T>(ModObject mo)
        {
            Objs.TryGetValue(mo.config.key, out var obj);
            if (obj == null) return null;

            obj.TryGetValue(typeof(T), out var list);
            if (list == null) return null;

            List<T> v = new List<T>();
            foreach (var i in list) v.Add((T)i);

            return v;
        }
        #endregion

        /// <exception cref="Exception"></exception>
        public static void For(Action<ModType> action)
        {
            foreach (KeyValuePair<Type, IList> kv in Lists)
            {
                foreach (ModType obj in kv.Value)
                {
                    action(obj);
                }
            }
        }

        /// <exception cref="Exception"></exception>
        public static void ForReverse(Action<ModType> action)
        {
            foreach (KeyValuePair<Type, IList> kv in Lists.Reverse())
            {
                foreach (ModType obj in kv.Value)
                {
                    action(obj);
                }
            }
        }
    }
}

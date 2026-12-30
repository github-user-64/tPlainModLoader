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
        private static readonly List<Action> PatchLoads = new List<Action>();
        private static readonly List<Action> PatchUnloads = new List<Action>();

        private static readonly Dictionary<Type, IList> Mods = new Dictionary<Type, IList>();
        public static int AllCount { get; private set; } = 0;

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
            Mods.Add(typeof(T), ModInstances<T>.Instances);

            if (loader == null) return;

            PatchLoads.Add(() => loader.Load(ModInstances<T>.Instances));
            PatchUnloads.Add(() => loader.Unload());
        }

        /// <exception cref="Exception"></exception>
        public static void Register(Type type, List<ModType> instances)
        {
            foreach (ModType i in instances) Mods[type].Add(i);

            AllCount += instances.Count;
        }

        /// <exception cref="Exception"></exception>
        public static void LoadPatch()
        {
            foreach (Action i in PatchLoads) i();
        }

        /// <exception cref="Exception"></exception>
        public static void UnloadPatch()
        {
            foreach (Action i in PatchUnloads) i();

            foreach (KeyValuePair<Type, IList> i in Mods) i.Value.Clear();

            AllCount = 0;
        }

        /// <exception cref="Exception"></exception>
        public static void For(Action<ModType> action)
        {
            foreach (KeyValuePair<Type, IList> kv in Mods)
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
            foreach (KeyValuePair<Type, IList> kv in Mods.Reverse())
            {
                foreach (ModType obj in kv.Value)
                {
                    action(obj);
                }
            }
        }

        /// <exception cref="Exception"></exception>
        public static List<T> ModToInstances<T>(ModObject mo) where T : ModType
        {
            string key = mo.config.key;

            return ModInstances<T>.Instances.Where(i => i.Mod.config.key == key).ToList();
        }

        /// <exception cref="Exception"></exception>
        public static void TypeFor(Action<Type> action)
        {
            foreach (KeyValuePair<Type, IList> i in Mods) action(i.Key);
        }
    }
}

using System.Collections.Generic;
using System.IO;

namespace tContentPatch.Content.Network
{
    internal static class ModNetworkPacket
    {
        private static readonly Dictionary<string, ModNetPacket> kv = new Dictionary<string, ModNetPacket>();

        public static void Clear()
        {
            kv.Clear();
        }

        public static void Register(List<ModNetPacket> mod)
        {
            mod.ForEach(i => Register(i));
        }

        public static void Register(ModNetPacket mod)
        {
            kv.Add(mod.key, mod);
        }

        public static void Deserialize(BinaryReader reader, int userId)
        {
            string key = reader.ReadString();
            if (kv.ContainsKey(key) == false) return;

            kv[key].Deserialize(reader, userId);
        }

        public static void OnGetNotice(int userId)
        {
            foreach (KeyValuePair<string, ModNetPacket> i in kv)
            {
                try
                {
                    i.Value.OnGetNotice(userId);
                }
                catch { }
            }
        }
    }
}

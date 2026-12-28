using System.Collections.Generic;

namespace tContentPatch.ModPatch
{
    internal class PatchLoader<T>
    {
        protected static T[] mod = null;

        public void Load(List<T> list) => mod = list.ToArray();
        public void Unload() => mod = null;
    }
}

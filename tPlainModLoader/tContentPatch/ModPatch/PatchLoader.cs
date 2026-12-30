using System.Collections.Generic;

namespace tContentPatch.ModPatch
{
    internal class PatchLoader<T>
    {
        protected virtual T[] Patchs { get; set; } = null;

        public void Load(List<T> list) => Patchs = list.ToArray();
        public void Unload() => Patchs = null;
    }
}

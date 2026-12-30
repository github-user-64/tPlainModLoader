using System.Collections.Generic;

namespace tContentPatch.ModPatch
{
    internal class PatchLoader<T>
    {
        protected virtual T[] Patchs { get; set; } = null;

        public virtual void Load(List<T> list) => Patchs = list.ToArray();
        public virtual void Unload() => Patchs = null;
    }
}

namespace tContentPatch.ModLoad
{
    /// <summary>
    /// 模组类型
    /// </summary>
    public abstract class ModType
    {
        /// <summary>
        /// 该模组的<see cref="ModObject"/>
        /// </summary>
        public ModObject MO { get; internal set; } = null;

        /// <summary>
        /// 模组加载
        /// <br/>调用时<see cref="Mod"/>会先于其它<see cref="ModType"/>
        /// <para/>加载顺序:
        /// <br/>-><see cref="Mod.AddPatch"/>
        /// <br/>-><see cref="Load"/>
        /// <br/>-><see cref="ModSetting.ReadLoad"/>
        /// <br/>-><see cref="Initialize"/>
        /// <br/>-><see cref="Loaded"/>
        /// <br/>-><see cref="Mod.LoadedAddPatch"/>
        /// </summary>
        public virtual void Load() { }
        /// <summary>
        /// <see cref="ModSetting.Load(object)"/>后调用
        /// </summary>
        public virtual void Initialize() { }
        /// <summary>
        /// <see cref="Initialize"/>后调用
        /// </summary>
        public virtual void Loaded() { }
        /// <summary>
        /// 模组卸载时
        /// </summary>
        public virtual void Unload() { }
        /// <summary>
        /// 如果返回<see langword="false"/>则不加载
        /// </summary>
        public virtual bool CanLoad() => true;
    }
}

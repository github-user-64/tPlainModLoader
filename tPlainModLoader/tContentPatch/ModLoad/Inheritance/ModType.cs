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
        public ModObject Mod { get; internal set; } = null;

        /// <summary>
        /// 模组加载时
        /// </summary>
        public virtual void Load() { }
        /// <summary>
        /// <see cref="Load"/>后调用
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

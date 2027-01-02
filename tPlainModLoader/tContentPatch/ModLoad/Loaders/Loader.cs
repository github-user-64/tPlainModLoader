using System;
using System.Collections.Generic;

namespace tContentPatch.ModLoad.Loaders
{
    /// <summary>
    /// 加载器
    /// </summary>
    internal abstract class Loader : ILoaderState
    {
        protected readonly object lock_state = new object();

        public LoadState State { get; protected set; } = LoadState.None;
        /// <summary>
        /// 加载中, 卸载中, 取消中
        /// </summary>
        public virtual bool IsRuning => State == LoadState.Loading || State == LoadState.Unloading || State == LoadState.Canceling;
        protected string StateText = null;
        protected int Progress = 0;
        protected int ProgressMax = 0;

        /// <summary>
        /// 设置并返回<see cref="State"/>
        /// </summary>
        protected virtual LoadState SetState(Func<LoadState, LoadState> action)
        {
            lock (lock_state) { State = action(State); }

            return State;
        }

        /// <summary>
        /// 加载
        /// </summary>
        /// <exception cref="Exception"></exception>
        public virtual List<ModObject> Load()
        {
            try
            {
                SetState(v =>
                {
                    if (v == LoadState.Loading) throw new Exception("加载中不可加载");
                    if (v == LoadState.Unloading) throw new Exception("卸载中不可加载");
                    if (v != LoadState.CanLoad) throw new Exception("当前不可加载");
                    if (IsRuning == true) throw new Exception("当前不可加载");

                    return LoadState.Loading;
                });//加载中

                ProgressReset("加载中");
                CheckLoadCancel();

                List<ModObject> mos = OnLoad();
                CheckLoadCancel();

                SetState(v => LoadState.Loaded);//加载成功

                ProgressText("加载完成");
                return mos;
            }
            catch (Exception ex)
            {
                SetState(v => LoadState.LoadFailed);//加载失败

                ProgressReset("加载失败");
                throw ex;
            }
        }

        /// <summary>
        /// 卸载
        /// </summary>
        public virtual void Unload()
        {
            //卸载中
            if (SetState(v => IsRuning == true ? v : LoadState.Unloading) != LoadState.Unloading) return;

            ProgressReset("卸载中");
            OnUnload();

            ProgressText("卸载完成");
            SetState(v => v = LoadState.CanLoad);//可以加载
        }

        /// <summary>
        /// 取消加载
        /// </summary>
        public virtual void CancelLoad()
        {
            SetState(v => v != LoadState.Loading ? v : LoadState.Canceling);//取消中
        }

        /// <summary>
        /// 检查加载取消
        /// </summary>
        /// <exception cref="ModLoadCancelException"></exception>
        protected virtual void CheckLoadCancel()
        {
            if (State != LoadState.Canceling) return;

            ProgressText("正在取消");
            throw new ModLoadCancelException();
        }

        protected virtual List<ModObject> OnLoad() => null;
        protected virtual void OnUnload() { }

        #region 进度
        protected virtual void ProgressReset(string text = null, int max = 1)
        {
            Progress = 0;
            ProgressMax = max < 1 ? 1 : max;
            ProgressText(text);
        }

        protected virtual void ProgressNext()
        {
            if (Progress + 1 <= ProgressMax) ++Progress;
        }

        protected virtual void ProgressText(string text = null)
        {
            StateText = text;
        }

        public virtual void ProgressGet(out int val, out int max, out string text)
        {
            val = Progress;
            max = ProgressMax;
            text = StateText;
        }
        #endregion
    }

    internal interface ILoaderState
    {
        void ProgressGet(out int val, out int max, out string text);
    }

    internal enum LoadState
    {
        /// <summary>无</summary>
        None,
        /// <summary>可以加载</summary>
        CanLoad,
        /// <summary>加载中</summary>
        Loading,
        /// <summary>加载成功</summary>
        Loaded,
        /// <summary>加载失败</summary>
        LoadFailed,
        /// <summary>取消中</summary>
        Canceling,
        /// <summary>卸载中</summary>
        Unloading,
    }

    /// <summary>
    /// 是用于取消模组加载而抛出的异常
    /// </summary>
    internal class ModLoadCancelException : Exception { }
}

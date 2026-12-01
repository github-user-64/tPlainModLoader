using EnvDTE;
using EnvDTE80;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace tPlainModLoader
{
    internal static class AttachDebugger
    {
        /// <summary>
        /// 对<paramref name="p"/>启动调试. 出现异常时返回异常, 无异常时返回<see langword="null"/><para/>
        /// 优先使用<paramref name="VS_DTE_Version"/>作为VS调试
        /// </summary>
        public static Exception TryLaunchDebug(System.Diagnostics.Process p, string VS_DTE_Version = null)
        {
            try
            {
                if (p == null) throw new ArgumentNullException(nameof(p));
                LaunchDebug(p, VS_DTE_Version);

                return null;
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        ///<summary>
        /// 对<paramref name="p"/>启动调试<para/>
        /// 优先使用<paramref name="VS_DTE_Version"/>作为VS调试
        ///</summary>
        /// <exception cref="Exception"/>
        public static void LaunchDebug(System.Diagnostics.Process p, string VS_DTE_Version = null)
        {
            DTE2 dte = GetVisualStudioInstance(VS_DTE_Version);
            if (dte == null) throw new Exception("无法获取VisualStudio实例");

            Processes processes = dte.Debugger.LocalProcesses;

            foreach (Process proc in processes)
            {
                if (proc.ProcessID != p.Id) continue;

                proc.Attach();
                return;
            }

            throw new Exception($"在VS进程列表中未找到PID:{p.Id}");
        }

        /// <summary>
        /// 通过COM接口获取运行中的VS实例.<para/>
        /// 从以下查找符合的实例:<br/>
        /// <paramref name="VS_DTE_Version"/>(不为<see langword="null"/>时)<br/>
        /// VisualStudio.DTE<br/>
        /// VisualStudio.DTE.17.0<br/>
        /// VisualStudio.DTE.16.0<br/>
        /// VisualStudio.DTE.15.0<br/>
        /// </summary>
        /// <exception cref="Exception"/>
        private static DTE2 GetVisualStudioInstance(string VS_DTE_Version = null)
        {
            List<string> names = new List<string>();
            if (VS_DTE_Version != null) names.Add(VS_DTE_Version);
            names.Add("VisualStudio.DTE");
            names.Add("VisualStudio.DTE.17.0");//2022
            names.Add("VisualStudio.DTE.16.0");//2019
            names.Add("VisualStudio.DTE.15.0");//2017

            foreach (string i in names)
            {
                try
                {
                    //获取运行中的VS实例
                    DTE2 dte = Marshal.GetActiveObject(i) as DTE2;

                    if (dte != null) return dte;
                }
                catch { }
            }

            return null;
        }
    }
}

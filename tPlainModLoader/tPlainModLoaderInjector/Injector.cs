using System;

namespace tPlainModLoaderInjector
{
    internal static class Injector
    {
        public static int InjectManaged(uint tID, string dllPath, Type type, Func<string, int> action, string args)
        {
            string namespaceAclass = type.FullName;
            string method = action.Method.Name;

            //附加一个进程到指定线程上运行
            _ = FastWin32.Diagnostics.Injector.InjectManaged(tID, dllPath, namespaceAclass, method, args, out int returnV);
            /// 附加到其它线程上的函数需要返回int, 需要string参数
            /// 附加到其它线程上的函数会脱离当前线程到指定线程上运行

            return returnV;
        }
    }
}

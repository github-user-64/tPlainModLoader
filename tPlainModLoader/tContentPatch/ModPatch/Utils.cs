using System;
using tContentPatch.Utils;

namespace tContentPatch.ModPatch
{
    internal static class ListHelp
    {
        public static void ForTry<T>(this T[] list, Action<T> action)
        {
            if (list == null || action == null) return;

            try
            {
                foreach (T item in list)
                {
                    try
                    {
                        action(item);
                    }
                    catch (Exception ex)
                    {
                        OutputDebug.OutputException(ex, 2);
                    }
                }
            }
            catch (Exception ex)
            {
                OutputDebug.OutputException(ex);
            }
        }

        /// <summary>
        /// 全部为<see langword="true"/>时返回<see langword="true"/>
        /// <br/>所有<paramref name="list"/>都会执行
        /// </summary>
        public static bool ForTry<T>(this T[] list, Func<T, bool> action)
        {
            if (list == null || action == null) return true;

            try
            {
                bool result = true;

                foreach (T item in list)
                {
                    try
                    {
                        result &= action(item);
                    }
                    catch (Exception ex)
                    {
                        OutputDebug.OutputException(ex, 2);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                OutputDebug.OutputException(ex);
                return true;
            }
        }
    }
}

using System;

namespace tPlainModLoaderInjector
{
    internal static class ProgramCommand
    {
        /// <exception cref="Exception"></exception>
        public static void Start(Program.ProgramArg arg)
        {
            if (arg == null) throw new ArgumentNullException(nameof(arg));
        }
    }
}

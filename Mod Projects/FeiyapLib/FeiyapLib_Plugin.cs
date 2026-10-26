using System;
using System.Reflection;
using ChronoArkMod.Plugin;

namespace FeiyapLib
{
    /// <summary>
    /// 共享库入口。依赖它的模组要排在本模组下面，才能引用这里的类型。
    /// </summary>
    [PluginConfig("FeiyapLib", "Feiyap", "1.0.0")]
    public class FeiyapLib_Plugin : ChronoArkPlugin
    {
        public override void Initialize()
        {
            AppDomain.CurrentDomain.AssemblyResolve += ResolveAlreadyLoaded;
        }

        public override void Dispose()
        {
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveAlreadyLoaded;
        }

        /// <summary>
        /// 模组程序集是按字节加载的，依赖方要靠这里找回已经加载的 FeiyapLib。
        /// </summary>
        private static Assembly ResolveAlreadyLoaded(object sender, ResolveEventArgs args)
        {
            string name = new AssemblyName(args.Name).Name;
            Assembly[] loaded = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < loaded.Length; i++)
            {
                try
                {
                    if (loaded[i].GetName().Name == name)
                    {
                        return loaded[i];
                    }
                }
                catch
                {
                }
            }
            return null;
        }
    }
}

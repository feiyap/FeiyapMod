using System.Reflection;
using ChronoArkMod.Plugin;
using HarmonyLib;

namespace Callisto
{
    [PluginConfig("Callisto", "Callisto", "0.1.0")]
    public class Callisto_Plugin : ChronoArkPlugin
    {
        private Harmony harmony;

        public override void Dispose()
        {
            if (this.harmony != null)
            {
                this.harmony.UnpatchSelf();
                this.harmony = null;
            }
        }

        public override void Initialize()
        {
            this.harmony = new Harmony(this.GetGuid());
            this.harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
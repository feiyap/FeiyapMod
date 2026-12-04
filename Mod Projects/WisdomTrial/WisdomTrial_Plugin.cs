using ChronoArkMod.Plugin;
using HarmonyLib;

namespace WisdomTrial
{
    [PluginConfig("WisdomTrial", "WisdomTrial", "1.0.0")]
    public class WisdomTrial_Plugin : ChronoArkPlugin
    {
        private Harmony harmony;

        public override void Dispose()
        {
            if (this.harmony != null)
            {
                this.harmony.UnpatchSelf();
            }
        }

        public override void Initialize()
        {
            ZhuLucy.RegisterSkinKey();
            this.harmony = new Harmony(base.GetGuid());
            this.harmony.PatchAll();
        }
    }
}

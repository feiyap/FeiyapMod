using System;
using ChronoArkMod.Plugin;
using HarmonyLib;

namespace YakumoYukari
{
    /// <summary>
    /// 八云紫模组插件入口，负责注册 Harmony 补丁。
    /// </summary>
    [PluginConfig("YakumoYukari", "Feiyap", "2.0.0")]
    public class YakumoYukari_Plugin : ChronoArkPlugin
    {
        private Harmony harmony;

        public override void Dispose()
        {
            if (this.harmony != null)
            {
                this.harmony.UnpatchSelf();
            }
            TalentTreeUI.DestroyUI();
        }

        public override void Initialize()
        {
            this.harmony = new Harmony(base.GetGuid());
            this.harmony.PatchAll();
        }

        public override void OnModLoaded()
        {
            base.OnModLoaded();
            this.OnModSettingUpdate();
        }
    }
}

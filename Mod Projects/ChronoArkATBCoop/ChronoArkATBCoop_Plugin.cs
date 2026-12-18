using ChronoArkATBCoop.Core;
using ChronoArkMod.Plugin;
using HarmonyLib;
using UnityEngine;

namespace ChronoArkATBCoop
{
    /// <summary>
    /// 《超时空方舟》行动条联机模式 (ATB Co-op) 插件入口
    /// </summary>
    public class ChronoArkATBCoop_Plugin : ChronoArkPlugin
    {
        private Harmony _harmony;

        public override void Initialize()
        {
            _harmony = new Harmony(base.GetGuid());
            _harmony.PatchAll();
            CoopRuntimeHost.EnsureInitialized();
            Debug.Log("[ChronoArkATBCoop] 已加载行动条 + Steamworks P2P 联机全套补丁（按 F8 打开联机大厅）。");
        }

        public override void Dispose()
        {
            if (_harmony != null)
            {
                _harmony.UnpatchSelf();
                _harmony = null;
            }
            Debug.Log("[ChronoArkATBCoop] 已卸载行动条补丁。");
        }

        public override void OnModLoaded()
        {
            base.OnModLoaded();
            this.OnModSettingUpdate();
        }
    }
}

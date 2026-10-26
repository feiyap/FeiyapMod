using System.Reflection;
using ChronoArkMod.Plugin;
using HarmonyLib;

namespace Valentina
{
    [PluginConfig("Valentina", "Valentina", "0.1.0")]
    public class Valentina_Plugin : ChronoArkPlugin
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

    /// <summary>
    /// 命中判定已经算出会打中时，改成闪避这次攻击。
    /// </summary>
    [HarmonyPatch(typeof(BattleChar), "DodgeCheck")]
    public static class ValentinaDodgePatch
    {
        [HarmonyPostfix]
        public static void Postfix(BattleChar __instance, SkillParticle SP, ref bool __result)
        {
            if (__result || __instance == null)
            {
                return;
            }
            B_Valentina_Eye eye = __instance.BuffReturn(ModItemKeys.Buff_B_Valentina_Eye, false) as B_Valentina_Eye;
            if (eye != null && eye.TryDodgeThisAttack(SP))
            {
                __result = true;
            }
        }
    }
}

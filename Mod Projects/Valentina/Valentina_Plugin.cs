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
            if (__instance == null)
            {
                return;
            }
            if (FromAlly(__instance, SP))
            {
                __result = false;
                return;
            }
            if (__result)
            {
                return;
            }
            B_Valentina_Eye eye = __instance.BuffReturn(ModItemKeys.Buff_B_Valentina_Eye, false) as B_Valentina_Eye;
            if (eye != null && eye.TryDodgeThisAttack(SP))
            {
                __result = true;
            }
        }

        /// <summary>
        /// 施法者是其他友方时，这次技能来自队友。
        /// </summary>
        public static bool FromAlly(BattleChar self, SkillParticle SP)
        {
            if (self == null || self.Info == null || self.Info.KeyData != ModItemKeys.Character_Valentina || SP == null)
            {
                return false;
            }
            BattleChar caster = SP.UseStatus;
            if (caster == null && SP.SkillData != null)
            {
                caster = SP.SkillData.Master;
            }
            return caster != null && caster != self && caster.Info != null && caster.Info.Ally;
        }
    }
}

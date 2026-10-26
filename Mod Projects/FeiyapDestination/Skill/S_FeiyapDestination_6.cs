using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 月将盈：对全体敌人剑痕；完全真法力获剑圣心。
    /// </summary>
    public class S_FeiyapDestination_6 : Skill_Extended, IP_SkillUse_Target, IPreferTrueAp
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (hit == null || SP == null || SP.SkillData == null || SP.SkillData.MySkill == null
                || SP.SkillData.MySkill.KeyID != ModItemKeys.Skill_S_FeiyapDestination_6)
            {
                return;
            }
            if (TrueAp.LastFullyTrue)
            {
                SkillUtil.GainKenshin(this.BChar, 1, 2);
            }
        }
    }
}

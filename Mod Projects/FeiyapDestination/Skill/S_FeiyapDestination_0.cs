using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 胧夜舟：命中/暴击转真法力（剑痕与剑圣心由 SE 施加）。
    /// </summary>
    public class S_FeiyapDestination_0 : Skill_Extended, IP_SkillUse_Target
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP == null || SP.SkillData == null || SP.SkillData.MySkill == null
                || SP.SkillData.MySkill.KeyID != ModItemKeys.Skill_S_FeiyapDestination_0)
            {
                return;
            }
            TrueAp.ConvertNormalToTrue(1);
            if (Cri)
            {
                TrueAp.ConvertNormalToTrue(1);
            }
        }
    }
}

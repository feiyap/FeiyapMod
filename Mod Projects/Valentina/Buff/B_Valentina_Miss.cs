using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 怎么，打不中吗？：闪避下一次攻击，并给攻击者叠 1 层烧伤和震颤。
    /// </summary>
    public class B_Valentina_Miss : Buff, IP_Dodge
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.PerfectDodge = true;
        }

        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char != this.BChar || ValentinaDodgePatch.FromAlly(this.BChar, SP))
            {
                return;
            }
            ValentinaAudio.Play(ValentinaAudio.Dodge);
            BattleChar attacker = SP != null && SP.SkillData != null ? SP.SkillData.Master : null;
            this.SelfDestroy(false);
            if (attacker != null && !attacker.IsDead)
            {
                attacker.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn, this.BChar, false, 0, false, 1, false);
                attacker.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Tremor, this.BChar, false, 0, false, 1, false);
            }
        }
    }
}

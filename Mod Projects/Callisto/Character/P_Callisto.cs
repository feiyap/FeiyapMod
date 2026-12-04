using ChronoArkMod.Template;

namespace Callisto
{
    /// <summary>
    /// 一生之作：提比娅。开战生成闭馆。
    /// 敌人受到的痛苦伤害由观察增益转发，因为受伤回调只通知挨打的那个人。
    /// </summary>
    public class P_Callisto : Passive_Char, IP_BattleStart_Ones, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void BattleStart(BattleSystem Ins)
        {
            CallistoUtil.AttackApplying = false;
            this.StampWatchers();
            if (this.BChar == null || this.BChar.MyTeam == null)
            {
                return;
            }
            Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_Callisto_Close, this.BChar, this.BChar.MyTeam);
            if (skill == null)
            {
                return;
            }
            this.BChar.MyTeam.Add(skill, true);
        }

        public void Turn()
        {
            CallistoUtil.AttackApplying = false;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.StampWatchers();
        }

        void StampWatchers()
        {
            if (this.BChar == null || BattleSystem.instance == null)
            {
                return;
            }
            CallistoUtil.ForEachEnemy(enemy => CallistoUtil.Stamp(enemy, this.BChar, ModItemKeys.Buff_B_Callisto_PainWatch));
            CallistoUtil.ForEachAlly(ally => CallistoUtil.Stamp(ally, this.BChar, ModItemKeys.Buff_B_Callisto_HurtWatch));
        }
    }
}

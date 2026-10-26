using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 月下美人：攻击+3、闪避+5%；回合开始转真法力；增益层数变化时本回合叠攻。
    /// </summary>
    public class E_FeiyapDestination_0 : EquipBase, IP_PlayerTurn, IP_BuffAddAfter, IP_BuffRemove
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 3;
            this.PlusStat.dod = 5;
        }

        public void Turn()
        {
            TrueAp.ConvertNormalToTrue(1);
        }

        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker != this.BChar || addedbuff == null || addedbuff.BuffData == null)
            {
                return;
            }
            if (addedbuff.BuffData.Key == ModItemKeys.Buff_B_FeiyapDestination_EquipAtk)
            {
                return;
            }
            // 仅增益层数变化
            if (addedbuff.BuffData.Debuff)
            {
                return;
            }
            this.BChar.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_EquipAtk, this.BChar, false, 0, false, 1, false);
        }

        public void BuffRemove(BattleChar buffMaster, Buff buff)
        {
            if (buffMaster != this.BChar || buff == null || buff.BuffData == null)
            {
                return;
            }
            if (buff.BuffData.Key == ModItemKeys.Buff_B_FeiyapDestination_EquipAtk)
            {
                return;
            }
            if (buff.BuffData.Debuff)
            {
                return;
            }
            this.BChar.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_EquipAtk, this.BChar, false, 0, false, 1, false);
        }
    }
}

using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 大死一番：获得莲心时额外抽 1 张。
    /// </summary>
    public class B_FeiyapDestination_Daishi : Buff, IP_BuffAddAfter
    {
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker != this.BChar || addedbuff == null || addedbuff.BuffData == null)
            {
                return;
            }
            if (addedbuff.BuffData.Key == ModItemKeys.Buff_B_FeiyapDestination_Lianxin)
            {
                if (BattleSystem.instance != null)
                {
                    BattleSystem.instance.AllyTeam.CharacterDraw(this.BChar, null);
                }
            }
        }
    }
}

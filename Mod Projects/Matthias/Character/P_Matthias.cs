using ChronoArkMod.Template;

namespace Matthias
{
    /// <summary>
    /// 战斗开始时获得复仇账簿和封印之剑。
    /// </summary>
    public class P_Matthias : Passive_Char, IP_BattleStart_Ones
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void BattleStart(BattleSystem Ins)
        {
            if (this.BChar == null)
            {
                return;
            }
            this.BChar.BuffAdd(ModItemKeys.Buff_B_Matthias_Ledger, this.BChar, false, 0, false, -1, false);
            this.BChar.BuffAdd(ModItemKeys.Buff_B_Matthias_Seal, this.BChar, false, 0, false, -1, false);
        }
    }
}

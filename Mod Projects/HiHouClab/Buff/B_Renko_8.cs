namespace HiHouClab
{
    /// <summary>
    /// 登天吞云
    /// 倒计时期间把目标受到的伤害改为 0，并记下减免值。
    /// 层数由七石之狼离栏时减掉，不要在这里按列表有没有技能来销毁：
    /// 结束回合会先把技能移出列表，前摇期间两个列表都找不到它，但 SkillCastingQuit 还没走。
    /// </summary>
    public class B_Renko_8 : Buff, IP_DamageTakeChange
    {
        public int Recorded;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit != this.BChar || this.DestroyBuff)
            {
                return Dmg;
            }

            // 预览只改显示，不记账。
            if (Preview)
            {
                return 0;
            }

            Recorded += Dmg;
            return 0;
        }
    }
}

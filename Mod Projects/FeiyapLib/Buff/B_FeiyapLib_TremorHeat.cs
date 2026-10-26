namespace FeiyapLib
{
    /// <summary>
    /// 震颤-灼热：引爆时按烧伤层数与自身层数分别结算。
    /// </summary>
    public class B_FeiyapLib_TremorHeat : TremorBuff
    {
        public override void Burst(BattleChar user)
        {
            if (user == null || this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            Buff burnBuff = this.BChar.BuffReturn(ModItemKeys.Buff_B_FeiyapLib_Burn, false);
            int burn = burnBuff != null && !burnBuff.DestroyBuff ? burnBuff.StackNum : 0;
            if (burn + this.StackNum <= 0)
            {
                return;
            }
            this.PlayHit();
            int amount = PainAmount(user, burn + this.StackNum);
            if (amount > 0)
            {
                this.BChar.Damage(user, amount, false, true, false, 0, false, false, false);
            }
        }
    }
}

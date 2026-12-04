using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 心-不光彩：速度 +1。施加减益时多 1 层且持续时间翻倍。呼吸法提高伤害并减伤，最多计 10 层。
    /// </summary>
    public class B_Valentina_Heart : Buff, IP_BuffAddAfter
    {
        private static bool AddingExtra;

        public override void Init()
        {
            base.Init();
            this.PlusStat.spd = 1;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.spd = 1;
            Buff breathBuff = this.BChar.BuffReturn(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, false);
            int breath = breathBuff != null && !breathBuff.DestroyBuff ? breathBuff.StackNum : 0;
            if (breath > 10)
            {
                breath = 10;
            }
            this.PlusPerStat.Damage = 3 * breath;
            this.PlusStat.DMGTaken = -3 * breath;
        }

        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (AddingExtra || BuffUser != this.BChar || addedbuff == null || addedbuff.DestroyBuff || addedbuff.BuffData == null || stackBuff == null)
            {
                return;
            }
            if (!addedbuff.BuffData.Debuff || addedbuff.BuffData.Key == ModItemKeys.Buff_B_Valentina_Heart)
            {
                return;
            }
            int remain = stackBuff.RemainTime;
            if (remain > 0)
            {
                remain *= 2;
                stackBuff.RemainTime = remain;
            }
            AddingExtra = true;
            BuffTaker.BuffAdd(addedbuff.BuffData.Key, this.BChar, false, 0, false, remain > 0 ? remain : -1, false);
            AddingExtra = false;
        }
    }
}

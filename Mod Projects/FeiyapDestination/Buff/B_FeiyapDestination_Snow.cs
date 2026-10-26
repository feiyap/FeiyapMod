using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 雪将至：持续时间结束时造成最大体力 50% 的痛苦伤害。
    /// </summary>
    public class B_FeiyapDestination_Snow : Buff
    {
        private bool _exploded;

        public override void DestroyByTurn()
        {
            this.Explode();
            base.DestroyByTurn();
        }

        public override void SelfdestroyPlus()
        {
            this.Explode();
            base.SelfdestroyPlus();
        }

        private void Explode()
        {
            if (this._exploded || this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            this._exploded = true;
            int dmg = (int)(this.BChar.GetStat.maxhp * 0.5f);
            if (dmg > 0)
            {
                this.BChar.Damage(this.BChar, dmg, false, true, false, 0, false, false, false);
            }
        }

        public override string DescExtended()
        {
            int a = this.BChar != null ? (int)(this.BChar.GetStat.maxhp * 0.5f) : 0;
            // 在代码侧强制上色，避免 GDE 被覆盖后丢失颜色标签
            return "持续时间结束时，受到 <color=purple>" + a + " 痛苦伤害</color><color=#00E5EE>(自身最大体力值的50%)</color>。";
        }
    }
}

using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 剑圣心：持有期间降低受到的伤害。
    /// </summary>
    public class B_FeiyapDestination_Kenshin : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = -25f;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.DMGTaken = -25f;
        }

        public override string NameExtended(string Name)
        {
            return SkillUtil.InfiniteStackName(this, Name);
        }
    }
}

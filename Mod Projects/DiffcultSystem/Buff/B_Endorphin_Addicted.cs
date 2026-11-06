namespace DiffcultSystem
{
    /// <summary>
    /// 食髓知味：受到伤害 +33%，持续 2 回合。
    /// </summary>
    public class B_Endorphin_Addicted : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = 33f;
        }
    }
}

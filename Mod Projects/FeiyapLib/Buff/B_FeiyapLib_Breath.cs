using ChronoArkMod.Template;

namespace FeiyapLib
{
    /// <summary>
    /// 呼吸法：每层暴击率 +5%。
    /// </summary>
    public class B_FeiyapLib_Breath : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.cri = 5 * this.StackNum;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.cri = 5 * this.StackNum;
        }
    }
}

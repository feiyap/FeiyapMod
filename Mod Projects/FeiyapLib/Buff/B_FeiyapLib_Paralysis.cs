using ChronoArkMod.Template;

namespace FeiyapLib
{
    /// <summary>
    /// 麻痹：每层攻击力 -10%。
    /// </summary>
    public class B_FeiyapLib_Paralysis : Buff
    {
        public override void Init()
        {
            base.Init();
            this.ApplyAttackDown();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.ApplyAttackDown();
        }

        private void ApplyAttackDown()
        {
            this.PlusPerStat.Damage = -10 * this.StackNum;
        }
    }
}

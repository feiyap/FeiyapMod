using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 装备共鸣：本回合每层提高 5% 伤害。
    /// </summary>
    public class B_FeiyapDestination_EquipAtk : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 5 * this.StackNum;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusPerStat.Damage = 5 * this.StackNum;
        }
    }
}

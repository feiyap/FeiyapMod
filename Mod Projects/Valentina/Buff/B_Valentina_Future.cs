using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 加速的未来：每层攻击力 +1、速度 +1。
    /// </summary>
    public class B_Valentina_Future : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = this.StackNum;
            this.PlusStat.spd = this.StackNum;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = this.StackNum;
            this.PlusStat.spd = this.StackNum;
        }
    }
}

using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 剑痕：减防；满 7 层时额外提高受伤，回合结束重置为 1 层。
    /// </summary>
    public class B_FeiyapDestination_Pozhan : Buff, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.RefreshStat();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.RefreshStat();
        }

        private void RefreshStat()
        {
            this.PlusStat.def = -5f * this.StackNum;
            if (this.StackNum >= 7)
            {
                this.PlusStat.DMGTaken = 10f * this.StackNum;
            }
            else
            {
                this.PlusStat.DMGTaken = 0f;
            }
        }

        public void TurnEnd()
        {
            if (this.StackNum < 7)
            {
                return;
            }
            // 满层后回合结束重置为 1 层
            while (this.StackNum > 1)
            {
                this.SelfStackDestroy();
            }
        }

        public override string DescExtended()
        {
            string user = this.Usestate_F != null && this.Usestate_F.Info != null
                ? this.Usestate_F.Info.Name
                : "";
            int a = SkillUtil.AtkPer(this.Usestate_F, 0.10f);
            // 在代码侧强制上色，避免 GDE 被覆盖后丢失颜色标签
            return "每层-5%防御力。叠加至7层后，每层额外使受到伤害量+10%，回合结束时重置至 1 层。部分技能会撕裂伤口，此时每层<color=#E74C3C>剑痕</color>会造成 <color=purple>"
                + a + " 点痛苦伤害</color><color=#FF7A33>(" + user + "攻击力的10%)</color>。";
        }
    }
}

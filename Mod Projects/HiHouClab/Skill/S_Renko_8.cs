namespace HiHouClab
{
    /// <summary>
    /// 七石之狼、登天吞云
    /// 倒计时期间，目标受到的伤害降低为0，并记录减免的伤害值。
    /// 这个技能造成的伤害增加记录的伤害值。
    /// 这个技能从倒计时栏离开时，这个技能立即释放。
    /// 当前记录伤害值：&a
    /// </summary>
    public class S_Renko_8 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit
    {
        public BattleChar saveTarget = null;
        public bool isFlag = false;
        public int saveDamage = 0;

        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (isFlag && saveTarget != null)
            {
                B_Renko_8 protection = saveTarget.BuffReturn("B_Renko_8") as B_Renko_8;
                if (protection != null)
                {
                    saveDamage = protection.Recorded;
                }
            }

            this.SkillBasePlus.Target_BaseDMG = saveDamage;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            saveTarget = ThisSkill.Target;
            isFlag = true;
            saveDamage = 0;
            if (saveTarget != null)
            {
                saveTarget.BuffAdd("B_Renko_8", this.BChar);
            }
        }

        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            SnapshotAndRelease(ThisSkill);

            // 倒计时自然结束时，引擎会在这之后自行释放。这里只处理被提前移出倒计时栏的情况。
            if (ThisSkill != null && ThisSkill.CastSpeed > 0)
            {
                ThisSkill.Use();
            }

            saveTarget = null;
            isFlag = false;
        }

        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", saveDamage.ToString());
        }

        private void SnapshotAndRelease(CastingSkill ThisSkill)
        {
            BattleChar target = saveTarget;
            if (target == null && ThisSkill != null)
            {
                target = ThisSkill.Target;
            }

            if (target != null)
            {
                B_Renko_8 protection = target.BuffReturn("B_Renko_8") as B_Renko_8;
                if (protection != null)
                {
                    saveDamage = protection.Recorded;
                    // 减掉这一张对应的层数。还剩层数时，这一下会被后续的七石之狼吞进 Recorded。
                    protection.SelfStackDestroy();
                }
            }

            this.SkillBasePlus.Target_BaseDMG = saveDamage;
        }
    }
}

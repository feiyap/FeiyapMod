public class S_TW_Red_R1_Plus : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		PlusSkillPerStat.Damage = -(int)Misc.PerToNum(MySkill.MySkill.Effect_Target.DMG_Per, 50f);
		MySkill.isExcept = true;
		MySkill.FreeUse = true;
		MySkill.PlusHit = true;
		MySkill.NoAttackTimeWait = true;
	}
}

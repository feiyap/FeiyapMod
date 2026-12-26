public class SkillExtended_ShadowPriest_5_0 : Skill_Extended
{
	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", SkillBasePlus.Target_BaseHeal.ToString());
	}

	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseHeal = (int)(Misc.PerToNum(BChar.GetStat.atk, MySkill.MySkill.Effect_Target.HEAL_Per) / 3f);
	}
}

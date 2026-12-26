public class Trisha_5_Ex : Skill_Extended
{
	public int UseNum;

	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", UseNum.ToString());
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc);
	}

	public override void Init()
	{
		base.Init();
		UseNum = 3;
	}

	public override void SkillUseHandBefore()
	{
		UseNum--;
		base.SkillUseHandBefore();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		BuffIconStackNum = UseNum;
		if (UseNum == 1)
		{
			MySkill.Disposable = true;
		}
	}
}

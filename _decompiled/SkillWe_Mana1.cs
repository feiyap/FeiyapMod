public class SkillWe_Mana1 : Skill_Extended, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		APChange = 1;
	}

	public override void HandInit()
	{
		APChange = 1;
	}

	public override void UsedDeckInit()
	{
		APChange = 1;
	}

	public void TurnEnd()
	{
		APChange = 0;
	}
}

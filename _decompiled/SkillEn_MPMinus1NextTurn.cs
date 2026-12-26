public class SkillEn_MPMinus1NextTurn : Skill_Extended, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void HandInit()
	{
		base.HandInit();
		APChange = 0;
	}

	public override void UsedDeckInit()
	{
		base.UsedDeckInit();
		APChange = 0;
	}

	public void TurnEnd()
	{
		APChange--;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1)
		{
			return true;
		}
		return false;
	}
}

public class SkillEn_Priest_0 : PriestPBase
{
	public override void FixedUpdate()
	{
		if (PassiveDraw)
		{
			APChange = -2;
		}
		else
		{
			APChange = 0;
		}
		base.FixedUpdate();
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

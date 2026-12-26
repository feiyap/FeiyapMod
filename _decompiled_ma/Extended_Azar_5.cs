using System.Collections.Generic;

public class Extended_Azar_5 : Skill_Extended, IP_SkillUse_Team
{
	public int UseNum;

	public override void Init()
	{
		base.Init();
		UseNum = 0;
	}

	public override void FixedUpdate()
	{
		APChange = -UseNum;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		UseNum = 0;
	}

	public void SkillUseTeam(Skill skill)
	{
		if (!skill.NotCount && skill.AP <= 1)
		{
			UseNum++;
		}
		else if (skill.AP <= 0)
		{
			UseNum++;
		}
	}
}

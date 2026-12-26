using System.Collections.Generic;

public class S_LucyC_0 : Skill_Extended, IP_WaitButton, IP_SkillUseHand_Team, IP_PlayerTurn
{
	public bool Flag
	{
		set
		{
			if (value)
			{
				PlusSkillStat.cri = 100f;
			}
			else
			{
				PlusSkillStat.cri = 0f;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void FixedUpdate()
	{
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.WaitCount++;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill != MySkill)
		{
			Flag = false;
		}
	}

	public void Turn()
	{
		Flag = false;
	}

	public void UseWaitButton()
	{
		Flag = true;
	}
}

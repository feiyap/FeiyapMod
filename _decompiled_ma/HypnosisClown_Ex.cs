using System.Collections.Generic;

public class HypnosisClown_Ex : Skill_Extended
{
	public B_HypnosisClown_P MainBuff;

	public override void FixedUpdate()
	{
		if (MainBuff == null || MainBuff.DestroyBuff || MainBuff.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
		base.FixedUpdate();
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill)
			{
				num = i;
			}
		}
		if (!MainBuff.State)
		{
			if (num % 2 == 0)
			{
				SelfDestroy();
			}
		}
		else if (num % 2 != 0)
		{
			SelfDestroy();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
	}
}

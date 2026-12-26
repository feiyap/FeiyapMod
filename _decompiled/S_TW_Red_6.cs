using System.Collections.Generic;

public class S_TW_Red_6 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int num = 0;
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count >= 1)
		{
			Skill skill = BattleSystem.instance.AllyTeam.Skills_Deck[0];
			if (skill != null)
			{
				foreach (Skill_Extended allExtended in skill.AllExtendeds)
				{
					allExtended.FixedUpdate();
				}
			}
			num = BattleSystem.instance.AllyTeam.Skills_Deck[0].AP;
		}
		SkillBasePlus.Target_BaseDMG = (int)((float)num * (BChar.GetStat.atk * 0.4f));
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.4f)).ToString());
	}
}

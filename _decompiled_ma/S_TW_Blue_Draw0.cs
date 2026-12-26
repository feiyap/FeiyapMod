using System.Collections.Generic;
using I2.Loc;

public class S_TW_Blue_Draw0 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Skills_Deck.Count >= 3 && BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a == MySkill) != null)
		{
			return base.DescExtended(desc).Replace("&a", "<b>" + BattleSystem.instance.AllyTeam.Skills_Deck[2].MySkill.Name + "</b>");
		}
		return base.DescExtended(desc).Replace("&a", ScriptLocalization.CharText_TW_Blue.Draw_Null);
	}

	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
	}
}

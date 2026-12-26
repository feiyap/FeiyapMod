using System.Collections.Generic;
using I2.Loc;

public class S_TW_Blue_5_0 : Skill_Extended
{
	public BattleChar SelectedTarget;

	public string GetCharname
	{
		get
		{
			if (SelectedTarget == null)
			{
				return ScriptLocalization.CharText_SilverStein.Null;
			}
			if (SelectedTarget.IsLucyNoC)
			{
				return ScriptLocalization.StoryNames.Lucy;
			}
			return SelectedTarget.Info.Name;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.9f)).ToString()).Replace("&b", ((int)(BChar.GetStat.reg * 0.4f)).ToString())
			.Replace("&c", GetCharname);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!SelectedTarget.IsLucy)
		{
			SelectedTarget.Heal(BChar, 90, 0, 0);
			return;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(BChar, 40, 0, 0);
		}
	}
}

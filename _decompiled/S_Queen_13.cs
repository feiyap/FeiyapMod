using System.Collections.Generic;
using GameDataEditor;

public class S_Queen_13 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.5f)).ToString()).Replace("&b", ((int)(BChar.GetStat.reg * 0.8f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		new List<Buff>();
		Targets[0].Damage(BChar, (int)(BChar.GetStat.reg * 0.5f), Cri: false, Pain: true);
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar != Targets[0])
			{
				aliveChar.Heal(BChar, 80, 0, 0);
			}
		}
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_Queen_13_T, BChar);
	}
}

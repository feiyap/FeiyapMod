using System.Collections.Generic;
using GameDataEditor;

public class S_Lian_4 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		int num = 5;
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills);
		list.Remove(MySkill);
		if (list.Count < 5)
		{
			num = list.Count;
		}
		for (int i = 0; i < num; i++)
		{
			list[i].ExtendedAdd("Ex_Lian_4");
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_Lian_4_T, BChar);
		}
	}
}

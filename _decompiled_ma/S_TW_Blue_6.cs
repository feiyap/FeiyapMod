using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Blue_6 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)MySkill.TargetHeal * 0.8f)).ToString()).Replace("&b", ((int)((float)MySkill.TargetHeal * 0.65f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int targetHeal = MySkill.TargetHeal;
		List<BattleChar> list = new List<BattleChar>();
		List<BattleChar> list2 = new List<BattleChar>();
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_TW_Red_3_T))
			{
				list.Add(aliveChar);
			}
		}
		foreach (BattleChar aliveChar2 in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar2.BuffFind(GDEItemKeys.Buff_B_TW_Blue_2_T))
			{
				list2.Add(aliveChar2);
			}
		}
		foreach (BattleChar item in list)
		{
			item.Damage(BChar, (int)((float)targetHeal * 0.8f), Cri: false);
		}
		foreach (BattleChar item2 in list2)
		{
			item2.Heal(BChar, (int)((float)targetHeal * 0.65f), Cri: false);
		}
	}
}

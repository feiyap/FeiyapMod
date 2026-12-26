using System.Collections.Generic;

public class S_Joey_12 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].Info.Ally)
		{
			if (BattleSystem.instance.AllyList.Count == 1)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
			{
				if (BattleSystem.instance.AllyTeam.AliveChars[i] == Targets[0])
				{
					num = i;
				}
			}
			List<BattleAlly> allyList = BattleSystem.instance.AllyList;
			List<BattleChar> list = new List<BattleChar>();
			if (allyList.Count > num + 1)
			{
				list.Add(allyList[num + 1]);
			}
			else
			{
				list.Add(allyList[0]);
			}
			if (list.Count != 0)
			{
				Targets.AddRange(list);
			}
		}
		else if (BattleSystem.instance.EnemyList.Count != 1)
		{
			int Mynum = 0;
			List<BattleEnemy> list2 = (Targets[0] as BattleEnemy).EnemyPosNum(out Mynum);
			List<BattleChar> list3 = new List<BattleChar>();
			if (list2.Count > Mynum + 1)
			{
				list3.Add(list2[Mynum + 1]);
			}
			else
			{
				list3.Add(list2[0]);
			}
			if (list3.Count != 0)
			{
				Targets.AddRange(list3);
			}
		}
	}
}

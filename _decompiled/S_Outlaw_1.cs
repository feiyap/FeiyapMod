using System.Collections.Generic;
using GameDataEditor;

public class S_Outlaw_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> list = new List<BattleChar>();
		if (BattleSystem.instance.AllyList.Count == 2 || BattleSystem.instance.AllyList.Count == 1)
		{
			list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		}
		else if (BattleSystem.instance.AllyList.Count >= 3)
		{
			int num = 0;
			for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
			{
				if (BattleSystem.instance.AllyTeam.AliveChars[i] == Targets[0])
				{
					num = i;
				}
			}
			List<BattleAlly> allyList = BattleSystem.instance.AllyList;
			new List<BattleChar>();
			if (num != 0)
			{
				list.Add(allyList[num - 1]);
			}
			else
			{
				list.Add(allyList[allyList.Count - 1]);
			}
			if (allyList.Count > num + 1)
			{
				list.Add(allyList[num + 1]);
			}
			else
			{
				list.Add(allyList[0]);
			}
		}
		List<Skill> list2 = new List<Skill>();
		foreach (BattleChar item in list)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Outlaw_2, item, item.MyTeam);
			(skill.ExtendedFind("S_Outlaw_2") as S_Outlaw_2).Temps = MySkill;
			list2.Add(skill);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, "", back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		BChar.ParticleOut(MySkill, Mybutton.Myskill.Master);
	}
}

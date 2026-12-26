using System.Collections.Generic;
using GameDataEditor;

public class S_Control_0 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.55f)).ToString()).Replace("&b", ((int)((float)BChar.GetStat.maxhp * 0.75f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillBasePlus.Target_BaseDMG = 0;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseDMG = 0;
		if (!Targets[0].Info.Ally)
		{
			if (BattleSystem.instance.EnemyList.Count == 1)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Control_0_0, BChar, BChar.MyTeam);
				skill.AllExtendeds[0].IsDamage = true;
				if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Control_P))
				{
					skill.AllExtendeds[0].PlusSkillStat.cri = 100f;
				}
				skill.AllExtendeds[0].SkillBasePlus.Target_BaseDMG = (int)((float)BChar.GetStat.maxhp * 0.75f);
				BChar.ParticleOut(MySkill, skill, Targets[0]);
				return;
			}
			int Mynum = 0;
			List<BattleEnemy> list = (Targets[0] as BattleEnemy).EnemyPosNum(out Mynum);
			List<BattleChar> list2 = new List<BattleChar>();
			if (Mynum != 0)
			{
				list2.Add(list[Mynum - 1]);
			}
			if (list.Count > Mynum + 1)
			{
				list2.Add(list[Mynum + 1]);
			}
			if (list2.Count != 0)
			{
				Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Control_0_0, BChar, BChar.MyTeam);
				skill2.AllExtendeds[0].IsDamage = true;
				skill2.FreeUse = true;
				if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Control_P))
				{
					skill2.AllExtendeds[0].PlusSkillStat.cri = 100f;
				}
				skill2.AllExtendeds[0].SkillBasePlus.Target_BaseDMG = (int)((float)BChar.GetStat.maxhp * 0.55f);
				BChar.ParticleOut(MySkill, skill2, list2);
			}
			return;
		}
		if (BattleSystem.instance.AllyList.Count == 1)
		{
			Skill skill3 = Skill.TempSkill(GDEItemKeys.Skill_S_Control_0_0, BChar, BChar.MyTeam);
			skill3.AllExtendeds[0].IsDamage = true;
			if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Control_P))
			{
				skill3.AllExtendeds[0].PlusSkillStat.cri = 100f;
			}
			skill3.AllExtendeds[0].SkillBasePlus.Target_BaseDMG = (int)((float)BChar.GetStat.maxhp * 0.75f);
			BChar.ParticleOut(MySkill, skill3, Targets[0]);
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
		List<BattleChar> list3 = new List<BattleChar>();
		if (num != 0)
		{
			list3.Add(allyList[num - 1]);
		}
		if (allyList.Count > num + 1)
		{
			list3.Add(allyList[num + 1]);
		}
		if (list3.Count != 0)
		{
			Skill skill4 = Skill.TempSkill(GDEItemKeys.Skill_S_Control_0_0, BChar, BChar.MyTeam);
			skill4.AllExtendeds[0].IsDamage = true;
			skill4.FreeUse = true;
			if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Control_P))
			{
				skill4.AllExtendeds[0].PlusSkillStat.cri = 100f;
			}
			skill4.AllExtendeds[0].SkillBasePlus.Target_BaseDMG = (int)((float)BChar.GetStat.maxhp * 0.55f);
			BChar.ParticleOut(MySkill, skill4, list3);
		}
	}
}

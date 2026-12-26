using System.Collections.Generic;
using GameDataEditor;

public class S_Control_5 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.35f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillBasePlus.Target_BaseDMG = (int)((float)BChar.GetStat.maxhp * 0.35f);
	}

	public override void HandInit()
	{
		base.HandInit();
		PlusSkillStat.cri = 0f;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		PlusSkillStat.cri = 0f;
		if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Control_P))
		{
			PlusSkillStat.cri = 100f;
		}
		SkillBasePlus.Target_BaseDMG = (int)((float)BChar.GetStat.maxhp * 0.35f);
		List<BattleEnemy> list = new List<BattleEnemy>();
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.SkillQueue.Count != 0)
			{
				list.Add(enemy);
			}
		}
		if (list.Count != 0)
		{
			list.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
		}
		else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
		}
	}
}

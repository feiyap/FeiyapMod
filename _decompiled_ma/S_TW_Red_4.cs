using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_TW_Red_4 : Skill_Extended
{
	public List<BattleChar> SaveTargets = new List<BattleChar>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		SaveTargets.Clear();
		if (Targets[0] is BattleEnemy)
		{
			if ((Targets[0] as BattleEnemy).istaunt)
			{
				foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
				{
					if (enemy != Targets[0] && enemy.istaunt)
					{
						Targets.Add(enemy);
					}
				}
			}
			else
			{
				foreach (BattleEnemy enemy2 in BattleSystem.instance.EnemyList)
				{
					if (enemy2 != Targets[0] && !enemy2.istaunt)
					{
						Targets.Add(enemy2);
					}
				}
			}
		}
		SaveTargets.AddRange(Targets);
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(new List<Skill>
		{
			Skill.TempSkill(GDEItemKeys.Skill_S_TW_Red_4_0, BChar, BChar.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_TW_Red_4_1, BChar, BChar.MyTeam)
		}, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false));
		base.SkillUseSingle(SkillD, Targets);
	}

	private void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_TW_Red_4_0)
		{
			foreach (BattleChar saveTarget in SaveTargets)
			{
				saveTarget.BuffAdd(GDEItemKeys.Buff_B_TW_Red_3_T, BChar);
			}
			return;
		}
		List<Skill> list = new List<Skill>();
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		list2.Reverse();
		int num = 0;
		for (int i = 0; i < list2.Count; i++)
		{
			if (num >= 2)
			{
				break;
			}
			list.Add(list2[i]);
			num++;
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del2, ScriptLocalization.System_SkillSelect.TW_Red_4));
	}

	public void Del2(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
		BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Mybutton.Myskill);
	}
}

using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_TW_Blue_7 : Skill_Extended
{
	private BattleChar savetarget;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		savetarget = Targets[0];
		if (!Targets[0].Info.Ally)
		{
			if (BattleSystem.instance.EnemyList.Count != 1)
			{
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
					Targets.Clear();
					Targets.AddRange(list2);
				}
			}
		}
		else if (BattleSystem.instance.AllyList.Count != 1)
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
			List<BattleChar> list3 = new List<BattleChar>();
			if (num != 0)
			{
				list3.Add(allyList[num - 1]);
			}
			else
			{
				list3.Add(allyList[BattleSystem.instance.AllyTeam.AliveChars.Count - 1]);
			}
			if (allyList.Count > num + 1)
			{
				list3.Add(allyList[num + 1]);
			}
			else
			{
				list3.Add(allyList[0]);
			}
			if (list3.Count != 0)
			{
				Targets.Clear();
				Targets.AddRange(list3);
			}
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(new List<Skill>
		{
			Skill.TempSkill(GDEItemKeys.Skill_S_TW_Blue_7_0, BChar, BChar.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_TW_Blue_7_1, BChar, BChar.MyTeam)
		}, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false));
		base.SkillUseSingle(SkillD, Targets);
	}

	private void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_TW_Blue_7_0)
		{
			savetarget.BuffAdd(GDEItemKeys.Buff_B_TW_Blue_2_T, BChar);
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

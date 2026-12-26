using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Lian_12 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (!Targets[0].Info.Ally)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData item2 in PlayData.ALLSKILLLIST)
		{
			if ((item2.User == Targets[0].Info.KeyData || item2.Category.Key == GDEItemKeys.SkillCategory_PublicSkill) && (item2.Effect_Target.DMG_Base >= 1 || item2.Effect_Target.DMG_Per >= 1))
			{
				list2.Add(item2);
				if (item2.User == Targets[0].Info.KeyData)
				{
					list2.Add(item2);
					list2.Add(item2);
					list2.Add(item2);
					list2.Add(item2);
				}
			}
		}
		List<GDESkillData> list3 = new List<GDESkillData>();
		for (int i = 0; i < 3; i++)
		{
			GDESkillData item = list2.Random(BChar.GetRandomClass().Main);
			list2.Remove(item);
			list2.Remove(item);
			list2.Remove(item);
			list2.Remove(item);
			list2.Remove(item);
			list3.Add(item);
		}
		for (int j = 0; j < 3; j++)
		{
			Skill skill = Skill.TempSkill(list3[j].KeyID, Targets[0], Targets[0].MyTeam);
			skill.isExcept = true;
			skill.Counting += 2;
			list.Add(skill);
		}
		BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_Lian_P_0, BChar);
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}

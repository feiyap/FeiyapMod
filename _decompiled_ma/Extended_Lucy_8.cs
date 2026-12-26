using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Lucy_8 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		List<Skill> list2 = new List<Skill>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.User == "Lucy" && !item.NoDrop && item.KeyID != SkillD.MySkill.KeyID)
			{
				list.Add(item);
			}
		}
		for (int i = 0; i < 3; i++)
		{
			GDESkillData gDESkillData = list.Random(BChar.GetRandomClass().Main);
			list2.Add(Skill.TempSkill(gDESkillData.KeyID, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
			list.Remove(gDESkillData);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton skillButton)
	{
		BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, NotDraw: true);
	}
}

using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Lucy_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.User == Targets[0].Info.KeyData && !item.Disposable)
			{
				list2.Add(item);
			}
		}
		for (int i = 0; i < 3; i++)
		{
			GDESkillData gDESkillData = list2.Random(BChar.GetRandomClass().Main);
			list2.Remove(gDESkillData);
			list.Add(Skill.TempSkill(gDESkillData.Key, Targets[0], BattleSystem.instance.AllyTeam).CloneSkill());
			list[i].isExcept = true;
			Extended_Lucy_0_1 extended = new Extended_Lucy_0_1();
			list[i].ExtendedAdd_Battle(extended);
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}

using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Public_35 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if ((item.User == BChar.Info.KeyData || item.Category.Key == GDEItemKeys.SkillCategory_PublicSkill) && !item.Disposable && (item.HealSkill || item.Effect_Target.HEAL_Per >= 1))
			{
				list2.Add(item);
			}
		}
		for (int i = 0; i < 3; i++)
		{
			GDESkillData gDESkillData = list2.Random(BChar.GetRandomClass().Main);
			list2.Remove(gDESkillData);
			list.Add(Skill.TempSkill(gDESkillData.Key, BChar, BattleSystem.instance.AllyTeam).CloneSkill());
			list[i].isExcept = true;
			list[i].APChange--;
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}

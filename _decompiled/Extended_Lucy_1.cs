using System.Collections.Generic;
using GameDataEditor;

public class Extended_Lucy_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if ((item.User == Targets[0].Info.KeyData || item.Category.Key == GDEItemKeys.SkillCategory_PublicSkill) && !item.Disposable)
			{
				list.Add(item);
			}
		}
		int num = 10 - BattleSystem.instance.AllyTeam.Skills.Count;
		for (int i = 0; i < num; i++)
		{
			Skill skill = Skill.TempSkill(list.Random(BChar.GetRandomClass().Main).Key, Targets[0], BattleSystem.instance.AllyTeam).CloneSkill();
			skill.isExcept = true;
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}
}

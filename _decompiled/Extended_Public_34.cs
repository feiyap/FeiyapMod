using System.Collections.Generic;
using GameDataEditor;

public class Extended_Public_34 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if ((item.User == BChar.Info.KeyData || item.Category.Key == GDEItemKeys.SkillCategory_PublicSkill) && !item.Disposable && (item.Effect_Target.DMG_Base >= 1 || item.Effect_Target.DMG_Per >= 1))
			{
				list2.Add(item);
			}
		}
		GDESkillData gDESkillData = list2.Random(BChar.GetRandomClass().Main);
		list2.Remove(gDESkillData);
		list.Add(Skill.TempSkill(gDESkillData.Key, BChar, BattleSystem.instance.AllyTeam).CloneSkill());
		list[0].isExcept = true;
		list[0].APChange--;
		foreach (Skill item2 in list)
		{
			BattleSystem.instance.AllyTeam.Add(item2, NotDraw: true);
		}
	}
}

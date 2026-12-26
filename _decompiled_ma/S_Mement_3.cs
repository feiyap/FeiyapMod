using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_Mement_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (!(BChar is BattleAlly) || (BChar as BattleAlly).MyBasicSkill.InActive)
		{
			return;
		}
		new List<Skill>();
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.Category.Key == GDEItemKeys.SkillCategory_PublicSkill && !item.Disposable && (item.Effect_Target.DMG_Base >= 1 || item.Effect_Target.DMG_Per >= 1))
			{
				list.Add(item);
			}
		}
		for (int i = 0; i < 3; i++)
		{
			GDESkillData gDESkillData = list.Random(BChar.GetRandomClass().Main);
			list.Remove(gDESkillData);
			Skill skill = Skill.TempSkill(gDESkillData.Key, BChar, BattleSystem.instance.AllyTeam).CloneSkill();
			skill.isExcept = true;
			skill.AutoDelete = 2;
			BattleSystem.instance.EffectDelaysAfter.Enqueue(AddSkill(skill));
		}
	}

	public IEnumerator AddSkill(Skill skill)
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count < 10)
		{
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
		yield break;
	}
}

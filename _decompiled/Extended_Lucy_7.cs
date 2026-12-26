using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Extended_Lucy_7 : Skill_Extended
{
	public List<Skill> TeamSkill = new List<Skill>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		TeamSkill = new List<Skill>();
		for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item in PlayData.ALLSKILLLIST)
			{
				if (item.User == BattleSystem.instance.AllyList[i].Info.KeyData && !item.Disposable)
				{
					list.Add(item);
				}
			}
			if (list.Count != 0)
			{
				GDESkillData gDESkillData = list.Random(BChar.GetRandomClass().Main);
				list.Remove(gDESkillData);
				TeamSkill.InsertRandom(BChar.GetRandomClass().Main, Skill.TempSkill(gDESkillData.Key, BattleSystem.instance.AllyList[i], BattleSystem.instance.AllyTeam).CloneSkill());
				TeamSkill[i].isExcept = true;
			}
		}
		for (int j = 0; j < BattleSystem.instance.AllyList.Count; j++)
		{
			BattleSystem.DelayInputAfter(Use());
		}
	}

	public IEnumerator Use()
	{
		Skill skill = TeamSkill.Random(BChar.GetRandomClass().Main);
		TeamSkill.Remove(skill);
		BattleTeam.SkillRandomUse(skill.Master, skill, Debuff: false, Quick: false, UseButton: false);
		yield return null;
	}
}

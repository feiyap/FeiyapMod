using System.Collections.Generic;
using GameDataEditor;

public class S_Potion_Tanker : Extended_PotionIdentify
{
	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			return false;
		}
		return true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.User == Targets[0].Info.KeyData && !item.NoDrop)
			{
				list.Add(item);
			}
		}
		List<GDESkillData> list2 = new List<GDESkillData>();
		list2.AddRange(list.Random(BChar.GetRandomClass().Main, 3));
		new List<Skill>();
		foreach (GDESkillData item2 in list2)
		{
			Skill skill = Skill.TempSkill(item2.Key, Targets[0], Targets[0].MyTeam);
			skill.APChange = -1;
			skill.isExcept = true;
			skill.AutoDelete = 1;
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}
}

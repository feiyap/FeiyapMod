using System.Collections.Generic;
using GameDataEditor;

public class S_Lian_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		new List<Skill>();
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData i in PlayData.ALLSKILLLIST)
		{
			if (PlayData.TSavedata.Party.Find((Character a) => a.KeyData == i.User) != null && !i.Rare && (i.Effect_Target.DMG_Base >= 1 || i.Effect_Target.DMG_Per >= 1))
			{
				list.Add(i);
				if (i.User == Targets[0].Info.KeyData)
				{
					list.Add(i);
				}
			}
		}
		List<GDESkillData> list2 = new List<GDESkillData>();
		for (int num = 0; num < 2; num++)
		{
			GDESkillData item = list.Random(BChar.GetRandomClass().Main);
			list.Remove(item);
			list.Remove(item);
			list.Remove(item);
			list2.Add(item);
		}
		for (int num2 = 0; num2 < 2; num2++)
		{
			Skill skill = Skill.TempSkill(list2[num2].KeyID, BChar, BChar.MyTeam);
			skill.isExcept = true;
			skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Lian_3_Ex));
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}
}

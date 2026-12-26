using System.Collections.Generic;
using GameDataEditor;

public class Extended_Trisha_2 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&name", BChar.Info.Name);
	}

	public override bool SkillTargetSelectExcept(Skill ExceptSkill)
	{
		if (ExceptSkill.MySkill.KeyID == GDEItemKeys.Skill_S_Trisha_2 || ExceptSkill.Master.IsLucy || ExceptSkill.MySkill.Rare)
		{
			return true;
		}
		return base.SkillTargetSelectExcept(ExceptSkill);
	}

	public override void SkillTargetSingle(List<Skill> Targets)
	{
		if (Targets[0].Master != BChar.MyTeam.LucyChar && Targets[0].MySkill.KeyID != GDEItemKeys.Skill_S_Trisha_2)
		{
			Skill skill = Targets[0].CloneSkill(Perfect: true, BChar, null, NewCharinfo: true);
			skill.ExtendedAdd_Battle(new Extended_Trisha_2_1());
			skill.Master = BChar;
			BChar.MyTeam.Add(skill, NotDraw: true);
		}
	}
}

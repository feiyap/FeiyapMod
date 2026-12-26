using System.Collections.Generic;
using GameDataEditor;

public class Azar_Ex_0 : Skill_Extended
{
	public BattleChar MasterChar;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		SwordAdd(MasterChar, 1);
	}

	public override void DiscardSingle(bool Click)
	{
		SwordAdd(MasterChar, 1);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MasterChar.IsDead)
		{
			SelfDestroy();
		}
	}

	public static void Add(Skill skill, BattleChar User)
	{
		if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Azar_Ex_0) == null)
		{
			Azar_Ex_0 azar_Ex_ = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Azar_Ex_0) as Azar_Ex_0;
			azar_Ex_.MasterChar = User;
			skill.ExtendedAdd(azar_Ex_);
		}
	}

	public static void SwordAdd(BattleChar bc, int num)
	{
		for (int i = 0; i < num; i++)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_P_0, bc, bc.MyTeam);
			skill.NotCount = true;
			skill.isExcept = true;
			skill.AutoDelete = 1;
			bc.MyTeam.Add(skill.CloneSkill(), NotDraw: true);
		}
	}
}

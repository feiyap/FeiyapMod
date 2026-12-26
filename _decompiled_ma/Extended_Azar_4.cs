using System.Collections.Generic;
using GameDataEditor;

public class Extended_Azar_4 : Skill_Extended
{
	private Skill illusionSkill = new Skill();

	public override void Init()
	{
		base.Init();
		illusionSkill.Init(new GDESkillData(GDEItemKeys.Skill_S_Azar_P_0), MySkill.Master, BChar.MyTeam);
		illusionSkill.NotCount = true;
		illusionSkill.isExcept = true;
		illusionSkill.AutoDelete = 1;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", illusionSkill.TargetDamage.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_P_0, Targets[0], BChar.MyTeam);
		Skill skill2 = skill.CloneSkill(Perfect: false, Targets[0]);
		skill2.NotCount = true;
		skill2.isExcept = true;
		skill2.AutoDelete = 1;
		skill2.MySkill.Effect_Target.DMG_Base = 0;
		skill2.MySkill.Effect_Target.DMG_Per = 0;
		skill2.MySkill.Effect_Target.DMG_Base = skill.TargetDamage;
		BChar.MyTeam.Add(skill2, NotDraw: true);
	}
}

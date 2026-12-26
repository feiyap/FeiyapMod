using GameDataEditor;

public class SkillEn_Ignore : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy && MainSkill.IsDamage && !MainSkill._IgnoreTaunt)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		IgnoreTaunt = true;
	}
}

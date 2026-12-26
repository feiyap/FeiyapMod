public class Extended_CrownofThorns : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillBasePlus.TargetForceHeal = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar != null && BChar.HP >= 1)
		{
			SelfDestroy();
		}
	}
}

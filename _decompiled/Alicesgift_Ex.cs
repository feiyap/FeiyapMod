public class Alicesgift_Ex : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		BasicOption = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MySkill.MySkill.Effect_Target != null && MySkill.TargetDamageOriginal != 0)
		{
			SkillBasePlus.Target_BaseDMG = 2;
		}
	}
}

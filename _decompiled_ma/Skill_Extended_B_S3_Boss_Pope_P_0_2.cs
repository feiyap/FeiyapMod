using GameDataEditor;

public class Skill_Extended_B_S3_Boss_Pope_P_0_2 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		MySkill.TeamAttack = true;
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
		}
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_ally);
		}
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
		}
	}

	public override void SelfDestroy()
	{
		base.SelfDestroy();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}
}

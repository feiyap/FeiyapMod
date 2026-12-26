public class Whetstone_Ex : Skill_Extended
{
	public Buff Mainbuff;

	public bool ChoiceSkill;

	public override void TickUpdate()
	{
		if (MySkill.AP <= 1)
		{
			PlusSkillStat.cri = 100f;
			SkillParticleOn();
		}
		else
		{
			PlusSkillStat.cri = 0f;
			SkillParticleOff();
		}
	}

	public override void FixedUpdate()
	{
		if (Mainbuff.DestroyBuff && !ChoiceSkill)
		{
			SelfDestroy();
		}
		base.FixedUpdate();
	}

	public override void Init()
	{
		base.Init();
	}
}

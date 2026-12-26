public class BuffSkillExHand : Skill_Extended
{
	public Buff MainBuff;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!CountingExtedned && !MySkill.IsNowCounting && (MainBuff == null || MainBuff.DestroyBuff))
		{
			SelfDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		NoClone = true;
	}
}

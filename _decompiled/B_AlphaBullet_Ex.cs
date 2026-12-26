public class B_AlphaBullet_Ex : BuffSkillExHand
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		PlusSkillStat.cri = 100f;
	}

	public override void FixedUpdate()
	{
		if (!flag && (MainBuff == null || MainBuff.DestroyBuff))
		{
			SelfDestroy();
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		flag = true;
	}
}

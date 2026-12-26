public class B_EnAddDebuff : Buff, IP_Hit
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = -15 * base.StackNum;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally)
		{
			SelfDestroy();
		}
	}
}

using GameDataEditor;

public class B_MissChain_1_T : Buff, IP_Hit
{
	public override void Init()
	{
		base.Init();
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (base.Usestate_F.GetStat.HIT_DOT + 100f).ToString());
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1)
		{
			SP.UseStatus.BuffAdd(GDEItemKeys.Buff_B_MissChain_T_8, base.Usestate_F);
			SelfDestroy();
		}
	}
}

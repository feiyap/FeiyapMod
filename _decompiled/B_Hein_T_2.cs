public class B_Hein_T_2 : Buff, IP_Hit
{
	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally && Dmg > 0)
		{
			SelfStackDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.def = (0f - base.Usestate_L.GetStat.atk) * 2.5f;
		PlusStat.dod = -15f;
		isStackDestroy = true;
	}
}

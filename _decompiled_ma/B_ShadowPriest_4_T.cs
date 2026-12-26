using System;
using GameDataEditor;

public class B_ShadowPriest_4_T : Buff, IP_Hit
{
	private int Num = 2;

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", Num.ToString());
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg != 0 && Num > 0)
		{
			Num--;
			BChar.BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_1_T, base.Usestate_L);
		}
		throw new NotImplementedException();
	}

	public override void Init()
	{
		base.Init();
		Num = 2;
		PlusStat.DMGTaken = 25f;
		PlusStat.dod = -15f;
		PlusStat.RES_DOT = -33f;
	}
}

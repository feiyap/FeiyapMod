using GameDataEditor;

public class B_Control_6_T : Buff, IP_DamageTake
{
	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
		PlusStat.DMGTaken = 50f;
		PlusStat.dod = -50f;
		PlusStat.crihit = 50;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		SelfDestroy();
	}

	public override void SelfdestroyPlus()
	{
		base.SelfdestroyPlus();
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
	}
}

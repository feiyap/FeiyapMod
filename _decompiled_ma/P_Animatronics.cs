using GameDataEditor;

public class P_Animatronics : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_P_Animatronics, BChar);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = 33 * (base.StackNum - 1);
	}
}

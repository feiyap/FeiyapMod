using GameDataEditor;

public class B_AssassinsTalisman : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Target.BuffFind(GDEItemKeys.Buff_B_AssassinsTalisman))
		{
			Target.BuffRemove(GDEItemKeys.Buff_B_AssassinsTalisman);
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.DMGTaken = 30f;
	}
}

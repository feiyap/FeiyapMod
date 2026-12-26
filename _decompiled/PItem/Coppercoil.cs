namespace PItem;

public class Coppercoil : PassiveItemBase, IP_DamageTakeChange_sumoperation
{
	public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (Hit.Info.Ally && Dmg >= 2)
		{
			PlusDmg = -1;
		}
	}
}

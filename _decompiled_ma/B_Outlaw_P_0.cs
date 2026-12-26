using GameDataEditor;

public class B_Outlaw_P_0 : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Outlaw_P_2, BChar);
		if (!BChar.BuffFind(GDEItemKeys.Buff_B_Outlaw_P_1))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Outlaw_P_1, BChar);
		}
	}
}

using GameDataEditor;

public class P_Armor_0 : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, BChar);
	}
}

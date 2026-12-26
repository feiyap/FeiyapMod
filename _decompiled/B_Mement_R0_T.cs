using GameDataEditor;

public class B_Mement_R0_T : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Mement_R0_T1, base.Usestate_L);
		SelfDestroy();
	}
}

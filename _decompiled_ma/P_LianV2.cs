using GameDataEditor;

public class P_LianV2 : Passive_Char, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Lian_P_0, BChar);
	}
}

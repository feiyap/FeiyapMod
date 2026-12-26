using GameDataEditor;

public class B_CursedMob_5 : B_CursedMob, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
	}

	public void Turn()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Blockdebuff, BChar);
	}

	public override void Uncurse()
	{
		base.Uncurse();
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Blockdebuff))
		{
			BChar.BuffRemove(GDEItemKeys.Buff_B_Blockdebuff, ForceRemove: true);
		}
	}
}

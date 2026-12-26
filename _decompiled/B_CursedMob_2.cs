using GameDataEditor;

public class B_CursedMob_2 : B_CursedMob, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		BChar.Info.Name = "<color=red>" + new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_CursedMob_2).Name + " " + BChar.Info.Name + "</color>";
	}

	public override void Uncurse()
	{
		base.Uncurse();
		BChar.BuffRemove(GDEItemKeys.Buff_B_Armor_P_1);
	}

	public void Turn()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, BChar);
	}
}

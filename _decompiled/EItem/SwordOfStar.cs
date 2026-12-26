using GameDataEditor;

namespace EItem;

public class SwordOfStar : EquipBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
	}

	public void Turn()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_SwordOfStar, BChar);
	}
}

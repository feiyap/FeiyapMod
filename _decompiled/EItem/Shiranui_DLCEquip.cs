using GameDataEditor;

namespace EItem;

public class Shiranui_DLCEquip : EquipBase, IP_NearDeath
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusPerStat.MaxHP = 20;
		PlusStat.atk = 1f;
		PlusStat.hit = 5f;
		PlusStat.cri = -5f;
	}

	public void NearDeath(BattleAlly Ally)
	{
		if (Ally == BChar && !BChar.BuffFind("B_Shiranui_DLCEquip_1"))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Shiranui_DLCEquip, BChar);
			BChar.BuffAdd(GDEItemKeys.Buff_B_Shiranui_DLCEquip_0, BattleSystem.instance.DummyChar);
			BChar.BuffAdd("B_Shiranui_DLCEquip_1", BChar);
		}
	}
}

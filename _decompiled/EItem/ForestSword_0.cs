using GameDataEditor;

namespace EItem;

public class ForestSword_0 : EquipBase, IP_BattleEnd
{
	public void BattleEnd()
	{
		if (!BattleSystem.instance.BossBattle || !(BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_DorchiX))
		{
			return;
		}
		for (int i = 0; i < MyChar.Equip.Count; i++)
		{
			if (MyChar.Equip[i] == MyItem)
			{
				MyChar.Equip[i] = ItemBase.GetItem(GDEItemKeys.Item_Equip_ForestSword);
				if (!SaveManager.NowData.unlockList.FoundEquip.Contains(GDEItemKeys.Item_Equip_ForestSword))
				{
					SaveManager.NowData.unlockList.FoundEquip.Add(GDEItemKeys.Item_Equip_ForestSword);
				}
				break;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.atk = 1f;
		PlusStat.reg = -1f;
		PlusStat.DeadImmune = 30;
	}
}

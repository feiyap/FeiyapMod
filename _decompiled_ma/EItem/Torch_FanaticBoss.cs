using GameDataEditor;

namespace EItem;

public class Torch_FanaticBoss : EquipBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (!(Ins.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_FanaticBoss) && !(Ins.MainQueueData.Key == GDEItemKeys.EnemyQueue_TestQueue))
		{
			return;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.NullCheck() || aliveChar.Info == null || aliveChar.Info.Equip == null || aliveChar.Info.Equip.Count <= 0)
			{
				continue;
			}
			foreach (ItemBase item in aliveChar.Info.Equip)
			{
				if (item != null && item.itemkey == GDEItemKeys.Item_Equip_Torch_FanaticBoss)
				{
					B_TorchEffect b_TorchEffect = aliveChar.BuffAdd(GDEItemKeys.Buff_B_TorchEffect, BChar) as B_TorchEffect;
					if (!BChar.NullCheck())
					{
						b_TorchEffect.Main = BChar;
					}
					b_TorchEffect.CodeUpdate();
					break;
				}
			}
		}
	}
}

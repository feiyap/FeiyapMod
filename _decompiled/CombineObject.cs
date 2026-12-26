using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class CombineObject : BaseEventObject
{
	public GameObject WindowOB;

	public CombineEvent EventWindow;

	public CombineSave Save
	{
		get
		{
			return MainSaveData as CombineSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public float Num
	{
		get
		{
			return Save.Num;
		}
		set
		{
			Save.Num = value;
		}
	}

	private COMBINEITEM TargetItem
	{
		get
		{
			return Save.TargetItem;
		}
		set
		{
			Save.TargetItem = value;
		}
	}

	private float TargetNum
	{
		get
		{
			return Save.TargetNum;
		}
		set
		{
			Save.TargetNum = value;
		}
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<CombineEvent>();
		EventWindow.Init(MyEventObj, this);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ItemInit()
	{
		int num = Random.Range(0, 5);
		if (num == 0)
		{
			TargetItem = COMBINEITEM.EQUIP;
		}
		if (num == 1)
		{
			TargetItem = COMBINEITEM.POTION;
		}
		if (num == 2)
		{
			TargetItem = COMBINEITEM.SCROLL;
		}
		if (num == 3)
		{
			TargetItem = COMBINEITEM.SKILL;
		}
		if (num == 4)
		{
			TargetItem = COMBINEITEM.HEAL;
		}
		Num = 0f;
		if (TargetItem == COMBINEITEM.EQUIP)
		{
			TargetNum = Random.Range(1f, 3f);
		}
		else
		{
			TargetNum = Random.Range(1f, 2f);
		}
	}

	public override void Init()
	{
		Save = new CombineSave();
		base.Init();
		if (Num == 0f)
		{
			ItemInit();
		}
	}

	public void InputItem(ItemBase Input)
	{
		if (Input == null)
		{
			return;
		}
		FieldSystem.instance.Cancel();
		if (Input.itemkey == GDEItemKeys.Item_Consume_GoldenApple)
		{
			List<ItemBase> list = new List<ItemBase>();
			list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_GetArkPart));
			InventoryManager.Reward(list);
			return;
		}
		if (Input is Item_Equip)
		{
			Num += 4f;
		}
		else
		{
			if (Misc.RandomPer(2, 1))
			{
				Num += 1f;
			}
			else
			{
				Num += 1.5f;
			}
			if (Input is Item_Potions)
			{
				Num += 1f;
			}
		}
		if (Num >= TargetNum)
		{
			TargetReward();
		}
	}

	public void TargetReward()
	{
		if (TargetItem == COMBINEITEM.EQUIP)
		{
			InventoryManager.Reward(GDEItemKeys.Reward_R_CombineEquip);
		}
		if (TargetItem == COMBINEITEM.POTION)
		{
			InventoryManager.Reward(GDEItemKeys.Reward_R_GetPotion);
		}
		if (TargetItem == COMBINEITEM.SCROLL)
		{
			InventoryManager.Reward(GDEItemKeys.Reward_R_GetScroll);
		}
		if (TargetItem == COMBINEITEM.SKILL)
		{
			InventoryManager.Reward(GDEItemKeys.Reward_R_GetSkill);
		}
		if (TargetItem == COMBINEITEM.HEAL)
		{
			foreach (Character item in PlayData.TSavedata.Party)
			{
				item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 20f), view: true);
			}
		}
		ItemInit();
	}
}

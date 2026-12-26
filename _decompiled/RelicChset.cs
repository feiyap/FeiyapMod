using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class RelicChset : BaseEventObject
{
	public GameObject WindowOB;

	public RelicChestEvent EventWindow;

	public bool First
	{
		get
		{
			return Save.First;
		}
		set
		{
			Save.First = value;
		}
	}

	public List<ItemBase> Relics
	{
		get
		{
			return Save.Relics;
		}
		set
		{
			Save.Relics = value;
		}
	}

	public bool Opend
	{
		get
		{
			return Save.Opend;
		}
		set
		{
			Save.Opend = value;
		}
	}

	public bool Used
	{
		get
		{
			return Save.Used;
		}
		set
		{
			Save.Used = value;
		}
	}

	public RelicChsetSave Save
	{
		get
		{
			return MainSaveData as RelicChsetSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<RelicChestEvent>();
		EventWindow.Init(MyEventObj, this);
	}

	public override void Init()
	{
		Save = new RelicChsetSave();
		if (Relics.Count == 0)
		{
			for (int i = 0; i < 2; i++)
			{
				Relics.Add(InventoryManager.RewardKey(GDEItemKeys.Reward_GetArkPart)[0]);
			}
		}
		base.Init();
	}
}

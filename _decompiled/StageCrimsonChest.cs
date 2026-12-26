using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class StageCrimsonChest : BaseEventObject
{
	public int ChestNum;

	private void Start()
	{
		if (PlayData.TSavedata.CrimsonChest_0)
		{
			if (SaveManager.NowData.storydata.MainStoryProgress >= 8)
			{
				if (!StageSystem.instance.CanNextStage && RootStoryScript.canreturn)
				{
					StageSystem.instance.CanNextStage = true;
				}
			}
			else
			{
				StageSystem.instance.CanNextStage = true;
			}
		}
		switch (ChestNum)
		{
		case 0:
			MyEventObj.BUseless = PlayData.TSavedata.CrimsonChest_0;
			break;
		case 1:
			MyEventObj.BUseless = PlayData.TSavedata.CrimsonChest_1;
			break;
		case 2:
			MyEventObj.BUseless = PlayData.TSavedata.CrimsonChest_2;
			break;
		}
	}

	public void Active()
	{
		List<ItemBase> list = new List<ItemBase>();
		switch (ChestNum)
		{
		case 1:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Equip_Tequila));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Equip_BlankBullet));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Equip_Guitar));
			PlayData.TSavedata.CrimsonChest_1 = true;
			break;
		case 2:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_Tumble));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_Milk));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_Sunset));
			PlayData.TSavedata.CrimsonChest_2 = true;
			break;
		}
		MasterAudio.PlaySound("Open_BigChest");
		InventoryManager.Reward(list.Random(RandomClassKey.CrimsonChest(ChestNum)));
		MyEventObj.Useless();
	}

	public void FixedUpdate()
	{
	}

	public void RDMainReward()
	{
		MyEventObj.Useless();
		MasterAudio.PlaySound("Open_BigChest");
		UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
		{
			ItemBase.GetItem(GDEItemKeys.Item_Misc_BlackironMoru),
			ItemBase.GetItem(GDEItemKeys.Item_Misc_ArtifactPlusInven)
		});
		if (SaveManager.NowData.storydata.MainStoryProgress >= 8)
		{
			if (RootStoryScript.canreturn)
			{
				StageSystem.instance.CanNextStage = true;
			}
		}
		else
		{
			StageSystem.instance.CanNextStage = true;
		}
		PlayData.TSavedata.CrimsonChest_0 = true;
	}
}

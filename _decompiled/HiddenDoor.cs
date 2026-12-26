using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class HiddenDoor : BaseEventObject
{
	public SpriteRenderer HatchSprite;

	public CircleCollider2D col;

	private Color Hidden = new Color(1f, 1f, 1f, 0.2f);

	private void Start()
	{
	}

	private void Update()
	{
		if (HatchSprite != null)
		{
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.Key == GDEItemKeys.SpecialRule_Story_AzarSolo && !MyEventObj._Useless)
			{
				HatchSprite.color = Color.white;
				MyEventObj.Useless();
			}
			else if (!SaveManager.NowData.HiddenHatchFound)
			{
				HatchSprite.color = Hidden;
				col.enabled = false;
			}
			else
			{
				HatchSprite.color = Color.white;
				col.enabled = true;
			}
		}
		else if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.Key == GDEItemKeys.SpecialRule_Story_AzarSolo && !MyEventObj._Useless)
		{
			MyEventObj.Useless();
		}
	}

	public void NeedKey()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) == 0)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void Use()
	{
		MainSaveData.IsUsed = true;
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_RWEnterItem));
	}

	public void UseKey()
	{
		MasterAudio.PlaySound("Hatch");
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
		MyEventObj.Useless();
	}

	public void Generator()
	{
		if (PlayData.Soul <= 1)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void GeneratorUse()
	{
		MasterAudio.PlaySound("WildernessVending");
		PlayData.Soul -= 2;
		PlayData.TSavedata.GeneratorNum++;
		MyEventObj.Useless();
	}
}

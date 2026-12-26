using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class HopeStatue : MonoBehaviour
{
	public Dialogue Dial_0;

	public Dialogue Dial_1;

	public Camp MainCampObject;

	public bool Charged
	{
		get
		{
			return MainCampObject.Save.Hope_Charged;
		}
		set
		{
			MainCampObject.Save.Hope_Charged = value;
		}
	}

	public bool SkillChanged
	{
		get
		{
			return MainCampObject.Save.Hope_SkillChanged;
		}
		set
		{
			MainCampObject.Save.Hope_SkillChanged = value;
		}
	}

	public bool Inited
	{
		get
		{
			return MainCampObject.Save.Hope_Inited;
		}
		set
		{
			MainCampObject.Save.Hope_Inited = value;
		}
	}

	public List<Skill> SkillList
	{
		get
		{
			return MainCampObject.Save.Hope_SkillList;
		}
		set
		{
			MainCampObject.Save.Hope_SkillList = value;
		}
	}

	private void Start()
	{
		if (Inited)
		{
			return;
		}
		Inited = true;
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			Charged = true;
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item2 in PlayData.ALLSKILLLIST)
			{
				if (item2.User == item.KeyData)
				{
					list.Add(item2);
				}
			}
			for (int i = 0; i < 2; i++)
			{
				GDESkillData gDESkillData = list.Random();
				list.Remove(gDESkillData);
				SkillList.Add(Skill.TempSkill(gDESkillData.Key, item.GetBattleChar, PlayData.TempBattleTeam).CloneSkill());
			}
		}
	}

	private void Update()
	{
	}

	public void Active()
	{
		if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_Vending2))
		{
			Dial_1.Activate();
		}
		else
		{
			Dial_0.Activate();
		}
	}

	public void SkillChange()
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in SkillList)
		{
			list.Add(skill.CloneSkill());
		}
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_Item.HopeStatueSkill, list, SkillAdd, ManaView: true, HideButtonView: true, IsShowMySkill: true);
	}

	public void ChargeLucyNeck()
	{
		foreach (ItemBase inventoryItem in PartyInventory.InvenM.InventoryItems)
		{
			if (inventoryItem is Item_Active)
			{
				(inventoryItem as Item_Active).ChargeNow++;
			}
			Charged = true;
		}
	}

	public void NeedOne()
	{
		if (Charged)
		{
			Dialogue.conversationOptionIsHide = true;
		}
	}

	public void NeedPSkillChange()
	{
		if (SkillChanged)
		{
			Dialogue.conversationOptionIsHide = true;
		}
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		if (PlayData.Gold >= 400)
		{
			SkillChanged = true;
			PlayData.Gold -= 400;
			return;
		}
		Vector2 vector = FieldSystem.instance.MainCamera.WorldToScreenPoint(FieldSystem.instance.Player.transform.position);
		vector.x -= Screen.width / 2;
		vector.y -= Screen.height / 2;
		vector.y += 100f;
		EffectView.SimpleTextout(vector, ScriptLocalization.UI_Field_Object_Vending.Gold, Localposition: true, 0.8f);
	}

	public void NeedSkillBook()
	{
		if (SkillChanged || PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_SkillBookCharacter) < 2)
		{
			Dialogue.conversationOptionIsHide = true;
		}
	}

	public void GiveRareSkillBook()
	{
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 2);
		InventoryManager.Reward(InventoryManager.RewardKey(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare));
	}
}

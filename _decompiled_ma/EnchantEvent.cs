using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnchantEvent : InventoryManager
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private EnchantObject Main;

	public Button EnchantBtn;

	public TextMeshProUGUI EnchantText;

	public TextMeshProUGUI FirstUseText;

	public TextMeshProUGUI GoldText;

	public void Init(EventObject Evo, EnchantObject MainEn)
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(null);
		CreateInven(list);
		Main = MainEn;
		Eventobj = Evo;
		List<ButtonData> list2 = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_Enchant.Enchant;
		buttonData.NoDelete = true;
		buttonData.call = delegate
		{
			Enchant();
		};
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI_Field_Object.Leave;
		buttonData2.call = delegate
		{
			ESC();
		};
		list2.Add(buttonData);
		list2.Add(buttonData2);
		ButtonsUI.Init(list2);
		FieldSystem.instance.ShareAllyWindowEquipOn();
	}

	public void ESC()
	{
		Eventobj.ReturnMap();
		if (base.InventoryItems[0] != null && !ToInventoryBool())
		{
			InventoryManager.Reward(base.InventoryItems);
		}
		FieldSystem.instance.ShareAllyWindowOff();
		Object.Destroy(base.gameObject);
	}

	private void FixedUpdate()
	{
		if (Main.First)
		{
			if (base.InventoryItems[0] != null && base.InventoryItems[0] is Item_Skill && (base.InventoryItems[0] as Item_Skill).LucySkill)
			{
				GoldText.text = "550";
			}
			else
			{
				GoldText.text = "300";
			}
			FirstUseText.gameObject.SetActive(value: false);
			EnchantText.alignment = TextAlignmentOptions.Center;
		}
		else
		{
			ButtonsUI.Buttons[0].Text.text = ScriptLocalization.UI_Field_Object_Enchant.Enchant + " (" + ScriptLocalization.UI_Field_Object_Enchant.Sale + ")";
			GoldText.text = "0";
		}
		if (base.InventoryItems[0] != null)
		{
			if (!(base.InventoryItems[0] is Item_Equip) && !(base.InventoryItems[0] is Item_Skill) && !(base.InventoryItems[0].itemkey == GDEItemKeys.Item_Consume_GoldenApple))
			{
				ButtonsUI.Buttons[0].mybtn.interactable = false;
				EnchantBtn.interactable = false;
			}
			else if (Main.First)
			{
				if (base.InventoryItems[0] != null && base.InventoryItems[0] is Item_Skill && (base.InventoryItems[0] as Item_Skill).LucySkill)
				{
					if (PlayData.Gold < 550)
					{
						ButtonsUI.Buttons[0].mybtn.interactable = false;
						ButtonsUI.Buttons[0].Text.color = Color.gray;
						EnchantBtn.interactable = false;
					}
					else
					{
						ButtonsUI.Buttons[0].mybtn.interactable = true;
						ButtonsUI.Buttons[0].Text.color = Color.white;
						EnchantBtn.interactable = true;
					}
				}
				else if (PlayData.Gold < 300)
				{
					ButtonsUI.Buttons[0].mybtn.interactable = false;
					ButtonsUI.Buttons[0].Text.color = Color.gray;
					EnchantBtn.interactable = false;
				}
				else
				{
					ButtonsUI.Buttons[0].mybtn.interactable = true;
					ButtonsUI.Buttons[0].Text.color = Color.white;
					EnchantBtn.interactable = true;
				}
			}
			else
			{
				ButtonsUI.Buttons[0].mybtn.interactable = true;
				ButtonsUI.Buttons[0].Text.color = Color.white;
				EnchantBtn.interactable = true;
			}
		}
		else
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			EnchantBtn.interactable = false;
		}
	}

	public void Enchant()
	{
		if (base.InventoryItems[0] == null)
		{
			return;
		}
		if (Main.First)
		{
			if (base.InventoryItems[0] is Item_Skill && (base.InventoryItems[0] as Item_Skill).LucySkill)
			{
				PlayData.Gold -= 550;
			}
			else
			{
				PlayData.Gold -= 300;
			}
		}
		if (base.InventoryItems[0] is Item_Equip)
		{
			Item_Equip item_Equip = base.InventoryItems[0] as Item_Equip;
			string exsistKey = "";
			if (item_Equip.IsCurse)
			{
				if (!item_Equip.Enchant.CurseEnchant)
				{
					item_Equip.Curse = new EquipCurse();
					ItemEnchant.RandomCurseEnchant(item_Equip);
					item_Equip._Isidentify = false;
				}
			}
			else
			{
				if (item_Equip.Enchant != null)
				{
					exsistKey = item_Equip.Enchant.Key;
				}
				ItemEnchant.RandomEnchant(item_Equip, exsistKey);
			}
			InventoryManager.Reward(base.InventoryItems[0]);
		}
		else if (base.InventoryItems[0] is Item_Skill)
		{
			if ((base.InventoryItems[0] as Item_Skill).LucySkill)
			{
				InventoryManager.Reward(ItemBase.GetItem(new GDESkillData(PlayData.LucyRandomSkill())));
			}
			else
			{
				List<ItemBase> list = new List<ItemBase>();
				list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll));
				list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll));
				list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll));
				InventoryManager.Reward(list);
			}
		}
		else if (base.InventoryItems[0].itemkey == GDEItemKeys.Item_Consume_GoldenApple)
		{
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(new GDESkillData(PlayData.PublicRandomSkill())),
				ItemBase.GetItem(new GDESkillData(PlayData.LucyRandomSkill()))
			});
		}
		Main.First = true;
		DelItem(0);
		MasterAudio.PlaySound("Enchent");
		AfterFirstEnchant();
	}

	public void AfterFirstEnchant()
	{
		FirstUseText.gameObject.SetActive(value: false);
		EnchantText.alignment = TextAlignmentOptions.Center;
		EnchantBtn.interactable = false;
	}
}

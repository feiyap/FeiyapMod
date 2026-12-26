using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RandomItemBtn : InventoryManager
{
	public delegate void SelectItemClickDel(ItemBase item);

	public SelectItemUI Main;

	public Image Box;

	public Sprite NormalImage;

	public Sprite OverImage;

	public TextMeshProUGUI Name;

	public Image EffectImage;

	public List<Sprite> ItemEffects;

	public Transform TooltipTr;

	public SelectItemClickDel itemClickDel;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(ItemBase item)
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(item);
		Name.text = Misc.InputColor(item.GetName, item.ColorKey);
		EffectImage.sprite = ItemEffects[item.ItemClassNum];
		CreateInven(list);
		Align.GetComponentInChildren<ItemSlot>().SlotImage.color = new Color(0f, 0f, 0f, 0f);
	}

	public void OnPointerEnter()
	{
		Box.sprite = OverImage;
		GetComponent<RectTransform>().localScale = new Vector3(1.05f, 1.05f, 1.05f);
		if (base.InventoryItems[0] != null)
		{
			if (base.InventoryItems[0] is Item_Skill)
			{
				ToolTipWindow.SkillToolTip(base.transform, Skill.TempSkill((base.InventoryItems[0] as Item_Skill).SkillData.KeyID, PlayData.Battleallys[0], PlayData.TempBattleTeam), PlayData.Battleallys[0], 0, 1, tooltipdestroy: true, ViewSkill: false, ForceManaView: true);
			}
			else
			{
				ToolTipWindow.itemTooltip(TooltipTr, base.InventoryItems[0]);
			}
		}
	}

	public void OnPointerExit()
	{
		Box.sprite = NormalImage;
		GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		ToolTipWindow.ToolTipDestroy();
	}

	public void OnPointerClick()
	{
		if (itemClickDel != null)
		{
			itemClickDel(base.InventoryItems[0]);
		}
		else
		{
			InventoryManager.Reward(base.InventoryItems[0]);
		}
		Object.Destroy(Main.gameObject);
	}
}

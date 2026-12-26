using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StoreItemButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public Image Icon;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI Price;

	public Text Num;

	public bool SoldOut;

	public ItemBase Item;

	public Button MyButton;

	public int priceNum;

	public bool CashDesk;

	private bool IsFocus
	{
		get
		{
			if (base.transform.GetComponentInChildren<PadBox>() != null)
			{
				return true;
			}
			return false;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (Item.StackCount >= 1)
		{
			Num.text = Item.StackCount.ToString();
		}
		else if (Item.StackCount == 0)
		{
			Num.text = "";
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY) && Item is Item_Skill && IsFocus)
		{
			(Item as Item_Skill).SkillView();
		}
	}

	public void SetInfoUnlock(ItemBase _Item)
	{
		SetInfo(_Item, 0);
		MyButton.onClick.RemoveAllListeners();
		MyButton.onClick.AddListener(delegate
		{
			UnlockItem(Item);
		});
	}

	public void SetInfo(ItemBase _Item, int price = -1)
	{
		Item = _Item;
		Icon.sprite = Item.GetSprite;
		Item.Store = true;
		Name.text = Item.GetName;
		if (price == -1)
		{
			Price.text = _Item.Price().ToString();
			priceNum = _Item.Price();
		}
		else
		{
			Price.text = price.ToString();
			priceNum = price;
		}
		if (!string.IsNullOrEmpty(PlayData.SpalcialRule) && PlayData.TSavedata.SpRule.OpenSpecialStore && Object.FindObjectOfType<SpecialStore>() != null && Object.FindObjectOfType<SpecialStore>().SpecialRuleStore)
		{
			int num = PlayData.TSavedata.SpRule.StoreItemPrice(_Item);
			if (num != -1)
			{
				Price.text = num.ToString();
				priceNum = num;
			}
		}
		if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.StorePricePer != 0)
		{
			priceNum += (int)Misc.PerToNum(priceNum, PlayData.TSavedata.SpRule.RuleChange.StorePricePer);
			Price.text = priceNum.ToString();
		}
		if (PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.RuleChange.StorePricePer != 0)
		{
			priceNum += (int)Misc.PerToNum(priceNum, PlayData.TSavedata.bMist.RuleChange.StorePricePer);
			Price.text = priceNum.ToString();
		}
		MyButton.interactable = true;
		if (_Item.StackCount <= 0)
		{
			ChangeSoldOut();
		}
	}

	public void ChangeSoldOut()
	{
		SoldOut = true;
		MyButton.interactable = false;
		MyButton.gameObject.SetActive(value: false);
		for (int i = 0; i < base.transform.GetChild(0).childCount; i++)
		{
			base.transform.GetChild(0).GetChild(i).gameObject.SetActive(value: false);
		}
	}

	public void OnPointerEnter()
	{
		if (Item != null && !SoldOut)
		{
			ToolTipWindow.itemTooltip(base.transform, Item);
		}
	}

	public void OnPointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
	}

	public void UnlockItem(ItemBase Item)
	{
		ItemBase item = ItemBase.GetItem(Item.itemkey, 1);
		if (SaveManager.NowData.TimeMoney >= item.GetUnlockPrice)
		{
			SaveManager.NowData.TimeMoney -= item.GetUnlockPrice;
			ChangeSoldOut();
			SaveManager.savemanager.Save();
		}
	}

	public void BuyItem(ItemBase Item)
	{
		ItemBase item = ItemBase.GetItem(Item.itemkey, 1);
		if (PlayData.Gold >= priceNum)
		{
			InventoryManager.StoreBuy(new List<ItemBase> { item });
			PlayData.Gold -= priceNum;
			Item.StackCount--;
			if (Item.StackCount <= 0)
			{
				ChangeSoldOut();
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right && Item is Item_Skill)
		{
			(Item as Item_Skill).SkillView();
		}
	}
}

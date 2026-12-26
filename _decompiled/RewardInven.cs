using System.Collections;
using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class RewardInven : UI
{
	public InventoryManager MyInven;

	private bool On;

	public GameObject CancelWindow;

	public List<ButtonHighliteV2> Buttons = new List<ButtonHighliteV2>();

	public List<ButtonHighliteV2> Buttons2 = new List<ButtonHighliteV2>();

	private PadLayout InvenLayout;

	private PadLayout ButtonLayout;

	private PadLayout ButtonLayout2;

	private List<PadLayout> PrevLayout = new List<PadLayout>();

	public override void Start()
	{
		base.Start();
		if (InvenLayout == null)
		{
			PrevLayout.AddRange(GamepadManager.GetList());
			GamepadManager.GetList().Clear();
			GamepadManager.Add(PartyInventory.Ins.InvenLayout);
			InvenLayout = new PadLayout
			{
				ColumnNum = 8,
				Index = GamepadManager.LayoutMax,
				Size = new Vector2(80f, 80f),
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(RewardInven)
			};
			for (int i = 0; i < MyInven.Align.transform.childCount; i++)
			{
				InvenLayout.Targets.Add(MyInven.Align.transform.GetChild(i).GetComponent<RectTransform>());
			}
			GamepadManager.Add(InvenLayout);
			ButtonLayout = new PadLayout
			{
				ColumnNum = 2,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(RewardInven),
				UseBox = false
			};
			foreach (ButtonHighliteV2 button in Buttons)
			{
				ButtonLayout.Targets.Add(button.GetComponent<RectTransform>());
			}
			GamepadManager.Add(ButtonLayout);
			ButtonLayout2 = new PadLayout
			{
				ColumnNum = 2,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(RewardInven),
				UseBox = false,
				CanChangeLayout = false
			};
			foreach (ButtonHighliteV2 item in Buttons2)
			{
				ButtonLayout2.Targets.Add(item.GetComponent<RectTransform>());
			}
		}
		StartCoroutine(Delay());
	}

	private void Update()
	{
		if (!base.GetThisActive_NonUI)
		{
			return;
		}
		if (GamepadManager.IsPad)
		{
			if (InvenLayout != null && !GamepadManager.Find(InvenLayout))
			{
				GamepadManager.Add(InvenLayout);
			}
			if (ButtonLayout != null && !GamepadManager.Find(ButtonLayout))
			{
				GamepadManager.Add(ButtonLayout);
			}
		}
		if (!CancelWindow.activeSelf)
		{
			if (GamepadManager.IsPad)
			{
				GamepadManager.Remove(ButtonLayout2);
			}
			return;
		}
		if (!GamepadManager.Find(ButtonLayout2))
		{
			GamepadManager.Add(ButtonLayout2);
		}
		if (GamepadManager.Get() != ButtonLayout2)
		{
			GamepadManager.ChangeLayout(ButtonLayout2, IndexChange: true);
		}
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (On)
		{
			if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.E)))
			{
				MyInven.ToInventory();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
			{
				MyInven.ToInventory();
				LayoutUpdate_void();
			}
		}
	}

	public IEnumerator Delay()
	{
		yield return new WaitForSecondsRealtime(0.15f);
		On = true;
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(ButtonLayout);
			GamepadManager.IsLayoutMode = true;
		}
		GamepadManager.inst.ItemSelectDel = MoveItemToInventory;
	}

	private IEnumerator Delay2()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		if (GamepadManager.IsPad)
		{
			Buttons2[0].OnPointerEnter(null);
			if (ButtonLayout2 != null)
			{
				GamepadManager.IsLayoutMode = true;
				GamepadManager.Add(ButtonLayout2);
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(ButtonLayout2);
			}
		}
	}

	public void CancelButton()
	{
		foreach (ItemBase inventoryItem in MyInven.InventoryItems)
		{
			if (inventoryItem != null)
			{
				CancelWindow.SetActive(value: true);
				StartCoroutine(Delay2());
				return;
			}
		}
		GamepadManager.GetList().Clear();
		GamepadManager.GetList().AddRange(PrevLayout);
		LayoutUpdate_void();
		SelfDestroy();
	}

	public override void Delete()
	{
		if (!CancelWindow.activeSelf)
		{
			CancelButton();
			return;
		}
		CancelWindow.SetActive(value: false);
		GamepadManager.Remove(ButtonLayout2);
		GamepadManager.SetTargetIndex(1);
		GamepadManager.ChangeLayout(ButtonLayout);
		foreach (ButtonHighliteV2 item in Buttons2)
		{
			item.OnPointerExit(null);
		}
	}

	public void LayoutUpdate_void()
	{
		UIManager.inst.StartCoroutine(LayoutUpdate());
	}

	private IEnumerator LayoutUpdate()
	{
		yield return null;
		yield return null;
		if (MyInven.InventoryItems.Any((ItemBase v) => v != null))
		{
			yield break;
		}
		GamepadManager.GetList().Clear();
		GamepadManager.GetList().AddRange(PrevLayout);
		GamepadManager.SetTargetIndex(0);
		if (GamepadManager.IsLayoutMode)
		{
			if (GamepadManager.TypeExist(typeof(RandomEventUI), typeof(CharStatV4)))
			{
				GamepadManager.ChangeLayout(GamepadManager.LayoutMax - 1);
			}
			else
			{
				GamepadManager.IsLayoutMode = false;
			}
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		GamepadManager.inst.ItemSelectDel = null;
		if (MyInven.InventoryItems == null || MyInven.InventoryItems.Count <= 0)
		{
			return;
		}
		ItemBase itemBase = null;
		foreach (ItemBase inventoryItem in MyInven.InventoryItems)
		{
			if (inventoryItem != null && Misc.IsNecklace(inventoryItem))
			{
				itemBase = inventoryItem;
				break;
			}
		}
		if (itemBase != null)
		{
			InventoryManager.Reward(itemBase);
		}
	}

	private void MoveItemToInventory(ItemBase item)
	{
		if (item.MyManager == MyInven)
		{
			if (PartyInventory.InvenM.InventoryItems.Where((ItemBase v) => v == null).Count() <= 0)
			{
				if (item is Item_Equip)
				{
					(item as Item_Equip).PadClick();
				}
				else
				{
					EffectView.SimpleTextout(new Vector2(0f, 0f), ScriptLocalization.UI_Tooltip.InventoryFull, Localposition: true, 0.6f);
				}
			}
			else
			{
				PartyInventory.InvenM.AddNewItem(item);
				MyInven.DelItem(item);
			}
		}
		else if (item.MyManager == PartyInventory.InvenM && MyInven.InventoryItems.Where((ItemBase v) => v == null).Count() > 0)
		{
			MyInven.AddNewItem(item);
			PartyInventory.InvenM.DelItem(item);
		}
	}
}

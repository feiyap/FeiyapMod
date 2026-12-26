using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SelectItemUI : UI
{
	public RandomItemBtn SelectBtn;

	public GameObject ManyAlign;

	public bool ManyView;

	public GameObject BackButton;

	public Action<UI> BackButtonFunc;

	private List<RandomItemBtn> Items = new List<RandomItemBtn>();

	private int PadIndex = -1;

	private PadLayout layout;

	public PadScrollView PSV;

	public InventoryManager myInven;

	private void OnEnable()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.ListWait = true;
		}
		GamepadManager.GamepadWait = true;
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.ListWait = false;
		}
		GamepadManager.GamepadWait = false;
	}

	private IEnumerator Co_Delay()
	{
		yield return new WaitForSeconds(0.25f);
		MoveRight();
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Tab)))
		{
			OpenCharStat();
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
		{
			MoveLeft();
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
		{
			MoveRight();
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_UP) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_UP))
		{
			MoveUp();
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_DOWN) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_DOWN))
		{
			MoveDown();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
		{
			OpenCharStat();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			ApplyKey();
		}
	}

	private void OpenCharStat()
	{
		UIManager.BeforeUI.Add(this);
		UIManager.CharstatOpen();
	}

	private void ApplyKey()
	{
		if (PadIndex != -1)
		{
			UIManager.inst.StartCoroutine(Co_DelayApply());
			Items[PadIndex].OnPointerClick();
		}
	}

	public void ESC()
	{
		BackButtonFunc?.Invoke(this);
	}

	private IEnumerator Co_DelayApply()
	{
		yield return null;
		GamepadManager.Remove(layout);
	}

	private void Update()
	{
		if (layout == null || !base.GetThisActive)
		{
			return;
		}
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.ListWait = true;
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = false;
			GamepadManager.IsLayoutMode = true;
			if (!GamepadManager.Find(layout))
			{
				GamepadManager.Add(layout);
			}
			if (GamepadManager.Get() != layout)
			{
				GamepadManager.ChangeLayout(layout, IndexChange: true);
			}
			GamepadManager.SetTargetIndex(PadIndex);
		}
	}

	private void MoveLeft()
	{
		ToolTipWindow.ToolTipDestroy();
		PadIndex--;
		if (PadIndex < 0)
		{
			PadIndex = Items.Count - 1;
		}
		if (!Items[PadIndex].gameObject.activeSelf)
		{
			MoveLeft();
			return;
		}
		foreach (RandomItemBtn item in Items)
		{
			if (item.gameObject.activeSelf)
			{
				item.OnPointerExit();
			}
		}
		Items[PadIndex].OnPointerEnter();
	}

	private void MoveRight()
	{
		ToolTipWindow.ToolTipDestroy();
		PadIndex++;
		if (PadIndex > Items.Count - 1)
		{
			PadIndex = 0;
		}
		if (!Items[PadIndex].gameObject.activeSelf)
		{
			MoveRight();
			return;
		}
		foreach (RandomItemBtn item in Items)
		{
			if (item.gameObject.activeSelf)
			{
				item.OnPointerExit();
			}
		}
		Items[PadIndex].OnPointerEnter();
	}

	private void MoveUp()
	{
		ToolTipWindow.ToolTipDestroy();
		PadIndex -= myInven.Align.GetComponent<GridLayoutGroup>().constraintCount;
		if (PadIndex < 0)
		{
			PadIndex += myInven.Align.GetComponent<GridLayoutGroup>().constraintCount;
			return;
		}
		if (!Items[PadIndex].gameObject.activeSelf)
		{
			MoveRight();
			return;
		}
		foreach (RandomItemBtn item in Items)
		{
			if (item.gameObject.activeSelf)
			{
				item.OnPointerExit();
			}
		}
		Items[PadIndex].OnPointerEnter();
	}

	private void MoveDown()
	{
		ToolTipWindow.ToolTipDestroy();
		PadIndex += myInven.Align.GetComponent<GridLayoutGroup>().constraintCount;
		if (PadIndex > Items.Count - 1)
		{
			PadIndex -= myInven.Align.GetComponent<GridLayoutGroup>().constraintCount;
			return;
		}
		if (!Items[PadIndex].gameObject.activeSelf)
		{
			MoveRight();
			return;
		}
		foreach (RandomItemBtn item in Items)
		{
			if (item.gameObject.activeSelf)
			{
				item.OnPointerExit();
			}
		}
		Items[PadIndex].OnPointerEnter();
	}

	public void Init(List<ItemBase> item, RandomItemBtn.SelectItemClickDel itemClickDel = null, bool back = false)
	{
		GetComponent<Animator>().Play("On");
		if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.NoUnChangeablePassive && item.Any((ItemBase v) => v.UnChangeable))
		{
			List<ItemBase> list = new List<ItemBase>();
			foreach (ItemBase item2 in PlayData.ALLITEMLIST)
			{
				if (item2 is Item_Passive && !(item2 as Item_Passive).Unchangeable && (!item2.GetLock || SaveManager.NowData.unlockList.UnlockItems.Contains(item2.itemkey)))
				{
					list.Add(item2);
				}
			}
			item = list.Random(RandomClassKey.Passive, 3);
		}
		for (int num = 0; num < item.Count; num++)
		{
			RandomItemBtn component = UnityEngine.Object.Instantiate(SelectBtn.gameObject, myInven.Align.transform).GetComponent<RandomItemBtn>();
			component.Init(item[num]);
			component.Main = this;
			if (itemClickDel != null)
			{
				component.itemClickDel = itemClickDel;
			}
			Items.Add(component);
		}
		if (layout == null)
		{
			layout = new PadLayout
			{
				ColumnNum = myInven.Align.GetComponent<GridLayoutGroup>().constraintCount,
				Index = GamepadManager.LayoutMax,
				UseBox = false,
				CanChangeLayout = false,
				CanMoveThroughManager = false,
				LayoutType = typeof(SelectItemUI),
				TargetType = typeof(RandomItemBtn)
			};
			foreach (RandomItemBtn item3 in Items)
			{
				layout.Targets.Add(item3.GetComponent<RectTransform>());
			}
			GamepadManager.Add(layout);
			PSV.MainList = Items.Cast<object>().ToList();
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(layout, IndexChange: true);
			UIManager.inst.StartCoroutine(Co_Delay());
		}
		BackButton.SetActive(back);
		SizeFilter(item.Count);
	}

	public void Init(int Count, InventoryManager manager, bool Boss = false)
	{
		GetComponent<Animator>().Play("On");
		List<ItemBase> list = new List<ItemBase>();
		if (manager.InventoryItems[0] is Item_Equip)
		{
			for (int i = 0; i < Count; i++)
			{
				list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(manager.InventoryItems[0].ItemClassNum)));
			}
			myInven.CreateInven(list);
		}
		else if (manager.InventoryItems[0] is Item_Passive)
		{
			int num = 0;
			int num2 = 0;
			while (num < Count && num2 < 100)
			{
				ItemBase passiveRandom = PlayData.GetPassiveRandom();
				if (list.Count == 0)
				{
					list.Add(passiveRandom);
					num++;
				}
				else if (!list.Contains(passiveRandom))
				{
					list.Add(passiveRandom);
					num++;
				}
				else
				{
					num2++;
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				RandomItemBtn component = UnityEngine.Object.Instantiate(SelectBtn.gameObject, myInven.Align.transform).GetComponent<RandomItemBtn>();
				component.Init(list[j]);
				component.Main = this;
				Items.Add(component);
			}
		}
		SizeFilter(list.Count);
	}

	private void SizeFilter(int Count)
	{
		int num = 100;
		if (Count > myInven.Align.GetComponent<GridLayoutGroup>().constraintCount)
		{
			myInven.Align.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
		}
		else
		{
			myInven.Align.transform.localScale = Vector3.one;
		}
		if (Count == 3)
		{
			num = 80;
		}
		if (Count == 4)
		{
			num = 60;
		}
		if (Count == 5)
		{
			num = 40;
		}
		if (Count >= 6)
		{
			num = 20;
		}
		myInven.Align.GetComponent<GridLayoutGroup>().spacing = new Vector2(num, 50f);
	}
}

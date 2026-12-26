using System;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RandomEventUI : UI
{
	public InventoryManager MainInven;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI Desc;

	public TextMeshProUGUI Desc_Inven;

	public List<TextMeshProUGUI> ButtonTexts;

	public List<Button> ButtonList;

	public List<SimpleTooltip> ButtonTooltips;

	public Transform ButtonTrans;

	public GameObject BackButton;

	public GameObject HelpObj;

	private string TooltipText;

	private GameObject NowTooltip;

	public GameObject Layout;

	public RandomEventBaseScript MainScript;

	public GDERandomEventData MainEventData;

	public EventObject MainEventObject;

	public string MainKey;

	public GameObject OriginalButton;

	public GameObject Content_Inventory;

	public GameObject Content_NonInventory;

	public string NowMainString;

	public Image ObjectImage;

	public Image Background;

	public List<Sprite> StageBGSprites;

	public Sprite EarlySprite;

	private int PadIndex = -1;

	private PadLayout ButtonLayout = new PadLayout();

	private PadLayout InvenLayout = new PadLayout();

	private PadLayout EquipLayout;

	private bool isOn;

	private List<RectTransform> EquipTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < FieldSystem.instance.PartyWindow.Count; i++)
			{
				for (int num = FieldSystem.instance.PartyWindow[i].MyInven.Align.transform.childCount - 1; num >= 0; num--)
				{
					list.Add(FieldSystem.instance.PartyWindow[i].MyInven.Align.transform.GetChild(num).GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	private List<RectTransform> InvenTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < MainInven.Align.transform.childCount; i++)
			{
				if (MainInven.Align.transform.GetChild(i).gameObject.activeInHierarchy)
				{
					list.Add(MainInven.Align.transform.GetChild(i).GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	private List<RectTransform> ButtonTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (Button button in ButtonList)
			{
				if (button.gameObject.activeInHierarchy && button.interactable)
				{
					list.Add(button.GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public new void Start()
	{
		LayoutSetting();
	}

	private IEnumerator Co_Delay(bool flag)
	{
		if (GamepadManager.IsPad)
		{
			yield return new WaitForSeconds(0.25f);
			GamepadManager.IsLayoutMode = true;
			isOn = true;
			if (!flag)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(ButtonLayout, IndexChange: true);
			}
		}
	}

	private void LayoutSetting()
	{
		GamepadManager.ListClear();
		bool flag = false;
		GamepadManager.Add(PartyInventory.Ins.InvenLayout);
		if (Content_Inventory.activeSelf)
		{
			InvenLayout = new PadLayout();
			InvenLayout.ColumnNum = 3;
			InvenLayout.Index = GamepadManager.LayoutMax;
			InvenLayout.LayoutType = typeof(RandomEventUI);
			InvenLayout.TargetType = typeof(ItemSlot);
			InvenLayout.Size = new Vector2(80f, 80f);
			GamepadManager.Add(InvenLayout);
			flag = true;
		}
		ButtonLayout = new PadLayout();
		ButtonLayout.ColumnNum = 1;
		ButtonLayout.Index = GamepadManager.LayoutMax;
		ButtonLayout.LayoutType = typeof(RandomEventUI);
		ButtonLayout.TargetType = typeof(Button);
		ButtonLayout.UseBox = false;
		GamepadManager.inst.ItemSelectDel = MoveItem;
		GamepadManager.Add(ButtonLayout);
		if (Content_Inventory.activeSelf)
		{
			int num = 0;
			foreach (Character item in PlayData.TSavedata.Party)
			{
				num += item.Equip.Count;
			}
			EquipLayout = new PadLayout();
			EquipLayout.ColumnNum = num;
			EquipLayout.Index = GamepadManager.LayoutMax;
			EquipLayout.TargetType = typeof(ItemSlot);
			EquipLayout.LayoutType = typeof(RandomEventUI);
			EquipLayout.Size = new Vector2(80f, 80f);
			GamepadManager.Add(EquipLayout);
		}
		GamepadManager.LayoutStop = false;
		if (GamepadManager.IsPad)
		{
			StartCoroutine(Co_Delay(flag));
		}
		else
		{
			isOn = true;
		}
	}

	private void Update()
	{
		if (GamepadManager.IsPad && isOn && !GameObject.FindGameObjectWithTag("BattleStop"))
		{
			if (!GamepadManager.Find(ButtonLayout))
			{
				LayoutSetting();
			}
			GamepadManager.IsLayoutMode = true;
		}
		if (MainEventData.UseItemSlot >= 1 && !FieldSystem.instance.ShareAllyWindow && !UIManager.inst.CharstatUI.activeInHierarchy)
		{
			FieldSystem.instance.ShareAllyWindowEquipOn();
		}
		else if (UIManager.inst.CharstatUI.activeInHierarchy)
		{
			FieldSystem.instance.ShareAllyWindowOff();
		}
		if ((Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY)) && !FieldSystem.instance.TargetSelecting && Misc.NullCheck(UIManager.NowActiveUI) && !DisableBack && !UIManager.GetIsdialogue)
		{
			Delete();
		}
		if (MainScript != null)
		{
			string text = MainScript.DescExtended(NowMainString);
			Desc.text = text;
			Desc_Inven.text = text;
		}
		if (NowTooltip != null && Input.anyKeyDown)
		{
			UnityEngine.Object.Destroy(NowTooltip);
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.Q))
			{
				HelpTooltip();
			}
		}
		else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[9]))
		{
			HelpTooltip();
		}
		if (GamepadManager.IsPad && GamepadManager.IsLayoutMode)
		{
			if (GamepadManager.Get() != ButtonLayout)
			{
				foreach (Button button in ButtonList)
				{
					if (button.gameObject.activeSelf)
					{
						button.GetComponent<ButtonHighliteV2>().OnPointerExit(null);
					}
				}
			}
			if (GamepadManager.FindWithLayoutType(typeof(RewardInven)).Count == 0)
			{
				GamepadManager.inst.ItemSelectDel = MoveItem;
			}
		}
		if (GamepadManager.IsLayoutMode)
		{
			if (EquipLayout != null)
			{
				EquipLayout.Targets = EquipTrs;
			}
			if (InvenLayout != null)
			{
				InvenLayout.Targets = InvenTrs;
			}
			if (ButtonLayout != null)
			{
				ButtonLayout.Targets = ButtonTrs;
			}
		}
		PadInput();
	}

	private void PadInput()
	{
		if (!GameObject.FindGameObjectWithTag("BattleStop") && !FieldSystem.instance.TargetSelecting && Input.GetKeyDown(GamepadManager.XBOX_Y_KEY) && GamepadManager.IsTarget_NoItem_or_ItemIsNull())
		{
			HelpTooltip();
		}
	}

	public void MoveItem(ItemBase item)
	{
		if (!Content_Inventory.activeSelf || MainInven.NoSlot || !MainInven.Align.transform.GetChild(0).gameObject.activeInHierarchy || (item.MyManager is CharEquipInven && item.UnChangeable))
		{
			return;
		}
		InventoryManager myManager = item.MyManager;
		if (MainInven.InventoryItems != null && MainInven.InventoryItems[0] != null)
		{
			if (myManager == PartyInventory.InvenM)
			{
				MainInven.ToInventory(DestroyManager: false, NoSound: false);
				MainInven.AddNewItem(item);
				myManager.DelItem(item);
			}
			else
			{
				MainInven.ToInventory(DestroyManager: false, NoSound: false);
			}
		}
		else
		{
			List<ItemBase> list = new List<ItemBase>();
			list.Add(item);
			myManager.DelItem(item);
			MainInven.CreateInven(list);
			InvenLayout.Targets[0] = MainInven.Align.transform.GetChild(0).GetComponent<RectTransform>();
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(ButtonLayout, IndexChange: true);
		}
	}

	private void MoveUp()
	{
		ToolTipWindow.ToolTipDestroy();
		PadIndex--;
		if (PadIndex < 0)
		{
			PadIndex = ButtonList.Count - 1;
		}
		if (!ButtonList[PadIndex].gameObject.activeSelf)
		{
			MoveUp();
			return;
		}
		foreach (Button button in ButtonList)
		{
			if (button.gameObject.activeSelf)
			{
				button.GetComponent<ButtonHighliteV2>().OnPointerExit(null);
			}
		}
		ButtonList[PadIndex].GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
		SimpleTooltip component = ButtonList[PadIndex].GetComponent<SimpleTooltip>();
		if (component != null && (!string.IsNullOrEmpty(component.TooltipString) || !string.IsNullOrEmpty(component.ToolTipString_l2)))
		{
			component.OnPointerEnter(null);
		}
	}

	private void MoveDown()
	{
		ToolTipWindow.ToolTipDestroy();
		PadIndex++;
		if (PadIndex > ButtonList.Count - 1)
		{
			PadIndex = 0;
		}
		if (!ButtonList[PadIndex].gameObject.activeSelf)
		{
			MoveDown();
			return;
		}
		foreach (Button button in ButtonList)
		{
			if (button.gameObject.activeSelf)
			{
				button.GetComponent<ButtonHighliteV2>().OnPointerExit(null);
			}
		}
		ButtonList[PadIndex].GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
		SimpleTooltip component = ButtonList[PadIndex].GetComponent<SimpleTooltip>();
		if (component != null && (!string.IsNullOrEmpty(component.TooltipString) || !string.IsNullOrEmpty(component.ToolTipString_l2)))
		{
			component.OnPointerEnter(null);
		}
	}

	public void HelpTooltip()
	{
		NowTooltip = ToolTipWindow.NewToolTip(HelpObj.transform, TooltipText, 450, new Vector2(0f, 0.05f), Vector2.zero, Vector2.zero);
	}

	public override void Delete()
	{
		if (FieldSystem.instance.TargetSelecting)
		{
			FieldSystem.instance.Cancel();
		}
		if (MainInven != null && MainInven.InventoryItems != null && !MainInven.ItemView)
		{
			foreach (ItemBase inventoryItem in MainInven.InventoryItems)
			{
				if (inventoryItem != null)
				{
					if (!MainInven.ToInventoryBool())
					{
						InventoryManager.Reward(MainInven.InventoryItems);
					}
					break;
				}
			}
		}
		GamepadManager.Remove(InvenLayout);
		GamepadManager.Remove(ButtonLayout);
		GamepadManager.Remove(EquipLayout);
		GamepadManager.IsLayoutMode = false;
		if (MainEventData.UseItemSlot >= 1)
		{
			FieldSystem.instance.ShareAllyWindowOff();
		}
		if (MainEventObject != null)
		{
			MainEventObject.ReturnMap(this);
		}
		else
		{
			base.Delete();
		}
	}

	public void EventInit(string RandomEvent, RandomEventBaseScript MainScriptT = null, EventObject evob = null)
	{
		ButtonTexts = new List<TextMeshProUGUI>();
		ButtonList = new List<Button>();
		ButtonTooltips = new List<SimpleTooltip>();
		MainEventData = new GDERandomEventData(RandomEvent);
		FieldSystem.instance.MainUICanvasOff = false;
		if (evob != null)
		{
			MainEventObject = evob;
		}
		MainKey = RandomEvent;
		NowMainString = MainEventData.EventDetails;
		TooltipText = MainEventData.Desc;
		if (PlayData.TSavedata.StageNum == 0 || PlayData.TSavedata.StageNum == 1)
		{
			Background.sprite = StageBGSprites[0];
			if (!string.IsNullOrEmpty(MainEventData.MainImage_Path))
			{
				AddressableLoadManager.LoadAsyncAction(MainEventData.MainImage_Path, AddressableLoadManager.ManageType.Stage, ObjectImage);
			}
			else
			{
				ObjectImage.sprite = EarlySprite;
			}
		}
		if (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3)
		{
			Background.sprite = StageBGSprites[1];
			if (!string.IsNullOrEmpty(MainEventData.MainImage_2Stage_Path))
			{
				AddressableLoadManager.LoadAsyncAction(MainEventData.MainImage_2Stage_Path, AddressableLoadManager.ManageType.Stage, ObjectImage);
			}
			else
			{
				ObjectImage.sprite = EarlySprite;
			}
		}
		if (PlayData.TSavedata.StageNum == 4)
		{
			Background.sprite = StageBGSprites[2];
			if (!string.IsNullOrEmpty(MainEventData.MainImage_3Stage_Path))
			{
				AddressableLoadManager.LoadAsyncAction(MainEventData.MainImage_3Stage_Path, AddressableLoadManager.ManageType.Stage, ObjectImage);
			}
			else
			{
				ObjectImage.sprite = EarlySprite;
			}
		}
		if (PlayData.TSavedata.StageNum == 5)
		{
			Background.sprite = StageBGSprites[3];
			if (!string.IsNullOrEmpty(MainEventData.MainImage_Path))
			{
				AddressableLoadManager.LoadAsyncAction(MainEventData.MainImage_Path, AddressableLoadManager.ManageType.Stage, ObjectImage);
			}
			else
			{
				ObjectImage.sprite = EarlySprite;
			}
		}
		if (MainScriptT == null)
		{
			Type type = Type.GetType(MainEventData.Script);
			if (type != null)
			{
				MainScript = (RandomEventBaseScript)Activator.CreateInstance(type);
			}
		}
		else
		{
			MainScript = MainScriptT;
		}
		MainScript.MainData = MainEventData;
		MainScript.MyUI = this;
		MainScript.MyEventObejct = MainEventObject;
		Name.text = MainEventData.Name;
		if (!MainScript.Inited)
		{
			MainScript.EventInit_Base();
			MainScript.EventInit();
			MainScript.Inited = true;
		}
		if (MainEventData.DisableBackButton)
		{
			BackButton.SetActive(value: false);
		}
		if (MainEventData.UseItemSlot >= 1)
		{
			Content_Inventory.SetActive(value: true);
			Content_NonInventory.SetActive(value: false);
			if (MainEventData.ItemSlotView)
			{
				MainInven.ItemView = true;
				MainInven.NoSlot = true;
			}
			MainInven.CreateInven(MainEventData.UseItemSlot, IsUsePlusIcon: true);
			FieldSystem.instance.ShareAllyWindowEquipOn();
		}
		else
		{
			Content_Inventory.SetActive(value: false);
			Content_NonInventory.SetActive(value: true);
			Name.rectTransform.anchoredPosition = new Vector2(-341f, 100f);
			Content_NonInventory.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -60f);
			ButtonTrans.GetComponent<RectTransform>().anchoredPosition = new Vector2(-341f, -180f);
		}
		MainScript.MyInven = MainInven;
		for (int i = 0; i < 4; i++)
		{
			ButtonList.Add(UnityEngine.Object.Instantiate(OriginalButton, ButtonTrans).GetComponent<Button>());
			ButtonTexts.Add(ButtonList[i].GetComponentInChildren<TextMeshProUGUI>());
			ButtonTooltips.Add(ButtonList[i].GetComponent<SimpleTooltip>());
			ButtonList[i].gameObject.SetActive(value: false);
			if (MainEventData.UseButton.Count > i)
			{
				ButtonTexts[i].text = MainEventData.UseButton[i];
				ButtonList[i].gameObject.SetActive(value: true);
			}
			if (i == 0)
			{
				ButtonList[i].onClick.AddListener(MainScript.UseButton1);
				if (MainEventData.UseButtonTooltip.Count > 0 && MainEventData.UseButtonTooltip[i] != "")
				{
					ButtonTooltips[i].enabled = true;
					ButtonTooltips[i].TooltipString = MainEventData.UseButtonTooltip[i];
				}
			}
			if (i == 1)
			{
				ButtonList[i].onClick.AddListener(MainScript.UseButton2);
				if (MainEventData.UseButtonTooltip.Count > 1 && MainEventData.UseButtonTooltip[i] != "")
				{
					ButtonTooltips[i].enabled = true;
					ButtonTooltips[i].TooltipString = MainEventData.UseButtonTooltip[i];
				}
			}
			if (i == 2)
			{
				ButtonList[i].onClick.AddListener(MainScript.UseButton3);
				if (MainEventData.UseButtonTooltip.Count > 2 && MainEventData.UseButtonTooltip[i] != "")
				{
					ButtonTooltips[i].enabled = true;
					ButtonTooltips[i].TooltipString = MainEventData.UseButtonTooltip[i];
				}
			}
			if (i == 3)
			{
				ButtonList[i].onClick.AddListener(MainScript.UseButton4);
				if (MainEventData.UseButtonTooltip.Count > 3 && MainEventData.UseButtonTooltip[i] != "")
				{
					ButtonTooltips[i].enabled = true;
					ButtonTooltips[i].TooltipString = MainEventData.UseButtonTooltip[i];
				}
			}
		}
		MainScript.EventOpen_Base();
		MainScript.EventOpen();
		LayoutUpdate();
	}

	private IEnumerator LayoutUpdateCo()
	{
		Layout.GetComponent<VerticalLayoutGroup>().enabled = false;
		yield return new WaitForSeconds(0.01f);
		Layout.GetComponent<VerticalLayoutGroup>().enabled = true;
		yield return new WaitForSeconds(0.01f);
		Layout.GetComponent<VerticalLayoutGroup>().enabled = false;
		yield return new WaitForSeconds(0.01f);
		Layout.GetComponent<VerticalLayoutGroup>().enabled = true;
	}

	public void LayoutUpdate()
	{
	}
}

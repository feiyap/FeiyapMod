using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemCollection : CollectionBase
{
	[HideInInspector]
	public enum Category
	{
		Equip,
		Passive,
		Useful,
		SwimDLC,
		CasinoDLC
	}

	private List<GameObject> Align = new List<GameObject>();

	[Header("Contain Object")]
	public GameObject EAlign;

	public GameObject PAlign;

	public GameObject UAlign;

	public GameObject SwimDLCAlign;

	public GameObject CasinoDLCAlign;

	public GameObject ButtonAlign;

	public GameObject ItemPrefab;

	public List<Sprite> ClassImages;

	public List<Sprite> BarImages;

	private List<string> ConsumableKeys = new List<string>();

	private List<string> EquipKeys = new List<string>();

	private List<string> MiscKeys = new List<string>();

	private List<string> PassiveKeys = new List<string>();

	private List<string> PotionsKeys = new List<string>();

	private List<string> ScrollKeys = new List<string>();

	private List<string> UsefulKeys = new List<string>();

	private List<Sprite> PotionSpritesList = new List<Sprite>();

	private List<Sprite> ScrollSpritesList = new List<Sprite>();

	public List<ItemBase> ItemList = new List<ItemBase>();

	public List<ItemBase> EquipList = new List<ItemBase>();

	public List<ItemBase> PassiveList = new List<ItemBase>();

	public List<ItemBase> UsefulList = new List<ItemBase>();

	public List<ItemBase> SwimDLCList = new List<ItemBase>();

	public List<ItemBase> CasinoDLCList = new List<ItemBase>();

	public List<GameObject> ItemPrefabList = new List<GameObject>();

	public List<GameObject> EquipPrefabList = new List<GameObject>();

	public List<GameObject> PassivePrefabList = new List<GameObject>();

	public List<GameObject> UsefulPrefabList = new List<GameObject>();

	public List<GameObject> SwimDLCPrefabList = new List<GameObject>();

	public List<GameObject> CasinoDLCPrefabList = new List<GameObject>();

	public List<RectTransform> Categories = new List<RectTransform>();

	[Header("Contain UI")]
	private List<PageNum> AllPageList = new List<PageNum>();

	private List<PageNum> EPageNumList = new List<PageNum>();

	private List<PageNum> PPageNumList = new List<PageNum>();

	private List<PageNum> UPageNumList = new List<PageNum>();

	private List<PageNum> SwimDLCPageNumList = new List<PageNum>();

	private List<PageNum> CasinoDLCPageNumList = new List<PageNum>();

	private int EPageIndex;

	private int PPageIndex;

	private int UPageIndex;

	private int APageIndex;

	private int SwimDLCPageIndex;

	private int CasinoDLCPageIndex;

	public List<GameObject> PageFlipBtn;

	public GameObject EquipBG;

	public GameObject EquipImage;

	public TextMeshProUGUI EquipText;

	public GameObject PassiveBG;

	public GameObject PassiveImage;

	public TextMeshProUGUI PassiveText;

	public GameObject UsefulBG;

	public GameObject UsefulImage;

	public TextMeshProUGUI UsefulText;

	public GameObject SwimDLCBG;

	public GameObject SwimDLCImage;

	public TextMeshProUGUI SwimDLCText;

	public GameObject CasinoDLCBG;

	public GameObject CasinoDLCImage;

	public TextMeshProUGUI CasinoDLCText;

	public GameObject CategorySelectEffect;

	private int ItemNum;

	private int PageCount = 32;

	public int PNum;

	private int PadIndex_Item;

	private int PadIndex_Cate;

	private int NowAlignIndex;

	private Vector2 _PadSize = Vector2.one;

	private List<Transform> CategoryTransformList = new List<Transform>();

	private Category category;

	public bool CantDestroy
	{
		get
		{
			if (!GamepadManager.IsLayoutMode)
			{
				return false;
			}
			if (Layouts.Count > 0 && GamepadManager.Get() == Layouts["ItemLayout"])
			{
				return true;
			}
			return false;
		}
	}

	public static bool SpecificActive { get; private set; }

	private void Start()
	{
		Init();
	}

	private void Awake()
	{
		SpecificActive = true;
	}

	private void OnDestroy()
	{
		SpecificActive = false;
	}

	private void Update()
	{
		if (GamepadManager.IsLayoutMode && Layouts.Count > 0 && GamepadManager.Get() == Layouts["ItemLayout"])
		{
			if (GamepadManager.GetTargetIndex() < PageCount * PNum)
			{
				LeftFlipBtn();
			}
			if (GamepadManager.GetTargetIndex() >= PageCount * (PNum + 1))
			{
				RightFlipBtn();
			}
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.A) || Collections.Scroll > 0f || Input.GetKeyDown(KeyCode.LeftArrow))
			{
				LeftFlipBtn();
			}
			if (Input.GetKeyDown(KeyCode.D) || Collections.Scroll < 0f || Input.GetKeyDown(KeyCode.RightArrow))
			{
				RightFlipBtn();
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Collections.Scroll > 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]))
			{
				LeftFlipBtn();
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Collections.Scroll < 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
			{
				RightFlipBtn();
			}
		}
	}

	private void Init()
	{
		Align.Add(EAlign);
		Align.Add(PAlign);
		Align.Add(UAlign);
		Align.Add(SwimDLCAlign);
		Align.Add(CasinoDLCAlign);
		CategoryTransformList.Add(EquipBG.transform);
		CategoryTransformList.Add(PassiveBG.transform);
		CategoryTransformList.Add(UsefulBG.transform);
		CategoryTransformList.Add(SwimDLCBG.transform);
		CategoryTransformList.Add(CasinoDLCBG.transform);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Consume, out ConsumableKeys);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Equip, out EquipKeys);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Misc, out MiscKeys);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Passive, out PassiveKeys);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out PotionsKeys);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Scroll, out ScrollKeys);
		foreach (string equipKey in EquipKeys)
		{
			EquipList.Add(ItemBase.GetItem(equipKey));
		}
		EquipList.Sort(new DebugScript.ClassComparer());
		foreach (string miscKey in MiscKeys)
		{
			_ = miscKey;
		}
		foreach (string passiveKey in PassiveKeys)
		{
			PassiveList.Add(ItemBase.GetItem(passiveKey));
		}
		foreach (string potionsKey in PotionsKeys)
		{
			UsefulList.Add(ItemBase.GetItem(potionsKey));
			UsefulKeys.Add(potionsKey);
		}
		foreach (string scrollKey in ScrollKeys)
		{
			UsefulList.Add(ItemBase.GetItem(scrollKey));
			UsefulKeys.Add(scrollKey);
		}
		foreach (string consumableKey in ConsumableKeys)
		{
			UsefulList.Add(ItemBase.GetItem(consumableKey));
			UsefulKeys.Add(consumableKey);
		}
		foreach (ItemBase equip in EquipList)
		{
			ItemList.Add(equip);
		}
		foreach (ItemBase passive in PassiveList)
		{
			ItemList.Add(passive);
		}
		foreach (ItemBase useful in UsefulList)
		{
			ItemList.Add(useful);
		}
		for (int i = 0; i < EquipList.Count; i++)
		{
			new GDEItem_EquipData(EquipList[i].itemkey);
			if (EquipList[i].GetOff || EquipList[i] is Item_Skill)
			{
				EquipList.RemoveAt(i);
				i--;
			}
		}
		for (int j = 0; j < PassiveList.Count; j++)
		{
			if (PassiveList[j].GetOff || PassiveList[j] is Item_Skill)
			{
				PassiveList.RemoveAt(j);
				j--;
			}
		}
		for (int k = 0; k < UsefulList.Count; k++)
		{
			if (UsefulList[k].GetOff || UsefulList[k] is Item_Skill)
			{
				UsefulList.RemoveAt(k);
				k--;
			}
			if (UsefulList[k] is Item_Potions)
			{
				(UsefulList[k] as Item_Potions).Debug = true;
			}
			if (UsefulList[k] is Item_Scroll)
			{
				(UsefulList[k] as Item_Scroll).Debug = true;
			}
		}
		foreach (string item in new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_Scrolls).Sprites_Path)
		{
			ScrollSpritesList.Add(AddressableLoadManager.LoadAsyncCompletion<Sprite>(item, AddressableLoadManager.ManageType.Collection));
		}
		foreach (ItemBase equip2 in EquipList)
		{
			if (equip2.itemkey.Contains("SwimDLC"))
			{
				SwimDLCList.Add(equip2);
				continue;
			}
			if (equip2.itemkey.Contains("CasinoDLC"))
			{
				CasinoDLCList.Add(equip2);
				continue;
			}
			GameObject gameObject = Object.Instantiate(ItemPrefab, EAlign.transform);
			gameObject.GetComponent<ItemPrefab>().ItemName.text = equip2.GetName;
			gameObject.GetComponent<ItemPrefab>().ItemName2.text = equip2.GetName;
			gameObject.GetComponent<ItemPrefab>().ClassImage.sprite = ClassImages[equip2.ItemClassNum];
			gameObject.GetComponent<ItemPrefab>().ItemImage.sprite = equip2.GetSprite;
			gameObject.GetComponent<ItemPrefab>().BarImage.sprite = BarImages[equip2.ItemClassNum];
			gameObject.GetComponent<ItemPrefab>().index = ItemNum;
			gameObject.GetComponent<ItemPrefab>().itemkey = equip2.itemkey;
			gameObject.GetComponent<SimpleTooltip>().enabled = true;
			gameObject.GetComponent<SimpleTooltip>().TooltipString = equip2.ToolTip();
			if (!SaveManager.savemanager._DebugMode)
			{
				if (new GDEItem_EquipData(equip2.itemkey).SpecialUnlock && !SaveManager.NowData.unlockList.FoundEquip.Contains(equip2.itemkey) && !SaveManager.NowData.unlockList.UnlockItems.Contains(equip2.itemkey))
				{
					gameObject.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
				if (!SaveManager.NowData.unlockList.FoundEquip.Contains(equip2.itemkey) && !SaveManager.NowData.unlockList.UnlockItems.Contains(equip2.itemkey) && !equip2.GetLock)
				{
					gameObject.GetComponent<ItemPrefab>().ItemImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
					gameObject.GetComponent<CanvasGroup>().alpha = 0.7f;
					gameObject.GetComponent<ItemPrefab>().ClassImage.GetComponent<Image>().enabled = false;
					gameObject.GetComponent<ItemPrefab>().BarImage.gameObject.SetActive(value: false);
					gameObject.GetComponent<ItemPrefab>().ItemName.fontStyle = FontStyles.Normal;
					gameObject.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections.Unknown;
					gameObject.GetComponent<ItemPrefab>().ItemName2.fontStyle = FontStyle.Normal;
					gameObject.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections.Unknown;
				}
				if (equip2.GetLock && !SaveManager.NowData.unlockList.UnlockItems.Contains(equip2.itemkey) && !SaveManager.NowData.unlockList.FoundEquip.Contains(equip2.itemkey))
				{
					gameObject.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
			}
			ItemPrefabList.Add(gameObject);
			EquipPrefabList.Add(gameObject);
			ItemNum++;
		}
		EPageIndex = EquipList.Count / PageCount;
		if (EquipList.Count % PageCount == 0)
		{
			EPageIndex--;
		}
		for (int l = 0; l <= EPageIndex; l++)
		{
			GameObject g = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			g.GetComponent<PageNum>().Index = l;
			g.GetComponent<PageNum>().MyButton.onClick.AddListener(delegate
			{
				InitEquipPage(g.GetComponent<PageNum>().Index);
			});
			g.GetComponent<PageNum>().Init();
			g.GetComponent<PageNum>().Main = this;
			EPageNumList.Add(g.GetComponent<PageNum>());
		}
		foreach (PageNum ePageNum in EPageNumList)
		{
			AllPageList.Add(ePageNum);
		}
		foreach (ItemBase passive2 in PassiveList)
		{
			if (passive2.itemkey.Contains("SwimDLC"))
			{
				SwimDLCList.Add(passive2);
				continue;
			}
			if (passive2.itemkey.Contains("CasinoDLC"))
			{
				CasinoDLCList.Add(passive2);
				continue;
			}
			GameObject gameObject2 = Object.Instantiate(ItemPrefab, PAlign.transform);
			gameObject2.GetComponent<ItemPrefab>().ItemName.text = passive2.GetName;
			gameObject2.GetComponent<ItemPrefab>().ItemName2.text = passive2.GetName;
			gameObject2.GetComponent<ItemPrefab>().ClassImage.sprite = ClassImages[passive2.ItemClassNum];
			gameObject2.GetComponent<ItemPrefab>().ItemImage.sprite = passive2.GetSprite;
			gameObject2.GetComponent<ItemPrefab>().BarImage.sprite = BarImages[passive2.ItemClassNum];
			gameObject2.GetComponent<ItemPrefab>().index = ItemNum;
			gameObject2.GetComponent<ItemPrefab>().itemkey = passive2.itemkey;
			gameObject2.GetComponent<SimpleTooltip>().TooltipString = passive2.ToolTip();
			if (!SaveManager.savemanager._DebugMode)
			{
				if (!SaveManager.NowData.unlockList.FoundPassive.Contains(passive2.itemkey) && !passive2.GetLock && !SaveManager.NowData.unlockList.UnlockItems.Contains(passive2.itemkey))
				{
					gameObject2.GetComponent<ItemPrefab>().ItemImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
					gameObject2.GetComponent<CanvasGroup>().alpha = 0.7f;
					gameObject2.GetComponent<ItemPrefab>().ClassImage.GetComponent<Image>().enabled = false;
					gameObject2.GetComponent<ItemPrefab>().BarImage.gameObject.SetActive(value: false);
					gameObject2.GetComponent<ItemPrefab>().ItemName.fontStyle = FontStyles.Normal;
					gameObject2.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections.Unknown;
					gameObject2.GetComponent<ItemPrefab>().ItemName2.fontStyle = FontStyle.Normal;
					gameObject2.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections.Unknown;
				}
				if (passive2.GetLock && !SaveManager.NowData.unlockList.UnlockItems.Contains(passive2.itemkey) && !SaveManager.NowData.unlockList.FoundPassive.Contains(passive2.itemkey))
				{
					gameObject2.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject2.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject2.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
			}
			ItemPrefabList.Add(gameObject2);
			PassivePrefabList.Add(gameObject2);
			ItemNum++;
		}
		PPageIndex = PassiveList.Count / PageCount;
		if (PassiveList.Count % PageCount == 0)
		{
			PPageIndex--;
		}
		for (int num = 0; num <= PPageIndex; num++)
		{
			GameObject g2 = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			g2.GetComponent<PageNum>().Index = num;
			g2.GetComponent<PageNum>().MyButton.onClick.AddListener(delegate
			{
				InitPassivePage(g2.GetComponent<PageNum>().Index);
			});
			g2.GetComponent<PageNum>().Init();
			g2.GetComponent<PageNum>().Main = this;
			PPageNumList.Add(g2.GetComponent<PageNum>());
		}
		foreach (PageNum pPageNum in PPageNumList)
		{
			pPageNum.gameObject.SetActive(value: false);
			AllPageList.Add(pPageNum);
		}
		int num2 = 0;
		foreach (ItemBase useful2 in UsefulList)
		{
			if (useful2.itemkey.Contains("SwimDLC"))
			{
				SwimDLCList.Add(useful2);
				continue;
			}
			if (useful2.itemkey.Contains("CasinoDLC"))
			{
				CasinoDLCList.Add(useful2);
				continue;
			}
			GameObject gameObject3 = Object.Instantiate(ItemPrefab, UAlign.transform);
			gameObject3.GetComponent<ItemPrefab>().ItemName.text = useful2.GetName;
			gameObject3.GetComponent<ItemPrefab>().ItemName2.text = useful2.GetName;
			gameObject3.GetComponent<ItemPrefab>().ClassImage.sprite = ClassImages[useful2.ItemClassNum];
			gameObject3.GetComponent<ItemPrefab>().ItemImage.sprite = useful2.GetSprite;
			gameObject3.GetComponent<ItemPrefab>().BarImage.sprite = BarImages[useful2.ItemClassNum];
			gameObject3.GetComponent<ItemPrefab>().index = ItemNum;
			gameObject3.GetComponent<ItemPrefab>().itemkey = useful2.itemkey;
			gameObject3.GetComponent<SimpleTooltip>().TooltipString = useful2.ToolTip();
			if (useful2 is Item_Scroll)
			{
				gameObject3.GetComponent<ItemPrefab>().ItemImage.sprite = ScrollSpritesList[num2];
				num2++;
			}
			if (!SaveManager.NowData.unlockList.UnlockItems.Contains(useful2.itemkey) && !SaveManager.savemanager._DebugMode)
			{
				if (SaveManager.NowData.unlockList.FoundConsumable.Contains(useful2.itemkey) && !useful2.GetLock)
				{
					continue;
				}
				gameObject3.GetComponent<ItemPrefab>().ItemImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
				gameObject3.GetComponent<CanvasGroup>().alpha = 0.7f;
				gameObject3.GetComponent<ItemPrefab>().ClassImage.GetComponent<Image>().enabled = false;
				gameObject3.GetComponent<ItemPrefab>().BarImage.gameObject.SetActive(value: false);
				gameObject3.GetComponent<ItemPrefab>().ItemName.fontStyle = FontStyles.Normal;
				gameObject3.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections.Unknown;
				gameObject3.GetComponent<ItemPrefab>().ItemName2.fontStyle = FontStyle.Normal;
				gameObject3.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections.Unknown;
				if (useful2.GetLock)
				{
					gameObject3.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject3.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject3.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
			}
			ItemPrefabList.Add(gameObject3);
			UsefulPrefabList.Add(gameObject3);
			ItemNum++;
		}
		UPageIndex = UsefulList.Count / PageCount;
		if (UsefulList.Count % PageCount == 0)
		{
			UPageIndex--;
		}
		for (int num3 = 0; num3 <= UPageIndex; num3++)
		{
			GameObject g3 = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			g3.GetComponent<PageNum>().Index = num3;
			g3.GetComponent<PageNum>().MyButton.onClick.AddListener(delegate
			{
				InitUsefulPage(g3.GetComponent<PageNum>().Index);
			});
			g3.GetComponent<PageNum>().Init();
			g3.GetComponent<PageNum>().Main = this;
			UPageNumList.Add(g3.GetComponent<PageNum>());
		}
		foreach (PageNum uPageNum in UPageNumList)
		{
			uPageNum.gameObject.SetActive(value: false);
			AllPageList.Add(uPageNum);
		}
		foreach (ItemBase swimDLC in SwimDLCList)
		{
			GameObject gameObject4 = Object.Instantiate(ItemPrefab, SwimDLCAlign.transform);
			gameObject4.GetComponent<ItemPrefab>().ItemName.text = swimDLC.GetName;
			gameObject4.GetComponent<ItemPrefab>().ItemName2.text = swimDLC.GetName;
			gameObject4.GetComponent<ItemPrefab>().ClassImage.sprite = ClassImages[swimDLC.ItemClassNum];
			gameObject4.GetComponent<ItemPrefab>().ItemImage.sprite = swimDLC.GetSprite;
			gameObject4.GetComponent<ItemPrefab>().BarImage.sprite = BarImages[swimDLC.ItemClassNum];
			gameObject4.GetComponent<ItemPrefab>().index = ItemNum;
			gameObject4.GetComponent<ItemPrefab>().itemkey = swimDLC.itemkey;
			gameObject4.GetComponent<SimpleTooltip>().enabled = true;
			gameObject4.GetComponent<SimpleTooltip>().TooltipString = swimDLC.ToolTip();
			if (!SaveManager.savemanager._DebugMode)
			{
				if (new GDEItem_EquipData(swimDLC.itemkey).SpecialUnlock && !SaveManager.NowData.unlockList.UnlockItems.Contains(swimDLC.itemkey))
				{
					gameObject4.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject4.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject4.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
				else if (!SaveManager.NowData.unlockList.FoundEquip.Contains(swimDLC.itemkey) && !SaveManager.NowData.unlockList.FoundPassive.Contains(swimDLC.itemkey) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(swimDLC.itemkey))
				{
					gameObject4.GetComponent<ItemPrefab>().ItemImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
					gameObject4.GetComponent<CanvasGroup>().alpha = 0.7f;
					gameObject4.GetComponent<ItemPrefab>().ClassImage.GetComponent<Image>().enabled = false;
					gameObject4.GetComponent<ItemPrefab>().BarImage.gameObject.SetActive(value: false);
					gameObject4.GetComponent<ItemPrefab>().ItemName.fontStyle = FontStyles.Normal;
					gameObject4.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections.Unknown;
					gameObject4.GetComponent<ItemPrefab>().ItemName2.fontStyle = FontStyle.Normal;
					gameObject4.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections.Unknown;
				}
				if (!CharacterSkinData.SteamDLCCheck(2780000u))
				{
					gameObject4.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject4.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject4.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
			}
			ItemPrefabList.Add(gameObject4);
			SwimDLCPrefabList.Add(gameObject4);
			ItemNum++;
		}
		SwimDLCPageIndex = SwimDLCList.Count / PageCount;
		if (SwimDLCList.Count % PageCount == 0)
		{
			SwimDLCPageIndex--;
		}
		for (int num4 = 0; num4 <= SwimDLCPageIndex; num4++)
		{
			GameObject g4 = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			g4.GetComponent<PageNum>().Index = num4;
			g4.GetComponent<PageNum>().MyButton.onClick.AddListener(delegate
			{
				InitSwimDLCPage(g4.GetComponent<PageNum>().Index);
			});
			g4.GetComponent<PageNum>().Init();
			g4.GetComponent<PageNum>().Main = this;
			SwimDLCPageNumList.Add(g4.GetComponent<PageNum>());
		}
		foreach (PageNum swimDLCPageNum in SwimDLCPageNumList)
		{
			AllPageList.Add(swimDLCPageNum);
		}
		foreach (ItemBase casinoDLC in CasinoDLCList)
		{
			GameObject gameObject5 = Object.Instantiate(ItemPrefab, CasinoDLCAlign.transform);
			gameObject5.GetComponent<ItemPrefab>().ItemName.text = casinoDLC.GetName;
			gameObject5.GetComponent<ItemPrefab>().ItemName2.text = casinoDLC.GetName;
			gameObject5.GetComponent<ItemPrefab>().ClassImage.sprite = ClassImages[casinoDLC.ItemClassNum];
			gameObject5.GetComponent<ItemPrefab>().ItemImage.sprite = casinoDLC.GetSprite;
			gameObject5.GetComponent<ItemPrefab>().BarImage.sprite = BarImages[casinoDLC.ItemClassNum];
			gameObject5.GetComponent<ItemPrefab>().index = ItemNum;
			gameObject5.GetComponent<ItemPrefab>().itemkey = casinoDLC.itemkey;
			gameObject5.GetComponent<SimpleTooltip>().enabled = true;
			gameObject5.GetComponent<SimpleTooltip>().TooltipString = casinoDLC.ToolTip();
			if (!SaveManager.savemanager._DebugMode)
			{
				if (new GDEItem_EquipData(casinoDLC.itemkey).SpecialUnlock && !SaveManager.NowData.unlockList.UnlockItems.Contains(casinoDLC.itemkey))
				{
					gameObject5.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject5.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject5.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
				else if (!SaveManager.NowData.unlockList.FoundEquip.Contains(casinoDLC.itemkey) && !SaveManager.NowData.unlockList.FoundPassive.Contains(casinoDLC.itemkey) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(casinoDLC.itemkey))
				{
					gameObject5.GetComponent<ItemPrefab>().ItemImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
					gameObject5.GetComponent<CanvasGroup>().alpha = 0.7f;
					gameObject5.GetComponent<ItemPrefab>().ClassImage.GetComponent<Image>().enabled = false;
					gameObject5.GetComponent<ItemPrefab>().BarImage.gameObject.SetActive(value: false);
					gameObject5.GetComponent<ItemPrefab>().ItemName.fontStyle = FontStyles.Normal;
					gameObject5.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections.Unknown;
					gameObject5.GetComponent<ItemPrefab>().ItemName2.fontStyle = FontStyle.Normal;
					gameObject5.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections.Unknown;
				}
				if (!CharacterSkinData.SteamDLCCheck(3193720u))
				{
					gameObject5.GetComponent<ItemPrefab>().Lock.SetActive(value: true);
					gameObject5.GetComponent<ItemPrefab>().ItemName.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
					gameObject5.GetComponent<ItemPrefab>().ItemName2.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
				}
			}
			ItemPrefabList.Add(gameObject5);
			CasinoDLCPrefabList.Add(gameObject5);
			ItemNum++;
		}
		CasinoDLCPageIndex = CasinoDLCList.Count / PageCount;
		if (CasinoDLCList.Count % PageCount == 0)
		{
			CasinoDLCPageIndex--;
		}
		for (int num5 = 0; num5 <= CasinoDLCPageIndex; num5++)
		{
			GameObject g5 = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			g5.GetComponent<PageNum>().Index = num5;
			g5.GetComponent<PageNum>().MyButton.onClick.AddListener(delegate
			{
				InitCasinoDLCPage(g5.GetComponent<PageNum>().Index);
			});
			g5.GetComponent<PageNum>().Init();
			g5.GetComponent<PageNum>().Main = this;
			CasinoDLCPageNumList.Add(g5.GetComponent<PageNum>());
		}
		foreach (PageNum casinoDLCPageNum in CasinoDLCPageNumList)
		{
			AllPageList.Add(casinoDLCPageNum);
		}
		RightBtn.transform.SetParent(ButtonAlign.transform);
		PadLayout padLayout = new PadLayout();
		padLayout.Index = GamepadManager.LayoutMax;
		padLayout.LayoutType = typeof(ItemCollection);
		padLayout.TargetType = typeof(Image);
		padLayout.ColumnNum = 1;
		padLayout.CanChangeLayout = false;
		padLayout.OnlyMoveVertical = true;
		foreach (RectTransform category in Categories)
		{
			padLayout.Targets.Add(category);
		}
		Vector2 size = new Vector2(60f, 60f);
		padLayout.Size = size;
		Layouts.Add("CategoryLayout", padLayout);
		GamepadManager.Add(padLayout);
		PadLayout padLayout2 = new PadLayout();
		padLayout2.Index = GamepadManager.LayoutMax;
		padLayout2.LayoutType = typeof(ItemCollection);
		padLayout2.TargetType = typeof(ItemPrefab);
		padLayout2.ColumnNum = 4;
		padLayout2.CanChangeLayout = false;
		padLayout2.PageChangeNum = 29;
		size = new Vector2(ItemPrefab.GetComponent<RectTransform>().sizeDelta.x, ItemPrefab.GetComponent<RectTransform>().sizeDelta.y);
		padLayout2.Size = size;
		Layouts.Add("ItemLayout", padLayout2);
		GamepadManager.Add(padLayout2);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(padLayout);
		ChangeCategory(EAlign, EPageNumList);
		for (int num6 = 0; num6 < EPageNumList.Count; num6++)
		{
			EPageNumList[num6].Line.SetActive(value: false);
			EPageNumList[num6].transform.localScale = new Vector3(1f, 1f, 1f);
			EPageNumList[num6].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Normal;
		}
		EPageNumList[0].Line.SetActive(value: true);
		EPageNumList[0].transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		EPageNumList[0].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
		base.gameObject.SetActive(value: false);
	}

	private void ChangeCategory(GameObject align, List<PageNum> pNum)
	{
		foreach (GameObject item in Align)
		{
			item.SetActive(value: false);
		}
		foreach (PageNum allPage in AllPageList)
		{
			allPage.gameObject.SetActive(value: false);
		}
		align.SetActive(value: true);
		foreach (PageNum item2 in pNum)
		{
			item2.gameObject.SetActive(value: true);
		}
		Layouts["ItemLayout"].Targets.Clear();
		for (int i = 0; i < align.transform.childCount; i++)
		{
			Layouts["ItemLayout"].Targets.Add(align.transform.GetChild(i).GetComponent<RectTransform>());
			if (i < PageCount)
			{
				align.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				align.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(Layouts["ItemLayout"]);
	}

	public void InitEquipPage(int n)
	{
		if (n == NowPageNum)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		for (int i = 0; i < EAlign.transform.childCount; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				EAlign.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				EAlign.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		foreach (PageNum ePageNum in EPageNumList)
		{
			ePageNum.NonClick();
		}
		EPageNumList[n].Click();
	}

	public void InitPassivePage(int n)
	{
		if (n == NowPageNum)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		for (int i = 0; i < PAlign.transform.childCount; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				PAlign.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				PAlign.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		foreach (PageNum pPageNum in PPageNumList)
		{
			pPageNum.NonClick();
		}
		PPageNumList[n].Click();
	}

	public void ChangeToCategoryLayout()
	{
		int targetIndex = 0;
		for (int i = 0; i < CategoryTransformList.Count; i++)
		{
			if (CategoryTransformList[i].gameObject.activeSelf)
			{
				targetIndex = i;
				break;
			}
		}
		GamepadManager.SetTargetIndex(targetIndex);
		GamepadManager.ChangeLayout(Layouts["CategoryLayout"], IndexChange: true);
	}

	public void InitUsefulPage(int n)
	{
		if (n == NowPageNum)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		for (int i = 0; i < UAlign.transform.childCount; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				UAlign.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				UAlign.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		foreach (PageNum uPageNum in UPageNumList)
		{
			uPageNum.NonClick();
		}
		UPageNumList[n].Click();
	}

	public void InitSwimDLCPage(int n)
	{
		if (n == NowPageNum)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		for (int i = 0; i < SwimDLCAlign.transform.childCount; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				SwimDLCAlign.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				SwimDLCAlign.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		foreach (PageNum swimDLCPageNum in SwimDLCPageNumList)
		{
			swimDLCPageNum.NonClick();
		}
		SwimDLCPageNumList[n].Click();
	}

	public void InitCasinoDLCPage(int n)
	{
		if (n == NowPageNum)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		for (int i = 0; i < CasinoDLCAlign.transform.childCount; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				CasinoDLCAlign.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				CasinoDLCAlign.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		foreach (PageNum casinoDLCPageNum in CasinoDLCPageNumList)
		{
			casinoDLCPageNum.NonClick();
		}
		CasinoDLCPageNumList[n].Click();
	}

	public void LeftFlipBtnMouseOver()
	{
		PageFlipBtn[0].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void LeftFlipBtnMouseExit()
	{
		PageFlipBtn[0].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void RightFlipBtnMouseOver()
	{
		PageFlipBtn[1].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void RightFlipBtnMouseExit()
	{
		PageFlipBtn[1].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void EquipMouseOver()
	{
		if (category != Category.Equip && NowAlignIndex != 0)
		{
			EquipBG.SetActive(value: false);
			EquipImage.GetComponent<CanvasGroup>().alpha = 1f;
			EquipText.fontSize = 18f;
			EquipText.fontStyle = FontStyles.Normal;
			EquipText.color = Color.white;
		}
	}

	public void EquipMouseExit()
	{
		if (category != Category.Equip && NowAlignIndex != 0)
		{
			EquipBG.SetActive(value: false);
			EquipImage.GetComponent<CanvasGroup>().alpha = 0.3f;
			EquipText.fontSize = 18f;
			EquipText.fontStyle = FontStyles.Normal;
			EquipText.color = Color.gray;
		}
	}

	public void EquipMouseClick()
	{
		NowAlignIndex = 0;
		category = Category.Equip;
		MasterAudio.PlaySound("SE_ClickButton");
		EquipBG.SetActive(value: true);
		EquipImage.GetComponent<CanvasGroup>().alpha = 1f;
		EquipText.fontSize = 23f;
		EquipText.fontStyle = FontStyles.Bold;
		EquipText.color = Color.white;
		ChangeCategory(EAlign, EPageNumList);
		PNum = 0;
		NowPageNum = 0;
		for (int i = 0; i < EPageNumList.Count; i++)
		{
			EPageNumList[i].Line.SetActive(value: false);
			EPageNumList[i].transform.localScale = new Vector3(1f, 1f, 1f);
			EPageNumList[i].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Normal;
		}
		EPageNumList[0].Line.SetActive(value: true);
		EPageNumList[0].transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		EPageNumList[0].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
		CategorySelectEffect.transform.DOMoveY(EquipBG.transform.position.y, 0.1f);
		PassiveMouseExit();
		UsefulMouseExit();
		SwimDLCMouseExit();
		CasinoDLCMouseExit();
	}

	public void PassiveMouseOver()
	{
		if (category != Category.Passive && NowAlignIndex != 1)
		{
			PassiveBG.SetActive(value: false);
			PassiveImage.GetComponent<CanvasGroup>().alpha = 1f;
			PassiveText.fontSize = 18f;
			PassiveText.fontStyle = FontStyles.Normal;
			PassiveText.color = Color.white;
		}
	}

	public void PassiveMouseExit()
	{
		if (category != Category.Passive && NowAlignIndex != 1)
		{
			PassiveBG.SetActive(value: false);
			PassiveImage.GetComponent<CanvasGroup>().alpha = 0.3f;
			PassiveText.fontSize = 18f;
			PassiveText.fontStyle = FontStyles.Normal;
			PassiveText.color = Color.gray;
		}
	}

	public void PassiveMouseClick()
	{
		NowAlignIndex = 1;
		category = Category.Passive;
		MasterAudio.PlaySound("SE_ClickButton");
		PassiveBG.SetActive(value: true);
		PassiveImage.GetComponent<CanvasGroup>().alpha = 1f;
		PassiveText.fontSize = 23f;
		PassiveText.fontStyle = FontStyles.Bold;
		PassiveText.color = Color.white;
		ChangeCategory(PAlign, PPageNumList);
		PNum = 0;
		NowPageNum = 0;
		for (int i = 0; i < PPageNumList.Count; i++)
		{
			PPageNumList[i].Line.SetActive(value: false);
			PPageNumList[i].transform.localScale = new Vector3(1f, 1f, 1f);
			PPageNumList[i].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Normal;
		}
		PPageNumList[0].Line.SetActive(value: true);
		PPageNumList[0].transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		PPageNumList[0].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
		CategorySelectEffect.transform.DOMoveY(PassiveBG.transform.position.y, 0.1f);
		EquipMouseExit();
		UsefulMouseExit();
		SwimDLCMouseExit();
		CasinoDLCMouseExit();
	}

	public void UsefulMouseOver()
	{
		if (category != Category.Useful && NowAlignIndex != 2)
		{
			UsefulBG.SetActive(value: false);
			UsefulImage.GetComponent<CanvasGroup>().alpha = 1f;
			UsefulText.fontSize = 18f;
			UsefulText.fontStyle = FontStyles.Normal;
			UsefulText.color = Color.white;
		}
	}

	public void UsefulMouseExit()
	{
		if (category != Category.Useful && NowAlignIndex != 2)
		{
			UsefulBG.SetActive(value: false);
			UsefulImage.GetComponent<CanvasGroup>().alpha = 0.3f;
			UsefulText.fontSize = 18f;
			UsefulText.fontStyle = FontStyles.Normal;
			UsefulText.color = Color.gray;
		}
	}

	public void UsefulMouseClick()
	{
		NowAlignIndex = 2;
		category = Category.Useful;
		PNum = 0;
		NowPageNum = 0;
		MasterAudio.PlaySound("SE_ClickButton");
		UsefulBG.SetActive(value: true);
		UsefulImage.GetComponent<CanvasGroup>().alpha = 1f;
		UsefulText.fontSize = 23f;
		UsefulText.fontStyle = FontStyles.Bold;
		UsefulText.color = Color.white;
		ChangeCategory(UAlign, UPageNumList);
		for (int i = 0; i < UPageNumList.Count; i++)
		{
			UPageNumList[i].Line.SetActive(value: false);
			UPageNumList[i].transform.localScale = new Vector3(1f, 1f, 1f);
			UPageNumList[i].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Normal;
		}
		UPageNumList[0].Line.SetActive(value: true);
		UPageNumList[0].transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		UPageNumList[0].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
		CategorySelectEffect.transform.DOMoveY(UsefulBG.transform.position.y, 0.1f);
		EquipMouseExit();
		PassiveMouseExit();
		SwimDLCMouseExit();
		CasinoDLCMouseExit();
	}

	public void SwimDLCMouseOver()
	{
		if (category != Category.SwimDLC && NowAlignIndex != 3)
		{
			SwimDLCBG.SetActive(value: false);
			SwimDLCImage.GetComponent<CanvasGroup>().alpha = 1f;
			SwimDLCText.fontSize = 18f;
			SwimDLCText.fontStyle = FontStyles.Normal;
			SwimDLCText.color = Color.white;
		}
	}

	public void SwimDLCMouseExit()
	{
		if (category != Category.SwimDLC && NowAlignIndex != 3)
		{
			SwimDLCBG.SetActive(value: false);
			SwimDLCImage.GetComponent<CanvasGroup>().alpha = 0.3f;
			SwimDLCText.fontSize = 18f;
			SwimDLCText.fontStyle = FontStyles.Normal;
			SwimDLCText.color = Color.gray;
		}
	}

	public void SwimDLCMouseClick()
	{
		NowAlignIndex = 3;
		category = Category.SwimDLC;
		PNum = 0;
		NowPageNum = 0;
		MasterAudio.PlaySound("SE_ClickButton");
		SwimDLCBG.SetActive(value: true);
		SwimDLCImage.GetComponent<CanvasGroup>().alpha = 1f;
		SwimDLCText.fontSize = 23f;
		SwimDLCText.fontStyle = FontStyles.Bold;
		SwimDLCText.color = Color.white;
		ChangeCategory(SwimDLCAlign, SwimDLCPageNumList);
		for (int i = 0; i < SwimDLCPageNumList.Count; i++)
		{
			SwimDLCPageNumList[i].Line.SetActive(value: false);
			SwimDLCPageNumList[i].transform.localScale = new Vector3(1f, 1f, 1f);
			SwimDLCPageNumList[i].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Normal;
		}
		SwimDLCPageNumList[0].Line.SetActive(value: true);
		SwimDLCPageNumList[0].transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		SwimDLCPageNumList[0].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
		CategorySelectEffect.transform.DOMoveY(SwimDLCBG.transform.position.y, 0.1f);
		EquipMouseExit();
		PassiveMouseExit();
		UsefulMouseExit();
		CasinoDLCMouseExit();
	}

	public void CasinoDLCMouseOver()
	{
		if (category != Category.CasinoDLC && NowAlignIndex != 4)
		{
			CasinoDLCBG.SetActive(value: false);
			CasinoDLCImage.GetComponent<CanvasGroup>().alpha = 1f;
			CasinoDLCText.fontSize = 18f;
			CasinoDLCText.fontStyle = FontStyles.Normal;
			CasinoDLCText.color = Color.white;
		}
	}

	public void CasinoDLCMouseExit()
	{
		if (category != Category.CasinoDLC && NowAlignIndex != 4)
		{
			CasinoDLCBG.SetActive(value: false);
			CasinoDLCImage.GetComponent<CanvasGroup>().alpha = 0.3f;
			CasinoDLCText.fontSize = 18f;
			CasinoDLCText.fontStyle = FontStyles.Normal;
			CasinoDLCText.color = Color.gray;
		}
	}

	public void CasinoDLCMouseClick()
	{
		NowAlignIndex = 4;
		category = Category.CasinoDLC;
		PNum = 0;
		NowPageNum = 0;
		MasterAudio.PlaySound("SE_ClickButton");
		CasinoDLCBG.SetActive(value: true);
		CasinoDLCImage.GetComponent<CanvasGroup>().alpha = 1f;
		CasinoDLCText.fontSize = 23f;
		CasinoDLCText.fontStyle = FontStyles.Bold;
		CasinoDLCText.color = Color.white;
		ChangeCategory(CasinoDLCAlign, CasinoDLCPageNumList);
		for (int i = 0; i < CasinoDLCPageNumList.Count; i++)
		{
			CasinoDLCPageNumList[i].Line.SetActive(value: false);
			CasinoDLCPageNumList[i].transform.localScale = new Vector3(1f, 1f, 1f);
			CasinoDLCPageNumList[i].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Normal;
		}
		CasinoDLCPageNumList[0].Line.SetActive(value: true);
		CasinoDLCPageNumList[0].transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		CasinoDLCPageNumList[0].GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
		CategorySelectEffect.transform.DOMoveY(CasinoDLCBG.transform.position.y, 0.1f);
		EquipMouseExit();
		PassiveMouseExit();
		UsefulMouseExit();
		SwimDLCMouseExit();
	}

	public void LeftFlipBtn()
	{
		switch (category)
		{
		case Category.Equip:
			PNum--;
			if (PNum < 0)
			{
				PNum = 0;
			}
			else
			{
				InitEquipPage(PNum);
			}
			break;
		case Category.Passive:
			PNum--;
			if (PNum < 0)
			{
				PNum = 0;
			}
			else
			{
				InitPassivePage(PNum);
			}
			break;
		case Category.Useful:
			PNum--;
			if (PNum < 0)
			{
				PNum = 0;
			}
			else
			{
				InitUsefulPage(PNum);
			}
			break;
		case Category.SwimDLC:
			PNum--;
			if (PNum < 0)
			{
				PNum = 0;
			}
			else
			{
				InitSwimDLCPage(PNum);
			}
			break;
		case Category.CasinoDLC:
			PNum--;
			if (PNum < 0)
			{
				PNum = 0;
			}
			else
			{
				InitCasinoDLCPage(PNum);
			}
			break;
		}
	}

	public void RightFlipBtn()
	{
		switch (category)
		{
		case Category.Equip:
			PNum++;
			if (PNum > EPageIndex)
			{
				PNum = EPageIndex;
			}
			else
			{
				InitEquipPage(PNum);
			}
			break;
		case Category.Passive:
			PNum++;
			if (PNum > PPageIndex)
			{
				PNum = PPageIndex;
			}
			else
			{
				InitPassivePage(PNum);
			}
			break;
		case Category.Useful:
			PNum++;
			if (PNum > UPageIndex)
			{
				PNum = UPageIndex;
			}
			else
			{
				InitUsefulPage(PNum);
			}
			break;
		case Category.SwimDLC:
			PNum++;
			if (PNum > SwimDLCPageIndex)
			{
				PNum = SwimDLCPageIndex;
			}
			else
			{
				InitSwimDLCPage(PNum);
			}
			break;
		case Category.CasinoDLC:
			PNum++;
			if (PNum > CasinoDLCPageIndex)
			{
				PNum = CasinoDLCPageIndex;
			}
			else
			{
				InitCasinoDLCPage(PNum);
			}
			break;
		}
	}
}

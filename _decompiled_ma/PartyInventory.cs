using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class PartyInventory : MonoBehaviour
{
	public delegate void ItemDel(ItemBase item);

	public static InventoryManager InvenM;

	public static PartyInventory Ins;

	public Text GoldText;

	public Animator GoldAni;

	public Text SoulText;

	public Animator SoulAni;

	public Text TimeText;

	public Animator TimeAni;

	public Text BattlePotionText;

	public Image BattlePotionImage;

	public ActiveInventory ActiveInven;

	public GameObject ItemAdView;

	public GameObject PassiveSlot;

	public Transform Align;

	public List<ArkItemView> Arkitems = new List<ArkItemView>();

	public GameObject ExpertIcon;

	public GameObject CampAnvilPlusIcon;

	public GameObject ArkPassivePlusIcon;

	public GameObject HopeLevel1;

	public GameObject HopeLevel2;

	public GameObject HopeLevel3;

	public GameObject CrimsonIcon;

	public GameObject SpruleIcon;

	public GameObject BMistIcon;

	public SimpleTooltip SpruleTooltip;

	public List<Sprite> BattlePotionSprites;

	public GameObject ActiveChargeLine;

	public Transform ActiveChargeAlign;

	public GameObject ActiveChargeImage;

	public CanvasGroup ActiveGroup;

	public ItemShinyReflactNum RefNum;

	public List<GameObject> ActiveCharges = new List<GameObject>();

	public ItemDel ItemSelectDel;

	[HideInInspector]
	public bool PadOn;

	private int PadIndex;

	[HideInInspector]
	public bool PadDelay2;

	[HideInInspector]
	public PadBox _PadBox;

	public PadLayout InvenLayout;

	public PadLayout PassiveLayout;

	[HideInInspector]
	public bool PassiveLayoutUpdate;

	private static GDEItem_MiscData moru;

	private static GDEItem_MiscData Artifactplus;

	private static string MoruName;

	private static string ArtifactName;

	public float GetRefNum => RefNum.Num;

	public bool IsEmpty
	{
		get
		{
			bool result = false;
			for (int i = 0; i < InvenM.InventoryItems.Count; i++)
			{
				if (InvenM.InventoryItems[i] == null)
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public static void Init()
	{
		int num = PlayData.MaxInventory + PlayData.TSavedata.MaxinventoryNumPlus;
		while (PlayData.TSavedata.Inventory.Count != num)
		{
			if (PlayData.TSavedata.Inventory.Count < num)
			{
				PlayData.TSavedata.Inventory.Add(null);
			}
		}
		if (PlayData.TSavedata.ActiveInventory.Count == 0)
		{
			PlayData.TSavedata.ActiveInventory.Add(null);
		}
	}

	private void Awake()
	{
		if (Ins == null)
		{
			InvenM = GetComponent<InventoryManager>();
			Ins = this;
			UpdateInvenUI();
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
		moru = new GDEItem_MiscData(GDEItemKeys.Item_Misc_BlackironMoru);
		Artifactplus = new GDEItem_MiscData(GDEItemKeys.Item_Misc_ArtifactPlusInven);
		if (string.IsNullOrEmpty(MoruName))
		{
			MoruName = ItemNameTooltip(moru.name) + "\n" + moru.Description;
		}
		if (string.IsNullOrEmpty(ArtifactName))
		{
			ArtifactName = ItemNameTooltip(Artifactplus.name) + "\n" + Artifactplus.Description;
		}
	}

	private void Update()
	{
		GoldText.text = PlayData.Gold.ToString();
		SoulText.text = PlayData.Soul.ToString();
		TimeText.text = SaveManager.NowData.TimeMoney.ToString();
		if (PlayData.TSavedata.Passive_Itembase.Count > Arkitems.Count)
		{
			ArkItemView component = Object.Instantiate(PassiveSlot, Align).GetComponent<ArkItemView>();
			Arkitems.Add(component);
		}
		for (int i = 0; i < Arkitems.Count; i++)
		{
			if (PlayData.TSavedata.Passive_Itembase.Count > i && PlayData.TSavedata.Passive_Itembase[i] != null)
			{
				Arkitems[i].gameObject.SetActive(value: true);
				Arkitems[i].Init(PlayData.TSavedata.Passive_Itembase[i] as Item_Passive);
			}
			else
			{
				Arkitems[i].gameObject.SetActive(value: false);
			}
		}
		if (PassiveLayoutUpdate)
		{
			PassiveLayoutUpdate = false;
			List<RectTransform> list = new List<RectTransform>();
			if (InvenLayout == null)
			{
				PadLayoutSetting();
			}
			if (PassiveLayout == null)
			{
				PassiveLayout = new PadLayout();
				PassiveLayout.Index = 0;
				PassiveLayout.TargetType = typeof(ArkItemView);
				PassiveLayout.LayoutType = typeof(PartyInventory);
				PassiveLayout.ColumnNum = 7;
				PassiveLayout.ForceTargetFirst = true;
				PassiveLayout.Size = new Vector2(60f, 60f);
			}
			if (HopeLevel1.activeInHierarchy)
			{
				list.Add(HopeLevel1.GetComponent<RectTransform>());
			}
			if (HopeLevel2.activeInHierarchy)
			{
				list.Add(HopeLevel2.GetComponent<RectTransform>());
			}
			if (HopeLevel3.activeInHierarchy)
			{
				list.Add(HopeLevel3.GetComponent<RectTransform>());
			}
			if (SpruleIcon.activeInHierarchy)
			{
				list.Add(SpruleIcon.GetComponent<RectTransform>());
			}
			if (CrimsonIcon.activeInHierarchy)
			{
				list.Add(CrimsonIcon.GetComponent<RectTransform>());
			}
			if (BMistIcon.activeInHierarchy)
			{
				list.Add(BMistIcon.GetComponent<RectTransform>());
			}
			int num = 0;
			for (int j = 0; j < Align.childCount; j++)
			{
				if (Align.GetChild(j).gameObject.activeSelf)
				{
					num++;
				}
			}
			if (num <= 10)
			{
				Align.GetComponent<GridLayoutGroup>().constraintCount = 5;
			}
			if (num > 10 && num <= 18)
			{
				Align.GetComponent<GridLayoutGroup>().constraintCount = 6;
			}
			if (num > 18 && num <= 28)
			{
				Align.GetComponent<GridLayoutGroup>().constraintCount = 7;
			}
			if (num > 28)
			{
				Align.GetComponent<GridLayoutGroup>().constraintCount = 8;
			}
			foreach (ArkItemView arkitem in Arkitems)
			{
				if (arkitem.gameObject.activeSelf)
				{
					list.Add(arkitem.GetComponent<RectTransform>());
				}
			}
			if (list.Count == 0)
			{
				GamepadManager.Remove(PassiveLayout);
				PassiveLayout = null;
				return;
			}
			PassiveLayout.Targets.Clear();
			PassiveLayout.Targets = list;
			InvenLayout.Index = 1;
			if (GamepadManager.Find(PassiveLayout))
			{
				if (!GamepadManager.Find(PassiveLayout))
				{
					GamepadManager.GetList().Insert(PassiveLayout.Index, PassiveLayout);
				}
				if (!GamepadManager.Find(InvenLayout))
				{
					GamepadManager.Add(InvenLayout);
				}
			}
			else
			{
				GamepadManager.Add(PassiveLayout);
			}
		}
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			ExpertIcon.SetActive(value: true);
		}
		else
		{
			ExpertIcon.SetActive(value: false);
		}
		if (PlayData.TSavedata.CampAnvilPlus)
		{
			CampAnvilPlusIcon.SetActive(value: true);
			CampAnvilPlusIcon.GetComponent<SimpleTooltip>().TooltipString = MoruName;
		}
		else
		{
			CampAnvilPlusIcon.SetActive(value: false);
		}
		if (PlayData.TSavedata.ArkKeyOn)
		{
			ArkPassivePlusIcon.SetActive(value: true);
			ArkPassivePlusIcon.GetComponent<SimpleTooltip>().TooltipString = ArtifactName;
		}
		else
		{
			ArkPassivePlusIcon.SetActive(value: false);
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			SpruleIcon.SetActive(value: true);
		}
		else
		{
			SpruleIcon.SetActive(value: false);
		}
		if (PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage_Crimson)
		{
			CrimsonIcon.SetActive(value: true);
		}
		else
		{
			CrimsonIcon.SetActive(value: false);
		}
		if (PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.Level != 0)
		{
			BMistIcon.SetActive(value: true);
			int level = PlayData.TSavedata.bMist.Level;
			Sprite sprite = ((level == 3 && PlayData.TSavedata.bMist.Level3_Option == 0) ? AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/BloodyMist/3_Pain.png", AddressableLoadManager.ManageType.Stage) : ((level != 4 || PlayData.TSavedata.bMist.Level3_Option != 0) ? AddressableLoadManager.LoadAsyncCompletion<Sprite>(new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_BloodyMist).Sprites_Path[level - 1], AddressableLoadManager.ManageType.Stage) : AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/BloodyMist/4_Pain.png", AddressableLoadManager.ManageType.Stage)));
			BMistIcon.transform.GetChild(0).GetComponent<Image>().sprite = sprite;
			List<string> list2 = new List<string>();
			string text = string.Format("<b>" + ScriptLocalization.System_Mode.BloodyMist + " " + level + "</b>\n" + ScriptLocalization.UI_Tooltip_BMist.ArkPlusUseNum + "\n", level);
			list2.Add(BloodyMist.LV1_Penalty);
			list2.Add(ScriptLocalization.UI_Tooltip_BMist.OverlapSkillLimit + "\n" + BloodyMist.LV2_Penalty);
			list2.Add(BloodyMist.LV3_Penalty);
			list2.Add(BloodyMist.LV4_Penalty);
			for (int k = 0; k < level; k++)
			{
				text = text + list2[k] + "\n";
			}
			BMistIcon.GetComponent<SimpleTooltip>().TooltipString = text;
		}
		else
		{
			BMistIcon.SetActive(value: false);
		}
		if (PlayData.TSavedata.HopeModeLevel == 1)
		{
			HopeLevel1.SetActive(value: true);
			HopeLevel2.SetActive(value: false);
			HopeLevel3.SetActive(value: false);
		}
		else if (PlayData.TSavedata.HopeModeLevel == 2)
		{
			HopeLevel2.SetActive(value: true);
			HopeLevel1.SetActive(value: false);
			HopeLevel3.SetActive(value: false);
		}
		else if (PlayData.TSavedata.HopeModeLevel >= 3)
		{
			HopeLevel3.SetActive(value: true);
			HopeLevel1.SetActive(value: false);
			HopeLevel2.SetActive(value: false);
		}
		else
		{
			HopeLevel1.SetActive(value: false);
			HopeLevel2.SetActive(value: false);
			HopeLevel3.SetActive(value: false);
		}
		if (BattleSystem.instance == null || SaveManager.Difficalty == 0)
		{
			BattlePotionText.gameObject.SetActive(value: false);
			BattlePotionImage.gameObject.SetActive(value: false);
			return;
		}
		BattlePotionText.gameObject.SetActive(value: true);
		BattlePotionImage.gameObject.SetActive(value: true);
		if (BattleSystem.instance.AllyTeam == null)
		{
			return;
		}
		int maxPotionNum = BattleSystem.instance.AllyTeam.MaxPotionNum;
		int num2 = BattleSystem.instance.AllyTeam.MaxPotionNum - BattleSystem.instance.AllyTeam.UsedPotionNum;
		if (num2 < 0)
		{
			num2 = 0;
		}
		BattlePotionText.text = num2.ToString();
		int index = maxPotionNum;
		if (maxPotionNum <= 0)
		{
			index = 0;
		}
		else if (maxPotionNum == 1)
		{
			index = ((num2 == 1) ? 3 : 0);
		}
		else if (maxPotionNum == 2)
		{
			if (num2 == 2)
			{
				index = 3;
			}
			if (num2 == 1)
			{
				index = 1;
			}
			if (num2 == 0)
			{
				index = 0;
			}
		}
		else if (maxPotionNum >= 3)
		{
			if (num2 == maxPotionNum)
			{
				index = 3;
			}
			if (num2 < maxPotionNum && num2 > maxPotionNum / 3)
			{
				index = 2;
			}
			if (num2 >= 1 && num2 <= maxPotionNum / 3)
			{
				index = 1;
			}
			if (num2 == 0)
			{
				index = 0;
			}
		}
		BattlePotionImage.sprite = BattlePotionSprites[index];
	}

	private string ItemNameTooltip(string s)
	{
		return "<color=#F9D62FFF><size=28><b>" + s + "</b></size></color>";
	}

	private PadBox InstantiateBox()
	{
		PadBox result = GamepadManager.InstantiateBox(InvenM.Align.transform.GetChild(0), new Vector2(80f, 80f));
		InvenM.Align.transform.GetChild(0).GetComponent<ItemSlot>().OnPointerEnter();
		PadIndex = 0;
		return result;
	}

	public void Clear()
	{
		PadOn = false;
		ToolTipWindow.ToolTipDestroy();
		Object.Destroy(_PadBox.gameObject);
	}

	public void UpdateInvenUI()
	{
		if (InvenM.Align.transform.childCount == 0)
		{
			Init();
		}
		InvenM.SlotClear();
		InvenM.CreateInven(PlayData.TSavedata.Inventory);
		ActiveInven.SlotClear();
		ActiveInven.CreateInven(PlayData.TSavedata.ActiveInventory, IsUsePlusIcon: false, IsActiveSlot: true);
		ActiveInven.ActiveChargeImageOff();
	}

	public void PadLayoutSetting()
	{
		if (InvenLayout != null && InvenLayout.Targets[0] != null)
		{
			return;
		}
		InvenLayout = new PadLayout();
		InvenLayout.ColumnNum = 9;
		InvenLayout.Index = 0;
		InvenLayout.Size = new Vector2(80f, 80f);
		for (int i = 0; i < InvenM.Align.transform.childCount; i++)
		{
			InvenLayout.Targets.Add(InvenM.Align.transform.GetChild(i).GetComponent<RectTransform>());
		}
		InvenLayout.TargetType = typeof(ItemSlot);
		InvenLayout.LayoutType = typeof(PartyInventory);
		GamepadManager.Add(InvenLayout);
		for (int j = 0; j < PlayData.TSavedata.Passive_Itembase.Count; j++)
		{
			if (PlayData.TSavedata.Passive_Itembase[j] != null)
			{
				PassiveLayoutUpdate = true;
				break;
			}
		}
		if (HopeLevel1.activeInHierarchy || HopeLevel2.activeInHierarchy || HopeLevel3.activeInHierarchy)
		{
			PassiveLayoutUpdate = true;
		}
		if (SpruleIcon.activeInHierarchy)
		{
			PassiveLayoutUpdate = true;
		}
		if (CrimsonIcon.activeInHierarchy)
		{
			PassiveLayoutUpdate = true;
		}
		if (BMistIcon.activeInHierarchy)
		{
			PassiveLayoutUpdate = true;
		}
	}

	private void SetArkPassivePadding()
	{
		int num = 0;
		if (SpruleIcon.activeSelf)
		{
			num++;
		}
		if (CrimsonIcon.activeSelf)
		{
			num++;
		}
		if (BMistIcon.activeSelf)
		{
			num++;
		}
	}
}

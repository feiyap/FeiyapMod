using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeUI : UI
{
	public Transform ItemAlign;

	public RuleItemPrefab ItemPrefab;

	public TextMeshProUGUI MainTitle;

	public TextMeshProUGUI Title;

	public TextMeshProUGUI Desc;

	public Image Icon;

	public InventoryManager RewardInven;

	public Transform StarAlign;

	public GameObject DifficultyStar;

	public RectTransform ChoiceBox;

	public RectTransform SelectEffect;

	public Sprite Choice_BasicSprite;

	public Sprite Choice_BoxSprite;

	public Sprite NormalSprite;

	public Sprite OverSprite;

	public GameObject ClearObj;

	public GameObject RewardTooltipObj;

	public ScrollRect AlignScrollRect;

	public GameObject TooltipKey;

	private List<RuleItemPrefab> ItemList = new List<RuleItemPrefab>();

	public List<List<ItemBase>> Reward = new List<List<ItemBase>>();

	public PadScrollView PSV;

	public ArkCode MainArk;

	private PadLayout RuleLayout;

	private int NowIndex = -1;

	private List<RectTransform> RuleTargets
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (RuleItemPrefab item in ItemList)
			{
				list.Add(item.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	public override void Start()
	{
		base.Start();
		Init();
	}

	private void Update()
	{
		if (GamepadManager.IsPad)
		{
			if (RuleLayout != null)
			{
				RuleLayout.Targets = RuleTargets;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_LB_KEY))
			{
				ShowTooltip();
			}
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (RuleLayout != null)
		{
			GamepadManager.Remove(RuleLayout);
		}
	}

	private void Init()
	{
		MainTitle.text = ScriptLocalization.UI_ChallengeUI.Title + " <sprite name=AzarSolo>";
		TooltipKey.SetActive(GamepadManager.IsPad);
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.SpecialRule, out dataKeys);
		int num = 0;
		RuleItemPrefab ruleItemPrefab = Object.Instantiate(ItemPrefab, ItemAlign);
		ruleItemPrefab.Main = this;
		ruleItemPrefab.index = num;
		num++;
		ruleItemPrefab.Window.SetActive(value: false);
		ruleItemPrefab.Basic.SetActive(value: true);
		ruleItemPrefab.MyBox.color = Misc.HexColor("1A1A1A");
		ruleItemPrefab.MyBox.sprite = null;
		ItemList.Add(ruleItemPrefab);
		for (int i = 0; i < dataKeys.Count; i++)
		{
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(dataKeys[i]);
			if (!gDESpecialRuleData.Except)
			{
				RuleItemPrefab ruleItemPrefab2 = Object.Instantiate(ItemPrefab, ItemAlign);
				ruleItemPrefab2.Main = this;
				ruleItemPrefab2.Init(gDESpecialRuleData);
				ruleItemPrefab2.name = gDESpecialRuleData.Key;
				ruleItemPrefab2.index = num;
				num++;
				ruleItemPrefab2.GetComponent<ScrollEvent>().SR = PSV.Main;
				ruleItemPrefab2.ClearIcon.color = new Color(1f, 1f, 1f, 0.5f);
				if (dataKeys[i] == GDEItemKeys.SpecialRule_Story_AzarSolo)
				{
					ruleItemPrefab2.gameObject.SetActive(value: false);
				}
				ItemList.Add(ruleItemPrefab2);
			}
		}
		if (RuleLayout == null)
		{
			GamepadManager.ListClear();
			RuleLayout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 1,
				TargetType = typeof(RuleItemPrefab),
				LayoutType = typeof(ChallengeUI),
				UseBox = false
			};
			GamepadManager.Add(RuleLayout);
		}
		if (GamepadManager.IsPad)
		{
			Click(0);
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(RuleLayout, IndexChange: true);
		}
		PSV.MainList = ItemList.Cast<object>().ToList();
	}

	public void Over(int index)
	{
		if (NowIndex == index || ItemList[index].Lock)
		{
			return;
		}
		foreach (RuleItemPrefab item in ItemList)
		{
			if (item.index != NowIndex && !item.Lock)
			{
				item.MyIcon.color = new Color(1f, 1f, 1f, 0.3f);
				item.MyBox.sprite = NormalSprite;
			}
		}
		ItemList[index].MyIcon.color = new Color(1f, 1f, 1f, 1f);
		ItemList[index].MyBox.sprite = OverSprite;
	}

	public void Exit(int index)
	{
		ToolTipWindow.ToolTipDestroy();
		if (ItemList[index].Lock)
		{
			return;
		}
		RuleReset();
		foreach (RuleItemPrefab item in ItemList)
		{
			if (!item.Lock && item.index != 0)
			{
				item.MyIcon.color = new Color(1f, 1f, 1f, 0.3f);
				item.MyBox.sprite = NormalSprite;
			}
		}
	}

	public void Click(int index)
	{
		if (NowIndex == index || ItemList[index].Lock)
		{
			return;
		}
		NowIndex = index;
		ToolTipWindow.ToolTipDestroy();
		foreach (RuleItemPrefab item in ItemList)
		{
			if (!item.Lock && item.index != 0)
			{
				item.MyIcon.color = new Color(1f, 1f, 1f, 0.3f);
				item.MyBox.sprite = NormalSprite;
				item.ClearIcon.color = new Color(1f, 1f, 1f, 0.5f);
			}
		}
		OpenItem(index);
		ItemList[index].MyIcon.color = new Color(1f, 1f, 1f, 1f);
		ItemList[index].MyBox.color = new Color(1f, 1f, 1f, 1f);
		ItemList[index].ClearIcon.color = new Color(1f, 1f, 1f, 1f);
		if (index != 0)
		{
			ItemList[index].MyBox.sprite = OverSprite;
			ChoiceBox.GetComponent<Image>().sprite = Choice_BoxSprite;
		}
		else if (index == 0)
		{
			ItemList[index].MyBox.color = Misc.HexColor("1A1A1A");
			ChoiceBox.GetComponent<Image>().sprite = Choice_BasicSprite;
		}
		ChoiceBox.SetParent(ItemList[index].transform);
		ChoiceBox.anchoredPosition = Vector2.zero;
		ChoiceBox.gameObject.SetActive(value: true);
	}

	private void OpenItem(int index)
	{
		if (index != 0)
		{
			Title.text = ItemList[index].Mydata.Name;
			Desc.text = ItemList[index].Mydata.Desc;
			AddressableLoadManager.LoadAsyncAction(ItemList[index].Mydata.Icon_Path, AddressableLoadManager.ManageType.Stage, Icon);
			ClearObj.SetActive(ItemList[index].Clear);
			ChildClear.Clear(StarAlign);
			for (int i = 0; i < ItemList[index].Mydata.Difficulty; i++)
			{
				Object.Instantiate(DifficultyStar, StarAlign).SetActive(value: true);
			}
			RewardInven.CreateInven(Reward[index - 1]);
			List<string> reward = ItemList[index].Mydata.Reward;
			for (int j = 0; j < reward.Count; j++)
			{
				if (reward[j].Contains("S_"))
				{
					RewardInven.transform.GetChild(j).GetComponent<ItemSlot>().enabled = false;
					Challenge_RewardTooltip component = Object.Instantiate(RewardTooltipObj, RewardInven.transform.GetChild(j)).GetComponent<Challenge_RewardTooltip>();
					component.key = reward[j];
					component.parentTr = RewardInven.transform.GetChild(j);
					component.gameObject.SetActive(value: true);
				}
			}
			if (ItemList[index].Clear)
			{
				for (int k = 0; k < RewardInven.transform.childCount; k++)
				{
					RewardInven.transform.GetChild(k).GetChild(0).GetComponent<ItemObject>()
						.IconImage.color = new Color(1f, 1f, 1f, 0.3f);
					RewardInven.transform.GetChild(k).GetChild(0).GetComponent<ItemObject>()
						.StackNum.color = new Color(1f, 1f, 1f, 0.3f);
					ClearObj.SetActive(value: true);
				}
			}
			else
			{
				ClearObj.SetActive(value: false);
			}
		}
		else
		{
			PlayData.SpalcialRule = null;
			Title.text = "-";
			Desc.text = "-";
			ChildClear.Clear(StarAlign);
			RewardInven.SlotClear();
			ClearObj.SetActive(value: false);
		}
	}

	public void RuleApply()
	{
		if (NowIndex == 0)
		{
			RuleReset();
		}
		if (NowIndex > 0)
		{
			PlayData.SpalcialRule = ItemList[NowIndex].Mydata.Key;
		}
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelectMainUIV2>().Init(2, MainArk);
	}

	public void RuleReset()
	{
		PlayData.SpalcialRule = null;
		PlayData.TSavedata.SpRule = null;
		NowIndex = -1;
		ChoiceBox.gameObject.SetActive(value: false);
		Title.text = "-";
		Desc.text = "-";
		ChildClear.Clear(StarAlign);
		RewardInven.SlotClear();
		ClearObj.SetActive(value: false);
	}

	private void ShowTooltip()
	{
		if (NowIndex < 1 || ItemList[NowIndex].Lock)
		{
			return;
		}
		for (int i = 0; i < ItemList[NowIndex].Mydata.Reward.Count; i++)
		{
			if (ItemList[NowIndex].Mydata.Reward[i] == "TimeMoney")
			{
				continue;
			}
			if (ItemList[NowIndex].Mydata.Reward[i].Contains("S_"))
			{
				GDESkillData gDESkillData = new GDESkillData(ItemList[NowIndex].Mydata.Reward[i]);
				Skill skillData = Skill.TempSkill(ItemList[NowIndex].Mydata.Reward[i], PlayData.BattleLucy, PlayData.TempBattleTeam);
				if (gDESkillData.User.Contains("Lucy"))
				{
					ToolTipWindow.SkillToolTip(RewardInven.transform.GetChild(i), skillData, PlayData.TempBattleTeam.DummyChar);
				}
				else
				{
					ToolTipWindow.SkillToolTip(RewardInven.transform.GetChild(i), skillData, PlayData.Battleallys[0]);
				}
			}
			else
			{
				ItemBase item = ItemBase.GetItem(ItemList[NowIndex].Mydata.Reward[i]);
				ToolTipWindow.itemTooltip(RewardInven.transform.GetChild(i), item);
			}
		}
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Escape)))
		{
			ESC();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			ESC();
		}
	}

	public void ESC()
	{
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelectMainUIV2>().Init(2, MainArk);
	}
}

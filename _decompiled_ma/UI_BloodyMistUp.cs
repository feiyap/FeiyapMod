using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_BloodyMistUp : UI
{
	public Image IconImage;

	public TextMeshProUGUI AdvantageText;

	public TextMeshProUGUI PenaltyText;

	public TextMeshProUGUI LevelText;

	public GameObject BMistUpCompleteUI;

	public TextMeshProUGUI BtnText;

	public CampUI Main;

	public Image UnlockGuage;

	public InventoryManager UnlockInven;

	public InventoryManager UnlockInven2;

	private List<ItemBase> UnlockItems = new List<ItemBase>();

	private List<ItemBase> UnlockItems2 = new List<ItemBase>();

	public List<GameObject> ItemCheck = new List<GameObject>();

	private int index = -1;

	private List<float> Fill = new List<float>();

	private int Level;

	private PadLayout ItemLayout;

	public Gamepad_HoldKey Apply_HolKey;

	private int LastLevel = SaveManager.NowData.statistics.BestBloodmistinExpert;

	public void Init(int _Level, CampUI _Main)
	{
		if (PlayData.TSavedata.bMist != null)
		{
			PlayData.TSavedata.bMist.BeforeClearCampUI = false;
		}
		Level = _Level;
		Main = _Main;
		AddressableLoadManager.LoadAsyncAction(new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_BloodyMist).Sprites_Path[_Level], AddressableLoadManager.ManageType.Stage, IconImage);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add(BloodyMist.LV1_Advantage);
		list.Add(BloodyMist.LV2_Advantage);
		list.Add(BloodyMist.LV3_Advantage);
		list.Add(BloodyMist.LV4_Advantage);
		list2.Add(BloodyMist.LV1_Penalty);
		list2.Add(BloodyMist.LV2_Penalty);
		list2.Add(BloodyMist.LV3_Penalty);
		list2.Add(BloodyMist.LV4_Penalty);
		AdvantageText.text = list[_Level];
		PenaltyText.text = list2[_Level];
		LevelText.text = "Lv. " + _Level + " -> Lv. " + (_Level + 1);
		BtnText.text = ScriptLocalization.System_Mode.BloodyMist + " " + (_Level + 1) + " " + ScriptLocalization.UI.Apply;
		Fill.Add(0f);
		Fill.Add(0.31f);
		Fill.Add(0.413f);
		Fill.Add(0.521f);
		Fill.Add(0.639f);
		Fill.Add(1f);
		UnlockItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_Goldleaves));
		UnlockItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_ReapersTiara));
		UnlockItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_WeaponCase));
		UnlockItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_Markofdeath));
		UnlockItems2.Add(ItemBase.GetItem(GDEItemKeys.Item_Equip_Morph));
		UnlockInven.CreateInven(UnlockItems);
		UnlockInven2.CreateInven(UnlockItems2);
		if (SaveManager.NowData.statistics.BestBloodmistinNomal >= LastLevel)
		{
			LastLevel = SaveManager.NowData.statistics.BestBloodmistinNomal;
		}
		index = LastLevel;
		for (int i = 1; i < index + 1; i++)
		{
			ItemCheck[i - 1].SetActive(value: true);
			ItemCheck[i - 1].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
		}
		UnlockGuage.fillAmount = Fill[LastLevel];
		if (ItemLayout == null)
		{
			ItemLayout = new PadLayout
			{
				ColumnNum = 5,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(UI_BloodyMistUp),
				Size = new Vector2(80f, 80f),
				CanChangeLayout = false
			};
			for (int j = 0; j < UnlockInven.Align.transform.childCount; j++)
			{
				ItemLayout.Targets.Add(UnlockInven.Align.transform.GetChild(j).GetComponent<RectTransform>());
			}
			for (int k = 0; k < UnlockInven2.Align.transform.childCount; k++)
			{
				ItemLayout.Targets.Add(UnlockInven2.Align.transform.GetChild(k).GetComponent<RectTransform>());
			}
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = true;
			}
			GamepadManager.SetTargetIndex(0);
			GamepadManager.Add(ItemLayout, change: true);
		}
	}

	private void Update()
	{
		if (Apply_HolKey.GetHoldKeyDown())
		{
			Apply();
		}
	}

	public void Apply()
	{
		DisableBack = true;
		if (Level == 0)
		{
			PlayData.TSavedata.bMist = new BloodyMist();
		}
		if (LastLevel >= Level + 1)
		{
			StartCoroutine(Co_CompleteOn(flag: true));
			return;
		}
		UnlockGuage.DOFillAmount(Fill[Level + 1], 0.7f).SetEase(Ease.OutCubic).OnComplete(delegate
		{
			StartCoroutine(Co_CompleteOn(flag: false));
		});
	}

	private IEnumerator Co_CompleteOn(bool flag)
	{
		if (!flag)
		{
			yield return new WaitForSeconds(0.7f);
		}
		if (index >= -1 && index < 4)
		{
			if (!SaveManager.NowData.unlockList.UnlockItems.Contains(UnlockItems[Level].itemkey))
			{
				ItemCheck[Level].SetActive(value: true);
				ItemCheck[Level].GetComponent<Image>().DOFade(1f, 0.25f);
				yield return new WaitForSeconds(0.5f);
			}
		}
		else if (!SaveManager.NowData.unlockList.UnlockItems.Contains(UnlockItems2[0].itemkey))
		{
			ItemCheck[Level].SetActive(value: true);
			ItemCheck[Level].GetComponent<Image>().DOFade(1f, 0.25f);
			yield return new WaitForSeconds(0.5f);
		}
		PlayData.TSavedata.bMist.IncreaseLevel();
		UI_BloodyMistUpComplete component = UIManager.InstantiateActive(BMistUpCompleteUI).GetComponent<UI_BloodyMistUpComplete>();
		component.Main = Main;
		component.AdvantageText.text = AdvantageText.text;
		component.PenaltyText.text = PenaltyText.text;
		component.Level = Level;
		component.CloseAction = LevelUnlock;
		GamepadManager.Remove(ItemLayout);
		if (GamepadManager.IsLayoutMode)
		{
			GamepadManager.IsLayoutMode = false;
		}
		SelfDestroy();
	}

	private void LevelUnlock()
	{
		UnlockWindow.ItemUnlock(UnlockItems[Level].itemkey, codeunlock: false);
		if (Level + 1 == 3)
		{
			List<Skill> list = new List<Skill>();
			BattleChar input = new BattleChar();
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BloodyMist3_0, input));
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BloodyMist3_1, input));
			SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_SkillSelect.BloodMistLV3Option, list, BloodyMist3Option, ManaView: false, HideButtonView: false, IsShowMySkill: false, ShowFace: false);
		}
		else
		{
			Main.CampUIOn();
		}
	}

	private void BloodyMist3Option(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BloodyMist3_0)
		{
			PlayData.TSavedata.bMist.Level3_Option = 0;
		}
		else
		{
			PlayData.TSavedata.bMist.Level3_Option = 1;
		}
		Main.CampUIOn();
	}

	public void ESC()
	{
		GamepadManager.Remove(ItemLayout);
		Main.CampUIOn();
		SelfDestroy();
	}
}

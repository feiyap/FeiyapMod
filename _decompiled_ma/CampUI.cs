using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CampUI : UI
{
	public Camp MainCampScript;

	public GameObject Button_UseCampItem;

	public GameObject Button_AddParty;

	public GameObject Button_Enforce;

	public GameObject Button_Anvil;

	public GameObject Button_End;

	public GameObject Button_LerynPassive;

	public GameObject Button_BloodyMist;

	public GameObject Button_FriendShip;

	public GameObject BloodyMistParticle;

	public GameObject BloodyMistLockObj;

	public GameObject Campview;

	public GameObject CampIdentiftUI;

	public VerticalLayoutGroup VerticalLayout;

	public GameObject ButtonAlign;

	public GameObject CampAnvilUIObj;

	public List<CampButton> Buttons = new List<CampButton>();

	private int PadIndex = -1;

	private bool IsEnforce;

	protected bool isCrimson;

	[HideInInspector]
	public bool IsOpen;

	public Color textColor;

	private void Update()
	{
		if (UIManager.GetIsdialogue)
		{
			return;
		}
		if (Button_AddParty != null)
		{
			Button_AddParty.SetActive(!MainCampScript.AddParty && (PlayData.TSavedata.StageNum == 1 || PlayData.TSavedata.StageNum == 3));
			if (MainCampScript.AddParty)
			{
				Button_AddParty.GetComponent<Image>().enabled = false;
				Button_AddParty.GetComponent<SimpleTooltip>().enabled = false;
				Button_AddParty.gameObject.SetActive(value: false);
				Button_AddParty.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
			}
			if (PlayData.TSavedata.Party.Count >= 4)
			{
				Button_AddParty.gameObject.SetActive(value: false);
			}
			if (PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_Solo || PlayData.SpalcialRule == GDEItemKeys.SpecialRule_Story_AzarSolo)
			{
				Button_AddParty.gameObject.SetActive(value: false);
			}
		}
		if (MainCampScript.CampEnd)
		{
			MainCampScript.CasualPartyAdd = false;
		}
		if (MainCampScript.Enforce && Button_Enforce != null)
		{
			Button_Enforce.gameObject.SetActive(value: false);
		}
		if (PlayData.TSavedata.AnvilCount <= 0 && Button_Anvil != null)
		{
			Button_Anvil.gameObject.SetActive(value: false);
		}
		_ = PlayData.TSavedata.StageNum;
		if (!SaveManager.savemanager._DebugMode)
		{
			if (Button_FriendShip != null)
			{
				Button_FriendShip.gameObject.SetActive(!MainCampScript.FriendShip);
			}
		}
		else if (Button_FriendShip != null)
		{
			Button_FriendShip.gameObject.SetActive(value: true);
		}
		if (!PlayData.TSavedata.LerynPassive && Button_LerynPassive != null)
		{
			Button_LerynPassive.SetActive(value: false);
		}
		if (Button_BloodyMist != null)
		{
			if (MainCampScript.BMist)
			{
				Button_BloodyMist.gameObject.SetActive(value: false);
			}
			if (SaveManager.NowData.GameOptions.CasualMode)
			{
				Button_BloodyMist.gameObject.SetActive(value: false);
			}
			if (PlayData.TSavedata.SpRule != null)
			{
				Button_BloodyMist.gameObject.SetActive(value: false);
			}
		}
		if (GamepadManager.IsPad && !IsOpen && GamepadManager.FindWithLayoutType(typeof(RewardInven)).Count == 0 && PlayData.TSavedata.NowStageMapKey != "Stage_Crimson")
		{
			GamepadManager.LayoutStop = true;
			GamepadManager.IsLayoutMode = true;
		}
	}

	public override void InputKeyAction()
	{
		if (UIManager.GetIsdialogue || IsOpen)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			HealButton();
			return;
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Tab)))
		{
			OpenCharStat();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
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
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			if (PadIndex == -1)
			{
				MoveRight();
				return;
			}
			ToolTipWindow.ToolTipDestroy();
			Buttons[PadIndex].GetComponent<EventTrigger>().OnPointerClick(null);
		}
	}

	private void OpenCharStat()
	{
		UIManager.CharstatOpen();
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().DeleteFunc = CampUIOn;
		CampUIOff();
	}

	private void MoveLeft()
	{
		PadIndex--;
		if (PadIndex < 0)
		{
			PadIndex = Buttons.Count - 1;
		}
		if (!Buttons[PadIndex].gameObject.activeSelf)
		{
			MoveLeft();
			return;
		}
		foreach (CampButton button in Buttons)
		{
			button.OnPointerExit();
		}
		Buttons[PadIndex].OnPointerEnter();
		ToolTipWindow.ToolTipDestroy();
		if (Buttons[PadIndex].GetComponent<SimpleTooltip>() != null)
		{
			Buttons[PadIndex].GetComponent<SimpleTooltip>().OnPointerEnter(null);
		}
	}

	private void MoveRight()
	{
		PadIndex++;
		if (PadIndex > Buttons.Count - 1)
		{
			PadIndex = 0;
		}
		if (!Buttons[PadIndex].gameObject.activeSelf)
		{
			MoveRight();
			return;
		}
		foreach (CampButton button in Buttons)
		{
			button.OnPointerExit();
		}
		Buttons[PadIndex].OnPointerEnter();
		ToolTipWindow.ToolTipDestroy();
		if (Buttons[PadIndex].GetComponent<SimpleTooltip>() != null)
		{
			Buttons[PadIndex].GetComponent<SimpleTooltip>().OnPointerEnter(null);
		}
	}

	public void Init(Camp Sc)
	{
		MainCampScript = Sc;
		if (!MainCampScript.Healed)
		{
			MainCampScript.Healed = true;
			foreach (Character item in PlayData.TSavedata.Party)
			{
				bool flag = false;
				if (item.Incapacitated)
				{
					item.Incapacitated = false;
					item.Hp = 1;
					flag = true;
					if (SaveManager.NowData.GameOptions.Difficulty == 0)
					{
						item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 18f), view: true);
					}
					else if (SaveManager.NowData.GameOptions.Difficulty == 2)
					{
						item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 10f), view: true);
					}
				}
				if (SaveManager.NowData.GameOptions.Difficulty == 2)
				{
					if (!flag)
					{
						item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 20f), view: true);
					}
				}
				else if (SaveManager.NowData.GameOptions.Difficulty == 1)
				{
					item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 60f), view: true);
				}
				else if (!flag)
				{
					item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 35f), view: true);
				}
				if (item.Passive != null && item.Passive is IP_CampFire iP_CampFire)
				{
					iP_CampFire.Camp();
				}
				foreach (ItemBase item2 in item.Equip)
				{
					if (item2 != null && (item2 as Item_Equip).ItemScript is IP_CampFire iP_CampFire2)
					{
						iP_CampFire2.Camp();
					}
				}
			}
			foreach (ItemBase item3 in PlayData.TSavedata.Inventory)
			{
				if (item3 is Item_Equip && (item3 as Item_Equip).ItemScript is IP_CampFire iP_CampFire3)
				{
					iP_CampFire3.Camp();
				}
			}
		}
		if (SaveManager.Difficalty != 2)
		{
			foreach (ItemBase inventoryItem in PartyInventory.InvenM.InventoryItems)
			{
				if (inventoryItem != null && (inventoryItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace || inventoryItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || inventoryItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || inventoryItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace4))
				{
					(inventoryItem as Item_Active).ChargeNow++;
				}
			}
		}
		if (PlayData.TSavedata.StageNum == 1 || PlayData.TSavedata.StageNum == 3)
		{
			if (PlayData.TSavedata.SpRule == null || !PlayData.TSavedata.SpRule.RuleChange.CantNewPartymember)
			{
				if (SaveManager.NowData.GameOptions.CasualMode)
				{
					if (PlayData.TSavedata.StageNum == 1 && PlayData.TSavedata.Party.Count <= 2)
					{
						MainCampScript.CasualPartyAdd = true;
					}
					else if (PlayData.TSavedata.StageNum == 3 && PlayData.TSavedata.Party.Count <= 3)
					{
						MainCampScript.CasualPartyAdd = true;
					}
				}
				Button_AddParty.gameObject.SetActive(value: true);
			}
			else
			{
				Button_AddParty.gameObject.SetActive(value: false);
			}
			MainCampScript.Enforce = true;
		}
		else
		{
			Button_AddParty.gameObject.SetActive(value: false);
			Button_Enforce.gameObject.SetActive(value: true);
		}
		if (PlayData.TSavedata.Party.Count >= 4)
		{
			Button_AddParty.gameObject.SetActive(value: false);
		}
		if (PlayData.TSavedata.Party.Find((Character a) => a.GetData.Key == GDEItemKeys.Character_Leryn) != null)
		{
			Button_LerynPassive.gameObject.SetActive(value: true);
		}
		bool flag2 = false;
		if (SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Contains("BloodyMist"))
		{
			if (PlayData.TSavedata.StageNum != 4)
			{
				flag2 = PlayData.TSavedata.StageNum < 4;
			}
			else if (PlayData.TSavedata.bMist != null)
			{
				if (PlayData.TSavedata.bMist.Level < 3)
				{
					flag2 = true;
				}
				else if (SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Contains("BloodyMistLV4"))
				{
					flag2 = true;
				}
				else
				{
					flag2 = false;
					BloodyMistLockObj.SetActive(value: true);
					BloodyMistParticle.SetActive(value: false);
					Button_BloodyMist.SetActive(value: false);
					Button_BloodyMist.GetComponent<SimpleTooltip>().enabled = false;
				}
			}
			else
			{
				flag2 = true;
			}
		}
		else
		{
			flag2 = false;
		}
		Button_BloodyMist.gameObject.SetActive(flag2);
		if (flag2)
		{
			List<string> list = new List<string>();
			string tooltipString = BloodyMist.LV1_Advantage + "\n" + Misc.InputColor(BloodyMist.LV1_Penalty, "FF0000");
			list.Add(BloodyMist.LV2_Advantage + "\n" + Misc.InputColor(BloodyMist.LV2_Penalty, "FF0000"));
			list.Add(BloodyMist.LV3_Advantage + "\n" + Misc.InputColor(BloodyMist.LV3_Penalty, "FF0000"));
			list.Add(BloodyMist.LV4_Advantage + "\n" + Misc.InputColor(BloodyMist.LV4_Penalty, "FF0000"));
			if (PlayData.TSavedata.bMist != null)
			{
				int num = PlayData.TSavedata.bMist.Level - 1;
				if (num >= list.Count)
				{
					num = list.Count - 1;
				}
				tooltipString = list[num];
				if (SaveManager.NowData.GameOptions.AutoBloodMistUIOn)
				{
					BloodyMistButton();
				}
			}
			else if (SaveManager.NowData.GameOptions.AutoBloodMistUIOn && PlayData.TSavedata.SpRule == null)
			{
				BloodyMistButton();
			}
			Button_BloodyMist.GetComponent<SimpleTooltip>().TooltipString = tooltipString;
		}
		if (GamepadManager.IsPad)
		{
			StartCoroutine(Co_Delay2());
		}
	}

	private IEnumerator Co_Delay2()
	{
		yield return new WaitForSeconds(0.4f);
		MoveRight();
	}

	public void PartyAdd()
	{
		if (!MainCampScript.AddParty)
		{
			CampUIOff();
			CharacterSkinData.ChangeToBasicSkin();
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2_Camp, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelect_CampUI>().Init(MainCampScript);
			MasterAudio.PlaySound("Flare");
			MainCampScript.AddParty = true;
			Button_AddParty.SetActive(value: false);
			MainCampScript.CasualPartyAdd = false;
		}
	}

	public void HealButton()
	{
		if (MainCampScript.CasualPartyAdd)
		{
			return;
		}
		GamepadManager.LayoutStop = false;
		GamepadManager.IsLayoutMode = false;
		if (!MainCampScript.CampEnd)
		{
			FieldSystem.instance.StartCoroutine(MainCampScript._CampEnd());
			return;
		}
		MainCampScript.NewPartyadd();
		if (!(this is StageCamp_RedWaste))
		{
			SelfDestroy();
		}
	}

	public void EnforceButton()
	{
		List<Skill> list = new List<Skill>();
		foreach (BattleAlly battleally in PlayData.Battleallys)
		{
			foreach (Skill skill in battleally.Skills)
			{
				if (!skill.Enforce && !skill.Enforce_CantUse && !skill.Enforce_Weak && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill)
				{
					list.Add(skill);
				}
			}
		}
		if (list.Count >= 1)
		{
			if (!MainCampScript.Enforce)
			{
				MainCampScript.Enforce = true;
				UI_Enforce component = UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>();
				component.Init(_Weak: false);
				component.MainCamp = this;
				CampUIOff();
				IsOpen = true;
				Button_Enforce.SetActive(value: false);
				Button_Enforce.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
			}
		}
		else
		{
			EffectView.SimpleTextout(Button_Enforce.transform, ScriptLocalization.UI_RandomEventUI.NeedSkill);
		}
	}

	public void LerynPassiveButton()
	{
		CampUIOff();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_CreateItemUI, AddressableLoadManager.ManageType.EachStage).GetComponent<UI_CreateItem>().Main = this;
	}

	public void CampButton()
	{
		CampUIOff();
		UIManager.InstantiateActive(Campview).GetComponent<UI_Camp>().Main = this;
	}

	public void Identify()
	{
		if (!MainCampScript.Identify)
		{
			UIManager.InstantiateActive(CampIdentiftUI).GetComponent<UI_IdentifyCamp>().MainCamp = MainCampScript;
		}
	}

	public void CampAnvilOn()
	{
		CampUIOff();
		UIManager.InstantiateActive(CampAnvilUIObj).GetComponent<CampAnvilEvent>().Init(this);
	}

	public void BloodyMistButton()
	{
		if (!MainCampScript.BMist)
		{
			if (PlayData.TSavedata.bMist == null)
			{
				UIManager.InstantiateActiveAddressable(UIManager.inst.AR_BloodyMistUpUI, AddressableLoadManager.ManageType.EachStage).GetComponent<UI_BloodyMistUp>().Init(0, this);
				CampUIOff();
			}
			else if ((SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Contains("BloodyMistLV4") || PlayData.TSavedata.bMist.Level != 3) && PlayData.TSavedata.StageNum != 5)
			{
				CampUIOff();
				UIManager.InstantiateActiveAddressable(UIManager.inst.AR_BloodyMistUpUI, AddressableLoadManager.ManageType.EachStage).GetComponent<UI_BloodyMistUp>().Init(PlayData.TSavedata.bMist.Level, this);
			}
		}
	}

	public void FriendShipUIOn()
	{
		if (Button_FriendShip.activeSelf)
		{
			CampUIOff();
			UIManager.InstantiateActiveAddressable(UIManager.inst.FriendShipUI, AddressableLoadManager.ManageType.EachStage).GetComponent<FriendShipUI>().camp = this;
		}
	}

	private void CampUIOn()
	{
		CampUIOn(false);
	}

	public void CampUIOn(bool ReOpen = false)
	{
		if (GetComponent<CanvasGroup>() != null)
		{
			GetComponent<CanvasGroup>().alpha = 1f;
			GetComponent<CanvasGroup>().interactable = true;
			GetComponent<CanvasGroup>().blocksRaycasts = true;
		}
		if (PlayData.TSavedata.Party.Find((Character a) => a.GetData.Key == GDEItemKeys.Character_Leryn) != null && Button_LerynPassive != null)
		{
			Button_LerynPassive.gameObject.SetActive(value: true);
		}
		if (ButtonAlign != null)
		{
			ButtonAlign.SetActive(value: true);
		}
		if (PlayData.TSavedata.NowStageMapKey != "Stage_Crimson")
		{
			GamepadManager.LayoutStop = true;
		}
		else
		{
			GamepadManager.IsLayoutMode = false;
		}
		PadIndex = 0;
		if (!isCrimson)
		{
			for (int num = 0; num < Buttons.Count; num++)
			{
				if (Buttons[num].gameObject.activeInHierarchy)
				{
					PadIndex = num;
					break;
				}
			}
			Buttons[PadIndex].GetComponent<EventTrigger>().OnPointerEnter(null);
		}
		GamepadManager.PadBoxDelete();
		if (!ReOpen)
		{
			UIManager.inst.StartCoroutine(Co_Delay());
		}
	}

	public void CampUIOff()
	{
		if (GetComponent<CanvasGroup>() != null)
		{
			GetComponent<CanvasGroup>().alpha = 0f;
			GetComponent<CanvasGroup>().interactable = false;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
		}
		_ = MainCampScript.DialCo;
		foreach (CampButton button in Buttons)
		{
			button.OnPointerExit();
		}
		if (ButtonAlign != null)
		{
			ButtonAlign.SetActive(value: false);
		}
		UIManager.inst.StartCoroutine(Co_DelayOff());
	}

	private IEnumerator Co_Delay()
	{
		yield return new WaitForSeconds(0.25f);
		IsOpen = false;
	}

	private IEnumerator Co_DelayOff()
	{
		yield return null;
		IsOpen = true;
		GamepadManager.LayoutStop = false;
	}
}

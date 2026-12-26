using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;

public class FieldEventSelect : UI
{
	public GameObject FieldEventSelectButtonPrefab;

	public GameObject RandomEventObjectChangedPrefab;

	public Transform Align;

	public Transform DebugAlign;

	public MapTile MainTile;

	public GameObject RerollBtn;

	[HideInInspector]
	public EventObject EVObj;

	[HideInInspector]
	public GameObject MainObj;

	public TextMeshProUGUI RemainText;

	private List<string> tempEventKey = new List<string>();

	private static List<FieldEventSelectButton> Buttons = new List<FieldEventSelectButton>();

	private int PadIndex = -1;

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
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			if (PadIndex == -1)
			{
				MoveRight();
				return;
			}
			Buttons[PadIndex].OnPointerClick();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY) && RerollBtn.activeSelf)
		{
			Reroll();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
		{
			OpenCharStat();
		}
	}

	private void ApplyKey()
	{
		UIManager.inst.StartCoroutine(Co_DelayApply());
	}

	private IEnumerator Co_DelayApply()
	{
		yield return null;
		if (PadIndex == -1)
		{
			MoveRight();
		}
		else
		{
			Buttons[PadIndex].OnPointerClick();
		}
	}

	private IEnumerator Co_Delay()
	{
		yield return new WaitForSeconds(0.25f);
		MoveRight();
	}

	private void Update()
	{
		if (base.GetThisActive && GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.LayoutStop = true;
		}
	}

	private void OpenCharStat()
	{
		UIManager.BeforeUI.Add(this);
		UIManager.CharstatOpen();
		GamepadManager.LayoutStop = false;
	}

	private void MoveLeft()
	{
		PadIndex--;
		if (PadIndex < 0)
		{
			PadIndex = 0;
			return;
		}
		foreach (FieldEventSelectButton button in Buttons)
		{
			button.OnPointerExit();
		}
		Buttons[PadIndex].OnPointerEnter();
	}

	private void MoveRight()
	{
		PadIndex++;
		if (PadIndex > Buttons.Count - 1)
		{
			PadIndex = Buttons.Count - 1;
			return;
		}
		foreach (FieldEventSelectButton button in Buttons)
		{
			button.OnPointerExit();
		}
		Buttons[PadIndex].OnPointerEnter();
	}

	public static void FieldEventSelectOpen(List<string> EventList, EventObject EVObject = null, GameObject Mainobject = null, bool IsDebug = false)
	{
		FieldEventSelect component = UIManager.InstantiateActive(UIManager.inst.FieldEventSelectUI).GetComponent<FieldEventSelect>();
		component.transform.SetParent(FieldSystem.instance.RandomEventUITrans);
		if (Mainobject == null)
		{
			Mainobject = UnityEngine.Object.Instantiate(StageSystem.instance.RandomEventChangedMainObject);
		}
		component.MainTile = Mainobject.GetComponent<EventObject>().Tile;
		component.EVObj = EVObject;
		component.MainObj = Mainobject;
		if (PlayData.TSavedata.StageNum > 0)
		{
			if (SaveManager.NowData.unlockList.SkillPreView.Contains(GDEItemKeys.ArkUpgrade_Reroll) && PlayData.TSavedata.CanUseReRoll)
			{
				component.RerollBtn.SetActive(value: true);
				component.RemainText.text = string.Format(ScriptLocalization.UI_SmallUI_CampAnvil.RemainNum, PlayData.TSavedata.ReRollCount.ToString());
			}
		}
		else
		{
			component.RerollBtn.SetActive(value: false);
		}
		Buttons.Clear();
		if (!IsDebug)
		{
			FieldSystem.instance.MainUICanvasOff = true;
			{
				foreach (string Event in EventList)
				{
					FieldEventSelectButton component2 = UnityEngine.Object.Instantiate(component.FieldEventSelectButtonPrefab, component.Align).GetComponent<FieldEventSelectButton>();
					component2.Main = component;
					component2.Init(Event, EVObject, Mainobject);
					Buttons.Add(component2);
				}
				return;
			}
		}
		component.RerollBtn.SetActive(value: false);
		foreach (string Event2 in EventList)
		{
			FieldEventSelectButton component3 = UnityEngine.Object.Instantiate(component.FieldEventSelectButtonPrefab, component.DebugAlign).GetComponent<FieldEventSelectButton>();
			component3.Main = component;
			component3.Init(Event2, EVObject, Mainobject);
			Buttons.Add(component3);
		}
	}

	public void Reroll()
	{
		if (!RerollBtn.activeInHierarchy)
		{
			return;
		}
		for (int i = 0; i < Align.childCount; i++)
		{
			tempEventKey.Add(Align.GetChild(i).GetComponent<FieldEventSelectButton>().EventKey);
		}
		ChildClear.Clear(Align);
		Buttons.Clear();
		List<string> list = new List<string>();
		list = GetEventList(IsReroll: true, tempEventKey);
		if (PlayData.TSavedata.Passive_Itembase.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Passive_Sign) != null)
		{
			List<string> list2 = list.Random(RandomClassKey.Event, 3);
			for (int num = 0; num < list2.Count; num++)
			{
				FieldEventSelectButton component = UnityEngine.Object.Instantiate(FieldEventSelectButtonPrefab, Align).GetComponent<FieldEventSelectButton>();
				component.Main = this;
				component.Init(list2[num], EVObj, MainObj);
				Buttons.Add(component);
			}
		}
		else
		{
			List<string> list3 = list.Random(RandomClassKey.Event, 2);
			for (int num2 = 0; num2 < list3.Count; num2++)
			{
				FieldEventSelectButton component2 = UnityEngine.Object.Instantiate(FieldEventSelectButtonPrefab, Align).GetComponent<FieldEventSelectButton>();
				component2.Main = this;
				component2.Init(list3[num2], EVObj, MainObj);
				Buttons.Add(component2);
			}
		}
		PlayData.TSavedata.ReRollCount--;
		RemainText.text = string.Format(ScriptLocalization.UI_SmallUI_CampAnvil.RemainNum, PlayData.TSavedata.ReRollCount.ToString());
		if (!PlayData.TSavedata.CanUseReRoll)
		{
			RerollBtn.SetActive(value: false);
		}
	}

	public static List<string> GetEventList(bool IsReroll = false, List<string> HasEventKey = null)
	{
		List<string> list = new List<string>();
		foreach (GDERandomEventData randomEvent in StageSystem.instance.Map.StageData.RandomEventList)
		{
			if (randomEvent == null || !(randomEvent.Key != "null"))
			{
				continue;
			}
			if (randomEvent.SpecialAppearance)
			{
				Type type = ModManager.GetType(randomEvent.Script);
				if (type != null && ((RandomEventBaseScript)Activator.CreateInstance(type)).SpacialApp())
				{
					list.Add(randomEvent.Key);
				}
			}
			else
			{
				list.Add(randomEvent.Key);
			}
		}
		for (int i = 0; i < PlayData.TSavedata.RandomEvent_ChooseEvents.Count; i++)
		{
			list.Remove(PlayData.TSavedata.RandomEvent_ChooseEvents[i]);
		}
		if (IsReroll)
		{
			for (int j = 0; j < HasEventKey.Count; j++)
			{
				if (PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(HasEventKey[j]))
				{
					PlayData.TSavedata.RandomEvent_ChooseEvents.Remove(HasEventKey[j]);
				}
			}
		}
		if (PlayData.TSavedata.StageNum == 2 && SaveManager.NowData.storydata.IsMonkQuestPlaying)
		{
			list.Remove(GDEItemKeys.RandomEvent_RE_ShiranuiEvent);
			list.Remove(GDEItemKeys.RandomEvent_RE_PopcornGirl);
		}
		for (int k = 0; k < PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Count; k++)
		{
			list.Remove(PlayData.TSavedata.RandomEvent_ChooseEvents_Rare[k]);
		}
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			list2.Add(new GDESkillData(lucySkill));
		}
		if (list2.Find((GDESkillData a) => a.User == "LucyCurse") == null)
		{
			list.Remove(GDEItemKeys.RandomEvent_RE_LucyCurseRemover);
		}
		if (PlayData.TSavedata.Party.Count < PlayData.TSavedata.NowMaxMemberNum)
		{
			list.Remove(GDEItemKeys.RandomEvent_RE_TrialofBrave);
		}
		if (list.Count <= 1)
		{
			PlayData.TSavedata.RandomEvent_ChooseEvents.Clear();
			return GetEventList(IsReroll, HasEventKey);
		}
		return list;
	}
}

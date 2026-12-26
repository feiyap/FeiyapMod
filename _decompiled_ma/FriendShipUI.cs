using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendShipUI : UI
{
	public GameObject FriendShipCharacter;

	public Transform CharacterAlign;

	public TextMeshProUGUI SelectedGiftText;

	public Image SelectedGiftIcon;

	public Image PlusIcon;

	public GDEItem_FriendshipData NowSelectItem;

	public GameObject GiftSelectUI;

	public RectTransform GiftBG;

	public TextMeshProUGUI LikeGiftDesc;

	private List<FriendShipCharacterSelect> AllCharacter = new List<FriendShipCharacterSelect>();

	private PadLayout ItemLayout;

	private PadLayout CharLayout;

	private PadLayout ButtonLayout;

	public CampUI camp;

	public GameObject ApplyWindow;

	public TextMeshProUGUI ApplyTitle;

	public RectTransform ApplyBtn;

	public RectTransform CancelBtn;

	public HorizontalLayoutGroup KeyAlign;

	private FriendShipCompleteUI fc;

	[HideInInspector]
	public string NowCharKey = "";

	private bool IsOnlyGift;

	private bool IsLevelUp;

	private bool IsApply;

	private List<RectTransform> AllCharacterTr
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (FriendShipCharacterSelect item in AllCharacter)
			{
				list.Add(item.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private void PlaySound(string soundName)
	{
		MasterAudio.PlaySound(soundName);
	}

	public void Update()
	{
		bool flag = NowSelectItem != null;
		PlusIcon.gameObject.SetActive(!flag);
		SelectedGiftIcon.gameObject.SetActive(flag);
		if (GamepadManager.IsPad)
		{
			if (CharLayout != null)
			{
				CharLayout.Targets = AllCharacterTr;
			}
			if (ApplyWindow.activeInHierarchy && ButtonLayout != null && GamepadManager.Find(ButtonLayout))
			{
				GamepadManager.ChangeLayout(ButtonLayout);
			}
		}
	}

	public void LikeGiftSet(GDECharacterData CData)
	{
		string text = "";
		for (int i = 0; i < CData.GoodGift.Count; i++)
		{
			bool flag = false;
			foreach (string getGiftItem in SaveManager.NowData.statistics.GetCharData(CData.Key).GetGiftItems)
			{
				if (getGiftItem == CData.GoodGift[i].Key)
				{
					flag = true;
					break;
				}
			}
			text = ((!flag) ? (text + "???") : (text + CData.GoodGift[i].name));
			if (i < CData.GoodGift.Count - 1)
			{
				text += " / ";
			}
		}
		LikeGiftDesc.gameObject.SetActive(value: true);
		LikeGiftDesc.text = "<b>" + CData.name + "</b>  " + ScriptLocalization.UI_FriendShip_FriendShip.LikeGift + " : " + text;
	}

	public void OpenGiftSelectUI()
	{
		if (!UIManager.GetIsdialogue)
		{
			PlaySound("SE_ClickButton");
			UIManager.InstantiateActive(GiftSelectUI).GetComponent<SelectGiftUI>().MainUI = this;
		}
	}

	public override void Start()
	{
		base.Start();
		IsApply = false;
		SelectedGiftText.text = ScriptLocalization.UI_FriendShip_FriendShip.SelectGiftItem;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (!(item.GetData.Key == "LucyC"))
			{
				FriendShipCharacterSelect component = Object.Instantiate(FriendShipCharacter, CharacterAlign).GetComponent<FriendShipCharacterSelect>();
				ChildClear.Clear(component.FaceOrigin);
				AddressableLoadManager.Instantiate(item.GetData.FaceOriginChar_Path, AddressableLoadManager.ManageType.Stage, component.FaceOrigin);
				component.MainUI = this;
				component.CharKeyid = item.KeyData;
				component.CharName.text = item.Name;
				component.Init();
				AllCharacter.Add(component);
			}
		}
		if (camp != null && camp.MainCampScript.NewParty != null && camp.MainCampScript.NewParty != PlayData.TSavedata.Party[PlayData.TSavedata.Party.Count - 1].GetData)
		{
			GDECharacterData newParty = camp.MainCampScript.NewParty;
			FriendShipCharacterSelect component2 = Object.Instantiate(FriendShipCharacter, CharacterAlign).GetComponent<FriendShipCharacterSelect>();
			ChildClear.Clear(component2.FaceOrigin);
			AddressableLoadManager.Instantiate(newParty.FaceOriginChar_Path, AddressableLoadManager.ManageType.Stage, component2.FaceOrigin);
			component2.MainUI = this;
			component2.CharKeyid = newParty.Key;
			component2.CharName.text = newParty.name;
			component2.Init();
			AllCharacter.Add(component2);
		}
		LayoutSetting();
	}

	public void LayoutSetting()
	{
		GamepadManager.ListClear();
		if (ItemLayout == null)
		{
			int layoutMax = GamepadManager.LayoutMax;
			ItemLayout = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 1,
				LayoutType = typeof(FriendShipUI),
				TargetType = typeof(Image),
				UseBox = false
			};
			ItemLayout.Targets.Add(GiftBG);
			CharLayout = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 4,
				LayoutType = typeof(FriendShipUI),
				TargetType = typeof(FriendShipCharacterSelect),
				UseBox = false
			};
			ButtonLayout = new PadLayout
			{
				Index = layoutMax,
				ColumnNum = 2,
				LayoutType = typeof(FriendShipUI),
				TargetType = typeof(ButtonHighliteV2),
				CanChangeLayout = false,
				UseBox = false
			};
			ButtonLayout.Targets.Add(ApplyBtn);
			ButtonLayout.Targets.Add(CancelBtn);
		}
		GamepadManager.Add(ItemLayout);
		GamepadManager.Add(CharLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			if (NowSelectItem == null)
			{
				GamepadManager.ChangeLayout(ItemLayout, IndexChange: true);
			}
			else
			{
				GamepadManager.ChangeLayout(CharLayout, IndexChange: true);
			}
			GamepadManager.inst.MoveAfterAct(0, SizeChange: false);
		}
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Q)))
		{
			OpenGiftSelectUI();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
		{
			OpenGiftSelectUI();
		}
	}

	public void CharacterClick()
	{
		if (NowSelectItem != null)
		{
			GDECharacterData gDECharacterData = new GDECharacterData(NowCharKey);
			ApplyTitle.text = string.Format(ScriptLocalization.UI_FriendShip_FriendShip.ApplyTitle, gDECharacterData.name, NowSelectItem.name);
			ApplyWindow.SetActive(value: true);
			PlaySound("SimpleMessage");
			if (GamepadManager.IsPad)
			{
				GamepadManager.Add(ButtonLayout);
				GamepadManager.SetTargetIndex(0);
			}
		}
	}

	public void GiftCancel()
	{
		ApplyWindow.SetActive(value: false);
		if (GamepadManager.IsPad)
		{
			GamepadManager.Remove(ButtonLayout);
		}
	}

	public void GiftApply()
	{
		if (!IsApply)
		{
			UIManager.inst.StartCoroutine(Gift(NowCharKey));
			IsApply = true;
		}
	}

	public IEnumerator Gift(string CharId)
	{
		if (NowSelectItem == null)
		{
			yield break;
		}
		GDECharacterData data = new GDECharacterData(CharId);
		Statistics_Character sc = SaveManager.NowData.statistics.GetCharData(CharId);
		SaveManager.savemanager.MainDialogue.ParameterStr = data.name;
		if (CharId == GDEItemKeys.Character_TW_Blue || CharId == GDEItemKeys.Character_TW_Red)
		{
			SaveManager.savemanager.MainDialogue.ParameterStr = new GDECharacterData(GDEItemKeys.Character_TW_Red).name + "&" + new GDECharacterData(GDEItemKeys.Character_TW_Blue).name;
		}
		if (sc.FriendshipLV >= 3)
		{
			sc.IsPlusSkill = true;
			if (CharId == GDEItemKeys.Character_TW_Blue)
			{
				SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red).IsPlusSkill = true;
			}
			if (CharId == GDEItemKeys.Character_TW_Red)
			{
				SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Blue).IsPlusSkill = true;
			}
		}
		if (!sc.GetGiftItems.Contains(NowSelectItem.Key))
		{
			sc.GetGiftItems.Add(NowSelectItem.Key);
		}
		if (CharId == GDEItemKeys.Character_TW_Blue && !SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red).GetGiftItems.Contains(NowSelectItem.Key))
		{
			SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red).GetGiftItems.Add(NowSelectItem.Key);
		}
		if (CharId == GDEItemKeys.Character_TW_Red && !SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Blue).GetGiftItems.Contains(NowSelectItem.Key))
		{
			SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Blue).GetGiftItems.Add(NowSelectItem.Key);
		}
		if (data.GoodGift.Find((GDEItem_FriendshipData a) => a.Key == NowSelectItem.Key) != null)
		{
			UIManager.inst.StartCoroutine(GoodGiftTalk(data, CharId));
		}
		else
		{
			yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
			GetComponent<CanvasGroup>().alpha = 0f;
			GetComponent<CanvasGroup>().interactable = false;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			UIManager.FieldUIOff();
			yield return new WaitForSeconds(1f);
			yield return StartCoroutine(UIManager.inst.FadeBlack_In());
			if (!string.IsNullOrEmpty(data.Dialogue_NomalGiftTalk))
			{
				SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(data.Dialogue_NomalGiftTalk, AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
				{
					SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/FS_NormalGift.asset", AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
					{
						FriendShipLevelUp(CharId, sc.FriendshipLV);
					});
					MasterAudio.PlaySound("Friendly1");
				});
			}
			else
			{
				SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/FS_NormalGift.asset", AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
				{
					FriendShipLevelUp(CharId, sc.FriendshipLV);
				});
				MasterAudio.PlaySound("Friendly1");
			}
		}
		SaveManager.FriendShipItemRemove(NowSelectItem.Key);
		GamepadManager.ListClear();
		GamepadManager.IsLayoutMode = false;
		GamepadManager.SetTargetIndex(0);
		if (IsOnlyGift)
		{
			UIManager.inst.StartCoroutine(Co_DelayEnd());
		}
	}

	public IEnumerator GoodGiftTalk(GDECharacterData data, string CharId)
	{
		Statistics_Character sc = SaveManager.NowData.statistics.GetCharData(CharId);
		for (int i = 0; i < data.GoodGift.Count; i++)
		{
			if (!(data.GoodGift[i].Key == NowSelectItem.Key))
			{
				continue;
			}
			yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
			GetComponent<CanvasGroup>().alpha = 0f;
			GetComponent<CanvasGroup>().interactable = false;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			UIManager.FieldUIOff();
			yield return new WaitForSeconds(1f);
			yield return StartCoroutine(UIManager.inst.FadeBlack_In());
			if (data.Dialogue_GoodGiftTalks != null && data.Dialogue_GoodGiftTalks.Count > 0)
			{
				SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(data.Dialogue_GoodGiftTalks[i], AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
				{
					SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/FS_GoodGift.asset", AddressableLoadManager.ManageType.Stage));
					MasterAudio.PlaySound("Friendly2");
				});
			}
			else
			{
				SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/FS_GoodGift.asset", AddressableLoadManager.ManageType.Stage));
				MasterAudio.PlaySound("Friendly2");
			}
			break;
		}
		yield return new WaitUntil(() => !UIManager.inst.TextDialogue.IsUseing);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		GetComponent<CanvasGroup>().alpha = 0f;
		GetComponent<CanvasGroup>().interactable = false;
		GetComponent<CanvasGroup>().blocksRaycasts = false;
		UIManager.FieldUIOff();
		yield return new WaitForSeconds(1f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In());
		if (sc.FriendshipLV < 3 && data.Dialogue_FriendShipLVTalks.Count > 0 && !string.IsNullOrEmpty(data.Dialogue_FriendShipLVTalks[sc.FriendshipLV]) && CharId != GDEItemKeys.Character_Phoenix)
		{
			int friendshipLV = sc.FriendshipLV;
			MasterAudio.PlaySound("chronoArk_normal");
			SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(data.Dialogue_FriendShipLVTalks[friendshipLV], AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
			{
				MasterAudio.FadeOutAllOfSound("chronoArk_normal", 2f);
				MasterAudio.PlaySound("SE_Friendshipitemget");
				SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/FS_Up.asset", AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
				{
					FriendShipCompleteUI(sc);
				});
			});
			IsLevelUp = true;
			IsOnlyGift = false;
		}
		else
		{
			if (sc.FriendshipLV >= 3 || (data.Dialogue_GoodGiftTalks != null && data.Dialogue_GoodGiftTalks.Count != 0))
			{
				UIManager.inst.StartCoroutine(Co_DelayEnd());
				UIManager.FieldUIOn();
				yield break;
			}
			FriendShipCompleteUI(sc);
			IsLevelUp = true;
			IsOnlyGift = false;
		}
		yield return null;
	}

	private void FriendShipLevelUp(string CharId, int NowLV)
	{
		if (NowLV >= 3 || CharId == GDEItemKeys.Character_Phoenix)
		{
			UIManager.inst.StartCoroutine(Co_DelayEnd());
		}
		else
		{
			UIManager.inst.StartCoroutine(Co_FriendShipLevelUp(CharId, NowLV));
		}
	}

	private IEnumerator Co_FriendShipLevelUp(string CharId, int NowLV)
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		GetComponent<CanvasGroup>().alpha = 0f;
		GetComponent<CanvasGroup>().interactable = false;
		GetComponent<CanvasGroup>().blocksRaycasts = false;
		UIManager.FieldUIOff();
		yield return new WaitForSeconds(1f);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		Statistics_Character sc = SaveManager.NowData.statistics.GetCharData(CharId);
		if (CharId == GDEItemKeys.Character_TW_Blue)
		{
			SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red).FriendshipAmount++;
		}
		if (CharId == GDEItemKeys.Character_TW_Red)
		{
			SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Blue).FriendshipAmount++;
		}
		sc.FriendshipAmount++;
		GDECharacterData data = new GDECharacterData(CharId);
		if (sc.FriendshipAmount >= PlayData.FriendShipUpgradeNum[NowLV])
		{
			IsLevelUp = true;
			yield return new WaitForSeconds(0.1f);
			MasterAudio.PlaySound("chronoArk_normal");
			if (data.Dialogue_FriendShipLVTalks != null && data.Dialogue_FriendShipLVTalks.Count > 0)
			{
				SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(data.Dialogue_FriendShipLVTalks[NowLV], AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
				{
					MasterAudio.FadeOutAllOfSound("chronoArk_normal", 2f);
					SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/FS_Up.asset", AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
					{
						FriendShipCompleteUI(sc);
					});
				});
			}
			else
			{
				MasterAudio.FadeOutAllOfSound("chronoArk_normal", 2f);
				SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/FS_Up.asset", AddressableLoadManager.ManageType.Stage)).DialogueEnd.AddListener(delegate
				{
					FriendShipCompleteUI(sc);
				});
			}
		}
		else
		{
			if ((bool)camp)
			{
				camp.MainCampScript.FriendShip = true;
				camp.CampUIOn();
			}
			UIManager.FieldUIOn();
			GamepadManager.ListClear();
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = false;
			SelfDestroy();
		}
	}

	private IEnumerator Co_DelayFriendShipComplete(Statistics_Character sc)
	{
		yield return new WaitUntil(() => fc == null);
		fc = UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.Stage).GetComponent<FriendShipCompleteUI>();
		fc.Main = this;
		fc.Init(sc, camp);
	}

	private void FriendShipCompleteUI(Statistics_Character sc)
	{
		fc = UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.Stage).GetComponent<FriendShipCompleteUI>();
		fc.Main = this;
		fc.Init(sc, camp);
		if (sc.CharKey == GDEItemKeys.Character_TW_Red)
		{
			Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Blue);
			UIManager.inst.StartCoroutine(Co_DelayFriendShipComplete(charData));
		}
		if (sc.CharKey == GDEItemKeys.Character_TW_Blue)
		{
			Statistics_Character charData2 = SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red);
			UIManager.inst.StartCoroutine(Co_DelayFriendShipComplete(charData2));
		}
	}

	public override void Delete()
	{
		if (!UIManager.GetIsdialogue)
		{
			if (!IsLevelUp && (bool)camp)
			{
				camp.CampUIOn();
			}
			GamepadManager.ListClear();
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = false;
			base.Delete();
		}
	}

	private IEnumerator Co_DelayEnd()
	{
		GetComponent<CanvasGroup>().alpha = 0f;
		GetComponent<CanvasGroup>().interactable = false;
		GetComponent<CanvasGroup>().blocksRaycasts = false;
		yield return StartCoroutine(UIManager.inst.FadeBlack_In());
		if ((bool)camp)
		{
			camp.MainCampScript.FriendShip = true;
		}
		yield return new WaitUntil(() => !UIManager.inst.TextDialogue.IsUseing);
		if (!IsLevelUp && (bool)camp)
		{
			camp.CampUIOn();
		}
		GamepadManager.ListClear();
		GamepadManager.SetTargetIndex(0);
		GamepadManager.IsLayoutMode = false;
		SelfDestroy();
	}
}

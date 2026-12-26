using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	public GameObject MasterAudioObject;

	public GameObject ActiveSlot;

	public GameObject UISlot;

	public GameObject InvenUPUI;

	public GameObject EventUnder;

	public GameObject FadeLayer;

	public GameObject FadeUp;

	public Image Block;

	public GameObject LoadingObejct;

	public GameObject SelectSkillList;

	public GameObject SelectButtons;

	public GameObject EnforceUI;

	public AssetReference AR_StoreUI;

	public GameObject RewardUI;

	public AssetReference AR_TutorialUI;

	public GameObject GameOverUI;

	public GameObject CharstatUI;

	public AssetReference AR_PauseUI;

	public GameObject UnlockUI;

	public GameObject PassiveUnlockUI;

	public AssetReference AR_AllItemViewUI;

	public AssetReference AR_AllBuffViewUI;

	public GameObject BattleTalkTextUI;

	public GameObject ArkPartUI;

	public AssetReference AR_JournalImage;

	public GameObject UnknownText;

	public AssetReference AR_DebugLoad;

	public AssetReference AR_ModeSelectUI;

	public AssetReference AR_HopeModeLevelDownUI;

	public AssetReference AR_CollectionsUI;

	public AssetReference AR_HopeModeKeepUI;

	public AssetReference AR_HopeModeInfoUI;

	public GameObject FieldEventSelectUI;

	public AssetReference AR_RandomEventMainUI;

	public GameObject SelectItemUI;

	public AssetReference AR_RouletteUI;

	public AssetReference AR_TrialStartUI;

	public AssetReference AR_ChallengeUI;

	public AssetReference AR_ChallengeClearUI;

	public AssetReference AR_ResultUI;

	public AssetReference AR_CreditUI;

	public AssetReference AR_UsenecklessUI;

	public AssetReference AR_CreateItemUI;

	public AssetReference AR_BloodyMistUpUI;

	public AssetReference AR_PartyAddUIV2_Camp;

	public AssetReference AR_PartyAddUIV2;

	public AssetReference AR_IllustViewUI;

	public GameObject BlackOut;

	public MainUICanvas MainCanvas;

	public RectTransform MainCavnasRect;

	public Camera UIcamera;

	public Animator UIcameraAni;

	public GameObject FadeSquareAniOb;

	public PlayerStop FadePlayerstop;

	public Animator FadeColorAni;

	public Animator LetterBoxAni;

	[HideInInspector]
	public Animator[] FadeAni;

	public InventoryManager PartyInven;

	public Animator PartyInvenAni;

	public GameObject TimeMoney;

	public Text TimeMoneyText;

	public Text TimeMoneyText2;

	public Animator SaveProgress;

	public TextMeshProUGUI Version;

	public Transform AllyWindowAlign;

	public TextMeshProUGUI ActiveChargeText;

	public GameObject ActiveChargeTextBG;

	public GameObject LayoutKey;

	[HideInInspector]
	public bool ArkPartsOn;

	public AssetReference FriendShipUI;

	public AssetReference GiftUI;

	public AssetReference FriendShipVendingUI;

	public AssetReference GiftItemUI;

	public AssetReference CompleteUI;

	public AssetReference AR_FightingChanceUI;

	public AssetReference AR_TrueendCreditsUI;

	public AssetReference AR_CharacterSkinUI;

	public List<TMP_FontAsset> FontList;

	private bool _LetterBoxOn;

	public static UIManager inst;

	public static UI NowActiveUI;

	public static List<UI> BeforeUI = new List<UI>();

	public static Queue<UI> WaitUi = new Queue<UI>();

	public static List<UI> NoneUICheckLIst = new List<UI>();

	public static List<UI> AllUI = new List<UI>();

	public static bool MainOptionOut;

	public DialogueUI TextDialogue;

	public static StandingInfos St_Infos;

	public static StandingChangeInfos St_ChangeInfos;

	private List<UI> _TempactiveUIs = new List<UI>();

	public bool LetterBoxOn
	{
		get
		{
			return _LetterBoxOn;
		}
		set
		{
			if (LetterBoxAni == null)
			{
				_LetterBoxOn = value;
				return;
			}
			LetterBoxAni.SetBool("On", value);
			FieldSystem.instance.MainUICanvasOff = value;
			PartyInvenAni.SetBool("Off", value);
			_LetterBoxOn = value;
			if (value)
			{
				inst.TextDialogue.transform.SetParent(FadeUp.transform);
			}
			else
			{
				inst.TextDialogue.transform.SetParent(EventUnder.transform);
			}
		}
	}

	public static List<UI> EventUI
	{
		get
		{
			List<UI> list = new List<UI>();
			list = inst.MainCanvas.GetComponentsInChildren<UI>().ToList();
			for (int i = 0; i < list.Count; i++)
			{
				if (!list[i].EventUI)
				{
					list.RemoveAt(i);
					i--;
				}
			}
			return list;
		}
	}

	public static bool GetIsdialogue => inst.TextDialogue.IsUseing;

	public void fontload()
	{
		TMP_Settings.fallbackFontAssets.Clear();
		if (SaveManager.NowSaveSlot.SaveLanguage == 4)
		{
			TMP_Settings.fallbackFontAssets.Add(FontList[0]);
		}
		TMP_Settings.fallbackFontAssets.Add(FontList[SaveManager.NowSaveSlot.SaveLanguage]);
		foreach (TMP_FontAsset font in FontList)
		{
			if (!TMP_Settings.fallbackFontAssets.Contains(font))
			{
				TMP_Settings.fallbackFontAssets.Add(font);
			}
		}
	}

	public static bool FindUIType(Type type)
	{
		bool result = false;
		if (AllUI.Count > 0)
		{
			foreach (UI item in AllUI)
			{
				if (item.GetType().Equals(type))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static void FieldUIOff()
	{
		if (FieldSystem.instance != null)
		{
			FieldSystem.instance.MainUICanvasOff = true;
		}
		inst.PartyInvenAni.SetBool("Off", value: true);
	}

	public static void FieldUIOn()
	{
		if (FieldSystem.instance != null)
		{
			FieldSystem.instance.MainUICanvasOff = false;
		}
		inst.PartyInvenAni.SetBool("Off", value: false);
	}

	private void Awake()
	{
		if (St_Infos == null)
		{
			Debug.Log("ST_Info is null");
			St_Infos = AddressableLoadManager.LoadAsyncCompletion<StandingInfos>("Assets/Resources_moved/StandingInfos.asset", AddressableLoadManager.ManageType.StoryRecord);
		}
		Debug.Log("After ST_INfo");
		if (St_ChangeInfos == null)
		{
			St_ChangeInfos = AddressableLoadManager.LoadAsyncCompletion<StandingChangeInfos>("Assets/Resources_moved/StandingChangeInfos.asset", AddressableLoadManager.ManageType.StoryRecord);
		}
		if (MasterAudio.Instance == null)
		{
			UnityEngine.Object.Instantiate(MasterAudioObject);
		}
		if (inst != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			UnityEngine.Object.Destroy(MainCanvas.gameObject);
			return;
		}
		inst = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		FadeAni = FadeSquareAniOb.GetComponentsInChildren<Animator>();
		PartyInventory.InvenM = PartyInven;
		TextDialogue.Init();
		ChildClear.Clear(UISlot.transform);
		ChildClear.Clear(ActiveSlot.transform);
		Version.text = Application.version;
		if (ModManager.LoadedMods.Count > 0)
		{
			Version.text += $"\nwith mod({ModManager.LoadedMods.Count})";
		}
		if (FontLoader.inst != null)
		{
			FontLoader.inst.fontload();
		}
		else
		{
			fontload();
		}
	}

	public void Start()
	{
	}

	public void JournalImageOut(Sprite Spriteimg, RecordWindow Main)
	{
		StartCoroutine(_JournalImageOut(Spriteimg, Main));
	}

	public IEnumerator _JournalImageOut(Sprite Spriteimg, RecordWindow Main)
	{
		yield return StartCoroutine(FadeBlack_Out(2f));
		Image Temp = InstantiateActiveAddressable(AR_JournalImage, AddressableLoadManager.ManageType.StoryRecord).GetComponent<Image>();
		Temp.GetComponent<JournalImage>().Main = Main;
		Temp.transform.SetParent(Main.GetComponent<RectTransform>());
		Temp.transform.localScale = Vector3.one;
		Temp.rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
		Temp.sprite = Spriteimg;
		Temp.SetNativeSize();
		yield return StartCoroutine(FadeBlack_In());
		Temp.raycastTarget = true;
	}

	public bool PauseWindowOpenCheck()
	{
		bool flag = false;
		if (!GetIsdialogue && FadePlayerstop.enabled)
		{
			flag = true;
		}
		if (VoiceR.VoiceRStarted)
		{
			flag = true;
		}
		if (SceneManager.GetActiveScene().name != "Battle" && SceneManager.GetActiveScene().name != "Field" && DialogueSceneMain.Inst == null)
		{
			flag = true;
		}
		if (SceneManager.GetActiveScene().name == "Battle" && BattleSystem.instance == null)
		{
			flag = true;
		}
		if (FieldSystem.instance != null && (FieldSystem.instance.TargetSelecting || FieldSystem.instance.MiniMap.MapMode))
		{
			flag = true;
		}
		if (BattleSystem.instance != null)
		{
			if (BattleSystem.instance.PauseManual)
			{
				flag = true;
			}
			if (BattleSystem.instance.TargetSelecting)
			{
				flag = true;
			}
			if (!BattleSystem.instance.ActWindow.On)
			{
				flag = true;
			}
		}
		if (!Misc.NullCheck(NowActiveUI) && NowActiveUI.IgnorPause)
		{
			flag = true;
		}
		if (!flag)
		{
			UI[] componentsInChildren = InvenUPUI.GetComponentsInChildren<UI>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].IgnorPause)
				{
					flag = true;
				}
			}
			foreach (UI item in NoneUICheckLIst)
			{
				if (item.gameObject.activeInHierarchy && item.IgnorPause)
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private void Update()
	{
		if (TimeMoneyText.text != SaveManager.NowData.TimeMoney.ToString())
		{
			TimeMoneyText.text = SaveManager.NowData.TimeMoney.ToString();
		}
		if ((Input.GetKeyDown(KeyCode.Escape) || (GamepadManager.PadOn && Input.GetKeyDown(GamepadManager.XBOX_B_KEY))) && !Input.GetMouseButton(0) && !MainOptionOut)
		{
			UICheck();
			if (!Misc.NullCheck(NowActiveUI) && !NowActiveUI.DisableBack)
			{
				BackButton();
			}
			else if (!PauseWindowOpenCheck())
			{
				if (PlayData.GameStarted && !SaveManager.NowData.ViewReti && !PlayData.StoryPart && PlayData.TempBattleTeam.AliveChars.Count == 1)
				{
					UnknownText component = InstantiateActive(inst.UnknownText).GetComponent<UnknownText>();
					StartCoroutine(component.NomalString(ScriptLocalization.System_Unknown.Reti));
					SaveManager.NowData.ViewReti = true;
				}
				else
				{
					if (GamepadManager.IsPad)
					{
						return;
					}
					InstantiateActiveAddressable(AR_PauseUI, AddressableLoadManager.ManageType.None);
				}
			}
		}
		if (BeforeUI.Count != 0 && !Misc.NullCheck(NowActiveUI))
		{
			if (!inst.Block.raycastTarget)
			{
				inst.Block.raycastTarget = true;
			}
		}
		else if (inst.Block.raycastTarget)
		{
			inst.Block.raycastTarget = false;
		}
		for (int i = 0; i < BeforeUI.Count; i++)
		{
			if (Misc.NullCheck(BeforeUI[i]))
			{
				BeforeUI.RemoveAt(i);
				i--;
			}
		}
		if (SceneManager.GetActiveScene().name == "Field" || SceneManager.GetActiveScene().name == "Battle")
		{
			if (GamepadManager.IsPad)
			{
				if (BattleSystem.instance == null && StageSystem.instance.enabled && FieldSystem.instance.Playercontrol.enabled && PartyInven.gameObject.activeInHierarchy)
				{
					if (!LayoutKey.gameObject.activeInHierarchy)
					{
						LayoutKey.SetActive(value: true);
					}
				}
				else if (LayoutKey.gameObject.activeInHierarchy)
				{
					LayoutKey.SetActive(value: false);
				}
			}
		}
		else
		{
			LayoutKey.SetActive(value: false);
		}
		for (int num = AllUI.Count - 1; num >= 0; num--)
		{
			if (Misc.NullCheck(AllUI[num]))
			{
				AllUI.RemoveAt(num);
			}
			else if (AllUI[num].gameObject.activeInHierarchy && !_TempactiveUIs.Contains(AllUI[num]))
			{
				_TempactiveUIs.Add(AllUI[num]);
			}
		}
		_TempactiveUIs.RemoveAll((UI v) => Misc.NullCheck(v) || !v.gameObject.activeInHierarchy);
		if (_TempactiveUIs.Count > 0)
		{
			_TempactiveUIs[_TempactiveUIs.Count - 1].InputKeyAction();
		}
	}

	public static void CharstatOpen()
	{
		if (PlayData.TSavedata.NowStageMapKey == "MonoMap1" || inst.CharstatUI.activeInHierarchy)
		{
			return;
		}
		if (FieldSystem.instance != null && FieldSystem.instance.ShareAllyWindow && BattleSystem.instance == null)
		{
			if (UnityEngine.Object.FindObjectOfType<RandomEventUI>() != null)
			{
				SetActiveUIForce(inst.CharstatUI.GetComponent<UI>());
				inst.CharstatUI.GetComponent<UI>().Destoryed = false;
				inst.CharstatUI.GetComponent<CharStatV4>().Init();
			}
		}
		else
		{
			SetActiveUIForce(inst.CharstatUI.GetComponent<UI>());
			inst.CharstatUI.GetComponent<UI>().Destoryed = false;
			inst.CharstatUI.GetComponent<CharStatV4>().Init();
		}
	}

	public static void CharstatClose()
	{
		inst.CharstatUI.transform.SetParent(inst.EventUnder.transform);
		inst.CharstatUI.GetComponent<UI>().Destoryed = true;
		inst.CharstatUI.SetActive(value: false);
		AllUI.Remove(inst.CharstatUI.GetComponent<UI>());
		UICheck();
	}

	public void HopemodeLevelDownUI()
	{
		InstantiateActiveAddressable(AR_HopeModeLevelDownUI, AddressableLoadManager.ManageType.Battle);
	}

	public static void CollectionsUIOpen()
	{
		InstantiateActiveAddressable(inst.AR_CollectionsUI, AddressableLoadManager.ManageType.Collection);
	}

	public static void UICheck()
	{
		for (int i = 0; i < BeforeUI.Count; i++)
		{
			if (Misc.NullCheck(BeforeUI[i]) || BeforeUI[i] == NowActiveUI || BeforeUI[i].Destoryed)
			{
				BeforeUI.RemoveAt(i);
				i--;
			}
		}
		if (Misc.NullCheck(NowActiveUI) || NowActiveUI.Destoryed)
		{
			NowActiveUI = null;
			if (WaitUi.Count != 0)
			{
				SetActiveUIForce(WaitUi.Dequeue());
			}
			if (BeforeUI.Count == 0)
			{
				if (Misc.NullCheck(NowActiveUI) && !Misc.NullCheck(inst.ActiveSlot) && inst.ActiveSlot.transform.childCount >= 1)
				{
					UI[] components = inst.ActiveSlot.transform.GetComponents<UI>();
					foreach (UI uI in components)
					{
						if (!uI.Destoryed && !uI.NonUICheck)
						{
							NowActiveUI = uI;
						}
					}
				}
				else if (Misc.NullCheck(NowActiveUI) && !Misc.NullCheck(inst.ActiveSlot) && inst.InvenUPUI.transform.childCount >= 1 && inst.InvenUPUI.transform.GetChild(0).GetComponent<UI>() != null)
				{
					NowActiveUI = inst.InvenUPUI.transform.GetChild(0).GetComponent<UI>();
				}
				return;
			}
			SetActiveUIForce(BeforeUI[BeforeUI.Count - 1]);
		}
		else if (!NowActiveUI.Destoryed)
		{
			SetActiveUIForce(NowActiveUI);
		}
		for (int k = 0; k < BeforeUI.Count; k++)
		{
			if (Misc.NullCheck(BeforeUI[k]) || BeforeUI[k] == NowActiveUI || BeforeUI[k].Destoryed)
			{
				BeforeUI.RemoveAt(k);
				k--;
			}
		}
	}

	public static void BackButton()
	{
		UI nowActiveUI = NowActiveUI;
		NowActiveUI.EscTigger();
		NowActiveUI.Delete();
		if (BeforeUI.Count != 0 && nowActiveUI == NowActiveUI)
		{
			SetActiveUIForce(BeforeUI[BeforeUI.Count - 1]);
			BeforeUI.RemoveAt(BeforeUI.Count - 1);
		}
	}

	public IEnumerator FadeSquare_In()
	{
		LoadingObejct.SetActive(value: false);
		Animator[] fadeAni = inst.FadeAni;
		for (int i = 0; i < fadeAni.Length; i++)
		{
			fadeAni[i].Play("In");
			yield return new WaitForSecondsRealtime(0.01f);
		}
		yield return new WaitForSecondsRealtime(0.5f);
		FadeSquareAniOb.SetActive(value: false);
		FadePlayerstop.enabled = false;
	}

	public IEnumerator FadeSquare_Out()
	{
		FadePlayerstop.enabled = true;
		FadeSquareAniOb.SetActive(value: true);
		Animator[] fadeAni = inst.FadeAni;
		for (int i = 0; i < fadeAni.Length; i++)
		{
			fadeAni[i].Play("Out");
			yield return new WaitForSecondsRealtime(0.01f);
		}
		yield return new WaitForSecondsRealtime(0.5f);
		LoadingObejct.SetActive(value: true);
	}

	public IEnumerator FadeWhite_In(float Speed = 1f)
	{
		FadeColorAni.speed = Speed;
		FadeColorAni.Play("FadeColor_White_In");
		yield return new WaitForSecondsRealtime(0.5f / Speed);
		FadePlayerstop.enabled = false;
	}

	public IEnumerator FadeWhite_Out(float Speed = 1f)
	{
		FadePlayerstop.enabled = true;
		FadeColorAni.speed = Speed;
		FadeColorAni.Play("FadeColor_White_Out");
		yield return new WaitForSecondsRealtime(0.5f / Speed);
	}

	public IEnumerator FadeBlack_In(float Speed = 1f)
	{
		FadeColorAni.speed = Speed;
		FadeColorAni.Play("FadeColor_Black_In");
		yield return new WaitForSecondsRealtime(0.5f / Speed);
		FadePlayerstop.enabled = false;
	}

	public IEnumerator FadeBlack_Out(float Speed = 1f)
	{
		FadePlayerstop.enabled = true;
		FadeColorAni.speed = Speed;
		FadeColorAni.Play("FadeColor_Black_Out");
		yield return new WaitForSecondsRealtime(0.5f / Speed);
	}

	public void ForceFadeIn()
	{
		FadeColorAni.Play("FadeColor_Black_In", 0, 1f);
		FadePlayerstop.enabled = false;
	}

	public void ForceFadeOut()
	{
		FadeColorAni.Play("FadeColor_Black_Out", 0, 1f);
		FadePlayerstop.enabled = true;
	}

	public static void NewUI(UI ui)
	{
		if (!Misc.NullCheck(NowActiveUI) && NowActiveUI != ui)
		{
			SetBefore(NowActiveUI);
			bool flag = false;
			foreach (UI item in BeforeUI)
			{
				if (item == NowActiveUI)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				BeforeUI.Add(NowActiveUI);
			}
		}
		SetActiveUIForce(ui);
	}

	public static void SetBefore(UI ui)
	{
		ui.transform.SetParent(inst.UISlot.transform);
	}

	public static void SetActiveUIForce(UI ui)
	{
		if (!(ui == null))
		{
			NowActiveUI = ui;
			if (!Misc.NullCheck(NowActiveUI.gameObject))
			{
				NowActiveUI.gameObject.SetActive(value: true);
			}
			if (ui.FadeUp)
			{
				NowActiveUI.transform.SetParent(inst.FadeUp.transform);
			}
			else if (ui.OnInven)
			{
				NowActiveUI.transform.SetParent(inst.InvenUPUI.transform);
			}
			else
			{
				NowActiveUI.transform.SetParent(inst.ActiveSlot.transform);
			}
			if (!AllUI.Contains(ui))
			{
				AllUI.Add(ui);
			}
		}
	}

	public static GameObject SetActiveUI(GameObject go)
	{
		UI component = go.GetComponent<UI>();
		if (component == null)
		{
			return go;
		}
		if (!AllUI.Contains(component))
		{
			AllUI.Add(component);
		}
		if (component.ActiveWait && (Misc.NullCheck(NowActiveUI) || NowActiveUI.ActiveWait) && !Misc.NullCheck(NowActiveUI))
		{
			WaitUi.Enqueue(component);
			go.SetActive(value: false);
			return go;
		}
		if (!component.NonUICheck)
		{
			NewUI(component);
		}
		if (component.FadeUp)
		{
			go.transform.SetParent(inst.FadeUp.transform);
		}
		else if (component.OnInven)
		{
			go.transform.SetParent(inst.InvenUPUI.transform);
		}
		if (component.NonUICheck)
		{
			NoneUICheckLIst.Add(component);
		}
		return go;
	}

	public static GameObject InstantiateActive(GameObject go)
	{
		return SetActiveUI(UnityEngine.Object.Instantiate(go, inst.ActiveSlot.transform));
	}

	public static GameObject InstantiateActiveAddressable(AssetReference go, AddressableLoadManager.ManageType MType)
	{
		return SetActiveUI(AddressableLoadManager.Instantiate(go, AddressableLoadManager.ManageType.Stage, inst.ActiveSlot.transform));
	}

	public static GameObject InstantiateActiveAddressable(string gopath, AddressableLoadManager.ManageType MType)
	{
		return SetActiveUI(AddressableLoadManager.Instantiate(gopath, MType, inst.ActiveSlot.transform));
	}

	public static void OpenOption()
	{
		SceneManager.LoadSceneAsync("MainOption", LoadSceneMode.Additive);
		MainOptionOut = true;
	}

	public static void DestroyAllUI()
	{
		List<UI> list = new List<UI>();
		list.AddRange(BeforeUI);
		list.AddRange(EventUI);
		list.AddRange(WaitUi);
		foreach (UI item in list)
		{
			if (!Misc.NullCheck(item))
			{
				item.SelfDestroy();
			}
		}
		if (NowActiveUI != null)
		{
			NowActiveUI.SelfDestroy();
		}
		inst.TextDialogue.Deactivate();
	}

	public static void CharacterNameEffect(string Char = "None")
	{
		if (FieldSystem.instance != null && Char == "Azar")
		{
			inst.TextDialogue.DialogueBox.sprite = inst.TextDialogue.DialogueBox_Normal;
			inst.TextDialogue.NameBack.GetComponent<Image>().enabled = true;
			inst.TextDialogue.NameBack.GetComponent<Image>().sprite = inst.TextDialogue.AzarNameBG;
			inst.TextDialogue.NameUnder.GetComponent<Image>().sprite = inst.TextDialogue.AzarUnderbar;
			inst.TextDialogue.NameUnder.GetComponent<Image>().enabled = true;
			inst.TextDialogue.Name.color = Color.white;
			inst.TextDialogue.Name.fontMaterial = inst.TextDialogue.NormalMat;
			inst.TextDialogue.Name.fontStyle = FontStyles.Normal;
		}
		else if (FieldSystem.instance != null && Char == "Lucy")
		{
			inst.TextDialogue.DialogueBox.sprite = inst.TextDialogue.DialogueBox_Normal;
			inst.TextDialogue.NameBack.GetComponent<Image>().enabled = true;
			inst.TextDialogue.NameBack.GetComponent<Image>().sprite = inst.TextDialogue.LucyNameBG;
			inst.TextDialogue.NameUnder.GetComponent<Image>().sprite = inst.TextDialogue.LucyUnderbar;
			inst.TextDialogue.NameUnder.GetComponent<Image>().enabled = true;
			inst.TextDialogue.Name.color = Color.white;
			inst.TextDialogue.Name.fontMaterial = inst.TextDialogue.NormalMat;
			inst.TextDialogue.Name.fontStyle = FontStyles.Normal;
		}
		else if (FieldSystem.instance != null && Char == "ProgramMaster")
		{
			inst.TextDialogue.NameBack.GetComponent<Image>().enabled = true;
			inst.TextDialogue.NameBack.GetComponent<Image>().sprite = inst.TextDialogue.MasterNameBG;
			inst.TextDialogue.NameUnder.GetComponent<Image>().sprite = inst.TextDialogue.MasterUnderbar;
			inst.TextDialogue.NameUnder.GetComponent<Image>().enabled = true;
			inst.TextDialogue.Name.color = Color.black;
			inst.TextDialogue.Name.fontMaterial = inst.TextDialogue.MasterMat;
			inst.TextDialogue.Name.fontStyle = FontStyles.Bold;
		}
		else
		{
			inst.TextDialogue.DialogueBox.sprite = inst.TextDialogue.DialogueBox_Normal;
			inst.TextDialogue.NameBack.GetComponent<Image>().enabled = true;
			inst.TextDialogue.NameBack.GetComponent<Image>().sprite = inst.TextDialogue.DefaultNameBG;
			inst.TextDialogue.NameUnder.GetComponent<Image>().sprite = inst.TextDialogue.DefaultUnderbar;
			inst.TextDialogue.NameUnder.GetComponent<Image>().enabled = true;
			inst.TextDialogue.Name.color = Color.white;
			inst.TextDialogue.Name.fontMaterial = inst.TextDialogue.NormalMat;
			inst.TextDialogue.Name.fontStyle = FontStyles.Normal;
		}
		inst.TextDialogue.DialogueBox.SetNativeSize();
		inst.TextDialogue.NameUnder.GetComponent<Image>().SetNativeSize();
	}

	public void CallSkipNotice(float delay = 0f)
	{
		StartCoroutine(Co_CallSkipNotice(delay));
	}

	public void CallSkipNotice(GameObject obj, float delay = 0f)
	{
		StartCoroutine(Co_CallSkipNotice(obj));
	}

	private IEnumerator Co_CallSkipNotice(float delay)
	{
		yield return new WaitForSeconds(delay);
		AddressableLoadManager.Instantiate("Assets/UI/SkipNotice/SkipNotice.prefab", AddressableLoadManager.ManageType.Stage, FadeUp.transform);
	}

	private IEnumerator Co_CallSkipNotice(GameObject obj, float delay = 0f)
	{
		yield return new WaitUntil(() => Misc.NullCheck(obj));
		yield return new WaitForSeconds(delay);
		AddressableLoadManager.Instantiate("Assets/UI/SkipNotice/SkipNotice.prefab", AddressableLoadManager.ManageType.Stage, FadeUp.transform);
	}

	public void CallChallengeClearUI(string key, EClear clear)
	{
		StartCoroutine(Co_CallChallengeClearUI(key, clear));
	}

	private IEnumerator Co_CallChallengeClearUI(string key, EClear clear)
	{
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		InstantiateActiveAddressable(AR_ChallengeClearUI, AddressableLoadManager.ManageType.Battle).GetComponent<ChallengeClearUI>().Init(key, clear);
	}

	public void CallChallengeClearUI(GDESpecialRuleData data, EClear clear)
	{
		StartCoroutine(Co_CallChallengeClearUI(data.Key, clear));
	}

	public static KeyCode GetKeyValue(KeyCode key)
	{
		int result = (int)key;
		if (SaveManager.NowData.GameOptions.PlayerMainKey != null && SaveManager.NowData.GameOptions.PlayerMainKey.Count != 0)
		{
			List<int> playerMainKey = SaveManager.NowData.GameOptions.PlayerMainKey;
			List<int> playerSubKey = SaveManager.NowData.GameOptions.PlayerSubKey;
			switch (key)
			{
			case KeyCode.W:
				result = playerMainKey[0];
				break;
			case KeyCode.S:
				result = playerMainKey[1];
				break;
			case KeyCode.A:
				result = playerMainKey[2];
				break;
			case KeyCode.D:
				result = playerMainKey[3];
				break;
			case KeyCode.Space:
				result = playerMainKey[4];
				break;
			case KeyCode.E:
				result = playerMainKey[5];
				break;
			case KeyCode.LeftShift:
				result = playerMainKey[6];
				break;
			case KeyCode.M:
				result = playerMainKey[7];
				break;
			case KeyCode.Tab:
				result = playerMainKey[8];
				break;
			case KeyCode.Q:
				result = playerMainKey[9];
				break;
			case KeyCode.F1:
				result = playerMainKey[10];
				break;
			case KeyCode.F2:
				result = playerMainKey[11];
				break;
			case KeyCode.F3:
				result = playerMainKey[12];
				break;
			case KeyCode.F4:
				result = playerMainKey[13];
				break;
			case KeyCode.Alpha1:
				result = playerMainKey[14];
				break;
			case KeyCode.Alpha2:
				result = playerMainKey[15];
				break;
			case KeyCode.Alpha3:
				result = playerMainKey[16];
				break;
			case KeyCode.Alpha4:
				result = playerMainKey[17];
				break;
			case KeyCode.Alpha5:
				result = playerMainKey[18];
				break;
			case KeyCode.Alpha6:
				result = playerMainKey[19];
				break;
			case KeyCode.Alpha7:
				result = playerMainKey[20];
				break;
			case KeyCode.Alpha8:
				result = playerMainKey[21];
				break;
			case KeyCode.Alpha9:
				result = playerMainKey[22];
				break;
			case KeyCode.Alpha0:
				result = playerMainKey[23];
				break;
			case KeyCode.LeftControl:
				result = playerMainKey[24];
				break;
			case KeyCode.Escape:
				result = playerMainKey[25];
				break;
			case KeyCode.R:
				result = playerMainKey[26];
				break;
			case KeyCode.UpArrow:
				result = playerSubKey[0];
				break;
			case KeyCode.DownArrow:
				result = playerSubKey[1];
				break;
			case KeyCode.LeftArrow:
				result = playerSubKey[2];
				break;
			case KeyCode.RightArrow:
				result = playerSubKey[3];
				break;
			}
		}
		return (KeyCode)result;
	}
}

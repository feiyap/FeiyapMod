using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrueEndCreditUI : UI
{
	public GameObject CamEffectObj;

	public GameObject SponsorObj;

	public TextMeshProUGUI TMP_Belong;

	public TextMeshProUGUI TMP_Name;

	public List<TextMeshProUGUI> TMP_SponsorList;

	public float _staffDelay;

	public float _sponsorDelay;

	public float _lastDelay;

	public float _caretDelay;

	public CanvasGroup Alpha;

	public Image AlfineLogoImage;

	public Image ChronoArkLogoImage;

	public Image MaxGuageImage;

	public Image GuageImage;

	public TextMeshProUGUI TMP_GuagePercent;

	public TextMeshProUGUI TMP_Desc;

	public TMP_Count _tmpCount;

	private float _maxWidth;

	public int _maxGuage = 24;

	public int _nowRatio;

	private float _increase;

	private int _printingCheckIndex;

	public GameObject PointObj;

	public TextMeshProUGUI TMP_ProgressTitle;

	public CanvasGroup ProgressAlpha;

	public TextMeshProUGUI TMP_LastText;

	public Image FadeImage;

	public CanvasGroup SponsorAlpha;

	public TextMeshProUGUI TMP_Process;

	private List<string> DescList = new List<string>();

	private List<int> DescNumList = new List<int>();

	private List<string> DosList = new List<string>();

	private int DosIndex;

	[Header("Credit List")]
	[TextArea]
	public List<string> Staffs;

	[TextArea]
	public List<string> SpecialThanks;

	[TextArea]
	public List<string> Backers1;

	[TextArea]
	public List<string> Backers2;

	[TextArea]
	public List<string> Backers3;

	[TextArea]
	public List<string> Backers4;

	[TextArea]
	public List<string> ItemBackers;

	[TextArea]
	public List<string> EtcBackers;

	private string _caret = "_";

	private IEnumerator CoCaret;

	private bool fade;

	private bool _isCaretDelay;

	private IEnumerator CoInit;

	public GameObject NoticeObj;

	private PadLayout NoticeLayout;

	public Button SkipApplyBtn;

	public Button SkipCancelBtn;

	private bool _isStop;

	public override void Start()
	{
		base.Start();
		if (!PlayData.TSavedata.IsReplay && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[36]);
		}
		_maxWidth = MaxGuageImage.rectTransform.sizeDelta.x;
		MasterAudio.FadeBusToVolume("Underbar", 1f, 0.1f);
		MasterAudio.PlaySound("TrueEndCredit_BGM");
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc1);
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc2);
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc3);
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc6);
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc7);
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc8);
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc4);
		DescList.Add(ScriptLocalization.UI_TrueEndCredits.Desc5);
		DescNumList.Add(599);
		DescNumList.Add(602);
		DescNumList.Add(1412);
		DescNumList.Add(244);
		DescNumList.Add(599);
		DescNumList.Add(599);
		DescNumList.Add(599);
		DescNumList.Add(599);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos1);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos2);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos3);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos6);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos7);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos8);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos9);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos10);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos11);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos12);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos4);
		DosList.Add(ScriptLocalization.UI_TrueEndCredits.Dos5);
		if (PlayData.TSavedata.IsReplay)
		{
			DontDestroy = false;
		}
		TMP_Process.text = "";
		CoInit = Init();
		StartCoroutine(CoInit);
	}

	private IEnumerator Co_Count()
	{
		for (int i = 0; i < DescList.Count; i++)
		{
			TMP_Desc.text = DescList[i];
			_tmpCount._maxNum = DescNumList[i];
			_tmpCount._nowNum = 0;
			if (i >= 2 && i <= 6)
			{
				_tmpCount._delay = 0.008f;
			}
			else
			{
				_tmpCount._delay = 0.02f;
			}
			yield return StartCoroutine(_tmpCount.Co_CountUp());
			TMP_Process.text += DosText();
			if (i == 7)
			{
				yield return new WaitForSeconds(1f);
				TMP_Process.text += DosText();
				yield return new WaitForSeconds(1f);
				TMP_Process.text += DosText();
			}
		}
	}

	private string DosText()
	{
		string text = "";
		if (DosIndex >= DosList.Count)
		{
			return text;
		}
		text = text + "\n" + DosList[DosIndex];
		DosIndex++;
		return text;
	}

	private void SetGuage(int ratio)
	{
		StartCoroutine(Co_SetGuage(ratio));
	}

	private IEnumerator Co_SetGuage(int ratio)
	{
		bool increaseEnd = false;
		DOTween.To(delegate(float x)
		{
			_increase = x;
		}, _increase, _maxWidth / (float)_maxGuage * (float)ratio, 0.5f).OnComplete(delegate
		{
			increaseEnd = true;
		});
		GuageImage.rectTransform.DOSizeDelta(new Vector2(_maxWidth / (float)_maxGuage * (float)ratio, GuageImage.rectTransform.sizeDelta.y), 0.5f);
		while (!increaseEnd)
		{
			TMP_GuagePercent.text = $"{Misc.NumToPer(_maxWidth, _increase):F0}" + "<size=40>%</size>";
			yield return null;
		}
	}

	private IEnumerator Init()
	{
		TMP_Belong.text = "";
		TMP_Name.text = "";
		bool gameLogoEnd = false;
		ChronoArkLogoImage.DOFade(1f, 2f).OnComplete(delegate
		{
			ChronoArkLogoImage.DOFade(0f, 2f).SetDelay(2f).OnComplete(delegate
			{
				gameLogoEnd = true;
			});
		});
		yield return new WaitUntil(() => gameLogoEnd);
		ProgressAlpha.DOFade(1f, 0.2f);
		yield return new WaitForSeconds(0.25f);
		StartCoroutine(Co_Count());
		CoCaret = Co_Caret();
		StartCoroutine(CoCaret);
		TMP_Belong.text = "Staff";
		TMP_Process.text += DosText();
		for (int i = 0; i < Staffs.Count; i++)
		{
			_isCaretDelay = true;
			if (i >= 10)
			{
				TMP_Belong.text = "PLAYISM";
			}
			switch (i)
			{
			case 8:
				TMP_Name.lineSpacing = -8f;
				break;
			case 4:
				TMP_Name.lineSpacing = -4f;
				break;
			default:
				TMP_Name.lineSpacing = 0f;
				break;
			}
			if (i == 7)
			{
				TMP_Belong.text = "Assistance";
			}
			switch (i)
			{
			case 3:
				TMP_Name.fontSize = 55f;
				break;
			case 4:
				TMP_Name.fontSize = 54f;
				break;
			case 5:
				TMP_Name.fontSize = 61f;
				break;
			case 8:
				TMP_Name.fontSize = 44f;
				break;
			default:
				TMP_Name.fontSize = 70f;
				break;
			}
			MasterAudio.PlaySound("CraditTyping(Loop)");
			yield return StartCoroutine(Co_Printing(TMP_Name, Staffs[i], _staffDelay, soundDelay: true, soundStop: true));
			_nowRatio++;
			SetGuage(_nowRatio);
		}
		TMP_Name.gameObject.SetActive(value: false);
		SponsorObj.SetActive(value: true);
		List<List<string>> list = new List<List<string>>();
		list.Add(SpecialThanks);
		list.Add(Backers1);
		list.Add(Backers2);
		list.Add(Backers3);
		list.Add(Backers4);
		list.Add(ItemBackers);
		list.Add(EtcBackers);
		int index = 0;
		List<IEnumerator> CoCaretBlinkingList = new List<IEnumerator>();
		foreach (List<string> i2 in list)
		{
			_isCaretDelay = true;
			SponsorAlpha.alpha = 1f;
			foreach (TextMeshProUGUI tMP_Sponsor in TMP_SponsorList)
			{
				tMP_Sponsor.text = "";
				tMP_Sponsor.gameObject.SetActive(value: false);
			}
			_printingCheckIndex = 0;
			MasterAudio.PlaySound("CraditTyping(Loop)");
			switch (index)
			{
			case 0:
				TMP_Belong.text = "Special Thanks";
				break;
			case 1:
				TMP_Belong.text = "Backers";
				break;
			case 5:
				TMP_Belong.text = "Item Backers";
				break;
			case 6:
				TMP_Belong.text = "Backers";
				break;
			}
			if (index >= 6)
			{
				TMP_SponsorList[0].gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			}
			index++;
			_nowRatio++;
			SetGuage(_nowRatio);
			for (int num = 0; num < i2.Count; num++)
			{
				TMP_SponsorList[num].gameObject.SetActive(value: true);
			}
			for (int num2 = 0; num2 < i2.Count; num2++)
			{
				StartCoroutine(Co_Printing(TMP_SponsorList[num2], i2[num2], _sponsorDelay, soundDelay: false, soundStop: false, checkPrintingEnd: true));
				CoCaretBlinkingList.Add(Co_CaretBlinking(TMP_SponsorList[num2]));
			}
			do
			{
				yield return null;
			}
			while (_printingCheckIndex != i2.Count);
			MasterAudio.StopAllOfSound("CraditTyping(Loop)");
			CoCaretBlinkingList.ForEach(delegate(IEnumerator v)
			{
				StartCoroutine(v);
			});
			yield return new WaitForSeconds(2f);
			yield return new WaitForSeconds(1.2f);
			CoCaretBlinkingList.ForEach(delegate(IEnumerator v)
			{
				StopCoroutine(v);
			});
			CoCaretBlinkingList.Clear();
		}
		StopCoroutine(CoCaret);
		CoCaret = null;
		bool logoEnd = false;
		Alpha.DOFade(0f, 1.5f).OnComplete(delegate
		{
			_nowRatio++;
			SetGuage(_nowRatio);
			TMP_ProgressTitle.text = "COMPLETE.";
			PointObj.SetActive(value: false);
			AlfineLogoImage.DOFade(1f, 1f).OnComplete(delegate
			{
				TMP_Process.text += DosText();
				AlfineLogoImage.DOFade(0f, 2f).SetDelay(1f).OnComplete(delegate
				{
					logoEnd = true;
				});
			});
		});
		yield return new WaitUntil(() => logoEnd);
		ProgressAlpha.DOFade(0f, 1.5f);
		yield return new WaitForSeconds(2f);
		TMP_LastText.text = "";
		TMP_LastText.gameObject.SetActive(value: true);
		MasterAudio.PlaySound("CraditTyping(Loop)");
		_caret = " <color=#00000000>_</color>";
		fade = true;
		CoCaret = Co_Caret();
		StartCoroutine(CoCaret);
		yield return StartCoroutine(Co_Printing(TMP_LastText, ScriptLocalization.UI_TrueEndCredits.LastDesc1, _lastDelay, soundDelay: false, soundStop: true, checkPrintingEnd: true, caretOn: false));
		IEnumerator CoBlink = Co_CaretBlinking(TMP_LastText);
		StartCoroutine(CoBlink);
		bool textEnd1 = false;
		TMP_LastText.DOFade(0f, 1.5f).SetDelay(2f).OnComplete(delegate
		{
			StopCoroutine(CoBlink);
			CoBlink = null;
			StopCoroutine(CoCaret);
			textEnd1 = true;
			TMP_LastText.text = "";
			TMP_LastText.DOFade(1f, 0.1f);
		});
		yield return new WaitUntil(() => textEnd1);
		yield return new WaitForSeconds(0.1f);
		MasterAudio.PlaySound("CraditTyping(Loop)");
		StartCoroutine(CoCaret);
		yield return StartCoroutine(Co_Printing(TMP_LastText, ScriptLocalization.UI_TrueEndCredits.LastDesc2, _lastDelay, soundDelay: true, soundStop: true, checkPrintingEnd: true, caretOn: false));
		yield return new WaitForSeconds(0.3f);
		MasterAudio.FadeBusToVolume("Underbar", 0f, 0.1f);
		yield return StartCoroutine(Co_CountDelay(3));
		FadeImage.gameObject.SetActive(value: true);
		FadeImage.DOFade(1f, 3.5f);
		yield return StartCoroutine(Co_CountDelay(2));
		yield return StartCoroutine(Co_CountDelay(1));
		yield return new WaitForSeconds(5f);
		SelfDestroy();
	}

	private IEnumerator Co_CountDelay(int num)
	{
		TMP_LastText.text += num;
		for (int i = 0; i < 3; i++)
		{
			yield return new WaitForSeconds(0.6f);
			TMP_LastText.text += ".";
		}
	}

	private void Update()
	{
		if (GamepadManager.IsPad && !NoticeObj.activeSelf)
		{
			GamepadManager.IsLayoutMode = false;
			GamepadManager.LayoutStop = true;
		}
		if ((!Input.GetKeyDown(KeyCode.Escape) && !Input.GetKeyDown(GamepadManager.XBOX_B_KEY)) || _isStop || PlayData.TSavedata.IsReplay)
		{
			return;
		}
		if (NoticeObj.activeSelf)
		{
			CloseNotice();
			return;
		}
		NoticeObj.SetActive(value: true);
		if (NoticeLayout == null)
		{
			GamepadManager.ListClear();
			NoticeLayout = new PadLayout
			{
				ColumnNum = 2,
				UseBox = false,
				Size = new Vector2(330f, 82f),
				CanChangeLayout = false,
				LayoutType = typeof(TrueEndCreditUI),
				TargetType = typeof(Button)
			};
			NoticeLayout.Targets.Add(SkipApplyBtn.GetComponent<RectTransform>());
			NoticeLayout.Targets.Add(SkipCancelBtn.GetComponent<RectTransform>());
			GamepadManager.Add(NoticeLayout);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.LayoutStop = false;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(NoticeLayout, IndexChange: true);
		}
	}

	public void Skip()
	{
		_isStop = true;
		MasterAudio.StopBus("StoryBGM");
		MasterAudio.StopAllOfSound("CraditTyping(Loop)");
		MasterAudio.FadeBusToVolume("Underbar", 0f, 0.1f);
		StopCoroutine(CoInit);
	}

	public void CloseNotice()
	{
		NoticeObj.SetActive(value: false);
		NoticeLayout = null;
		if (GamepadManager.IsPad)
		{
			GamepadManager.Remove(NoticeLayout);
		}
	}

	public override void SelfDestroy()
	{
		StartCoroutine(Co_SelfDestroy());
	}

	private IEnumerator Co_SelfDestroy()
	{
		CamEffectObj.SetActive(value: false);
		if (!PlayData.TSavedata.IsReplay)
		{
			ResultUI component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ResultUI, AddressableLoadManager.ManageType.EachStage).GetComponent<ResultUI>();
			StartCoroutine(UIManager.inst.FadeBlack_In(99f));
			if (SaveManager.NowData.storydata.MainStoryProgress == 8)
			{
				SaveManager.NowData.storydata.MainStoryProgress = 9;
			}
			component.Etype = EEndingType.TrueEnd;
			PlayData.TSavedata.IsResult = false;
			FadeImage.color = Color.black;
			FadeUp = false;
			yield return new WaitUntil(() => PlayData.TSavedata.IsResult);
			yield return UIManager.inst.FadeBlack_Out(99f);
			yield return new WaitForSeconds(5f);
		}
		if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode || PlayData.TSavedata.IsReplay)
		{
			Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_Phoenix);
			string path = "Assets/Dialogical/Dialogues/Story_Lucy_TrueEnd_After.asset";
			if (charData.FriendshipLV == 4)
			{
				path = "Assets/Dialogical/Dialogues/Story_Lucy_TrueEnd_After_B.asset";
			}
			SaveManager.DialoguePlay(AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.Stage));
		}
		else
		{
			SaveManager.savemanager.Save();
			SaveManager.DeleteOneSave();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSave = new TempSaveData();
			PauseWindow.ReturnToMainDel();
		}
		GamepadManager.LayoutStop = false;
		base.SelfDestroy();
	}

	private IEnumerator Co_Caret()
	{
		while (true)
		{
			if (_isCaretDelay)
			{
				_isCaretDelay = false;
				_caret = " <color=#00000000>_</color>";
				fade = true;
				yield return new WaitForSeconds(_caretDelay);
			}
			MasterAudio.PlaySound("CraditTyping_Underbar");
			if (fade)
			{
				_caret = " <color=#000000FF>_</color>";
				fade = false;
			}
			else
			{
				_caret = " <color=#00000000>_</color>";
				fade = true;
			}
			yield return new WaitForSeconds(0.5f);
		}
	}

	private IEnumerator Co_Printing(TextMeshProUGUI text, string desc, float delay, bool soundDelay = false, bool soundStop = false, bool checkPrintingEnd = false, bool caretOn = true)
	{
		int textIndex = 0;
		text.text = "";
		string saveText = "";
		_ = caretOn;
		while (textIndex < desc.Length)
		{
			if (desc.IndexOf('<', textIndex) == textIndex && desc.IndexOf('>', textIndex) != -1)
			{
				string[] separator = new string[2] { "<", ">" };
				string text2 = desc;
				if (textIndex != 0)
				{
					text2 = desc.Replace(desc.Remove(textIndex), "");
				}
				string[] array = text2.Split(separator, 3, StringSplitOptions.None);
				saveText = saveText.Insert(textIndex, "<" + array[1] + ">");
				textIndex += array[1].Length + 2;
			}
			saveText += desc[textIndex];
			if (soundDelay && desc[textIndex] == '\n')
			{
				MasterAudio.StopAllOfSound("CraditTyping(Loop)");
				yield return new WaitForSeconds(0.1f);
				MasterAudio.PlaySound("CraditTyping(Loop)");
			}
			string text3 = saveText + _caret;
			text.text = text3.Replace("\r", "");
			textIndex++;
			if (saveText == desc)
			{
				break;
			}
			yield return new WaitForSeconds(delay);
		}
		if (soundStop)
		{
			MasterAudio.StopAllOfSound("CraditTyping(Loop)");
		}
		if (checkPrintingEnd)
		{
			_printingCheckIndex++;
			saveText = text.text.Replace(" <color=#000000FF>_</color>", "");
			saveText = saveText.Replace(" <color=#00000000>_</color>", "");
			text.text = saveText + " <color=#00000000>_</color>";
		}
		else
		{
			IEnumerator _coBlink = Co_CaretBlinking(text);
			StartCoroutine(_coBlink);
			yield return new WaitForSeconds(3.215f);
			StopCoroutine(_coBlink);
		}
	}

	private IEnumerator Co_CaretBlinking(TextMeshProUGUI text)
	{
		string saveText = text.text.Replace(" <color=#000000FF>_</color>", "");
		saveText = saveText.Replace(" <color=#00000000>_</color>", "");
		while (true)
		{
			text.text = saveText + _caret;
			yield return null;
		}
	}
}

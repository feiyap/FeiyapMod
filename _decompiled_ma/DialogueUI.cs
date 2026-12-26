using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DG.Tweening;
using DarkTonic.MasterAudio;
using Dialogical;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
	private Vector3 NextIconPosSet = new Vector3(15f, 15f);

	public GameObject ChoiceObject;

	public Transform ChoiceLIst;

	public PlayerStop DialoguePlayerStop;

	private TMP_Text m_TextComponent;

	public TextMeshProUGUI MainText;

	private TextMeshProUGUI NowUseText;

	public int TextIndex;

	public string MaxText;

	public bool IsBattle;

	public bool UseChoice;

	public bool NowPrinting;

	private bool IsPause;

	public bool FastText;

	public bool ChoiceStart;

	public bool TextStart;

	public bool FieldState;

	public bool NoSkip;

	public GameObject NextIcon;

	public GameObject FaceObject;

	public Image Face;

	[HideInInspector]
	public Image NowUseStanding;

	public Image Standing1;

	public Image Standing2;

	public Image BG;

	public Image BG2;

	public Sprite Alpha;

	public Animator StandingAni;

	private bool StandingNum;

	public TextMeshProUGUI Name;

	public GameObject NameBack;

	public GameObject NameUnder;

	public Animator DialogueAni;

	public EventSounds EveSound;

	public Dialogue _currentDialogue;

	private List<ConversationOption> _currentNodeOptions = new List<ConversationOption>();

	public Image BackgroundImage;

	public Animator FlashEffect;

	public Animator ChoiceAni;

	public int OptionSelect;

	public bool KeyDelayB;

	public bool DelayTimeUse;

	public float DelayTimeChange;

	public Shake StandingShake;

	public Shake WindowShake;

	public string TextBoxSound;

	public Animator BackgroundCutsceneAni;

	public Animator BackgroundCutsceneAni2;

	public GameObject CutBlack;

	private Sprite BeforeStanding;

	public Animator EvidenceAni;

	public Image Evidencesprite;

	public MovingCutScene MovingCutsc;

	public bool IsUseing;

	public string SaveText;

	public bool GlitchText;

	public string GlitchTextString;

	public TextMeshProUGUI DebugText;

	public bool DebugToggle;

	public bool SkipButtonToggle;

	private bool PadDelay;

	public Sprite AzarBar;

	public Sprite AzarUnderbar;

	public Sprite AzarNameBG;

	public Sprite LucyBar;

	public Sprite LucyUnderbar;

	public Sprite LucyNameBG;

	public Sprite MasterNameBG;

	public Sprite MasterUnderbar;

	public Sprite DefaultUnderbar;

	public Sprite DefaultNameBG;

	public Material NormalMat;

	public Material MasterMat;

	public GameObject SkipIcon;

	public Image DialogueBox;

	public Sprite DialogueBox_Normal;

	public Sprite DialogueBox_Master;

	public GameObject FastButtonUI;

	private IEnumerator NowEventco;

	private Dictionary<string, Sprite> LoadStandingDic = new Dictionary<string, Sprite>();

	private char[] glitchchar = new char[9] { '&', '%', '#', '$', '@', '€', '*', '±', '§' };

	private List<int> glitchSelectCharnum = new List<int>();

	private bool UseAutoTimer;

	private string beforetext;

	public List<ChoiceButton> OptionButtons
	{
		get
		{
			if (UseChoice)
			{
				List<ChoiceButton> list = ChoiceLIst.GetComponentsInChildren<ChoiceButton>().ToList();
				for (int i = 0; i < list.Count; i++)
				{
					list[i].MyNum = i;
				}
				return list;
			}
			return null;
		}
	}

	private void Start()
	{
	}

	public void Init()
	{
		m_TextComponent = MainText.GetComponent<TMP_Text>();
		Dialogue.ConversationStartedStatic = (Action)Delegate.Combine(Dialogue.ConversationStartedStatic, new Action(Activate));
		Dialogue.ConversationOverStatic = (Action)Delegate.Combine(Dialogue.ConversationOverStatic, new Action(Deactivate));
		Dialogue.NextConversationNodeStatic = (Action)Delegate.Combine(Dialogue.NextConversationNodeStatic, new Action(DialogueNodeSet));
	}

	private void OnDestroy()
	{
		Dialogue.ConversationStartedStatic = (Action)Delegate.Remove(Dialogue.ConversationStartedStatic, new Action(Activate));
		Dialogue.ConversationOverStatic = (Action)Delegate.Remove(Dialogue.ConversationOverStatic, new Action(Deactivate));
		Dialogue.NextConversationNodeStatic = (Action)Delegate.Remove(Dialogue.NextConversationNodeStatic, new Action(DialogueNodeSet));
	}

	public IEnumerator KeyDelay()
	{
		yield return new WaitForSecondsRealtime(0.05f);
		KeyDelayB = false;
	}

	public void SkipButtonClick()
	{
		SkipButtonToggle = !SkipButtonToggle;
	}

	private void Update()
	{
		if (UseAutoTimer && SkipButtonToggle)
		{
			SkipButtonToggle = false;
		}
		if (FastButtonUI.activeSelf && UseAutoTimer)
		{
			FastButtonUI.SetActive(value: false);
		}
		else if (!FastButtonUI.activeSelf && !UseAutoTimer)
		{
			FastButtonUI.SetActive(value: true);
		}
		SkipIcon.SetActive(SkipButtonToggle && UIManager.GetIsdialogue);
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.LeftControl))
			{
				SkipButtonClick();
			}
			else if (Input.anyKeyDown)
			{
				SkipButtonToggle = false;
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]))
			{
				SkipButtonToggle = false;
			}
			if (Input.GetKeyDown(KeyCode.LeftControl))
			{
				SkipButtonClick();
			}
		}
		if (GamepadManager.PadOn)
		{
			if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
			{
				SkipButtonToggle = false;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
			{
				SkipButtonClick();
			}
		}
		if (!UIManager.GetIsdialogue || !TextStart || IsPause || !DialogueAni.GetBool("On"))
		{
			return;
		}
		if (SaveManager.savemanager._DebugMode)
		{
			if (Input.GetKeyDown(KeyCode.BackQuote))
			{
				DebugToggle = !DebugToggle;
			}
			if (DebugToggle)
			{
				DebugText.gameObject.SetActive(value: true);
			}
			else
			{
				DebugText.gameObject.SetActive(value: false);
			}
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E)) && !KeyDelayB)
			{
				NextClick();
				if (UseChoice && ChoiceStart)
				{
					OptionButtons[OptionSelect].CallOption();
				}
			}
		}
		else if ((Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5])) && !KeyDelayB)
		{
			NextClick();
			if (UseChoice && ChoiceStart)
			{
				OptionButtons[OptionSelect].CallOption();
			}
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) && !KeyDelayB)
		{
			NextClick();
			if (UseChoice && ChoiceStart)
			{
				OptionButtons[OptionSelect].CallOption();
			}
		}
		if (SkipButtonToggle && !KeyDelayB && !UseAutoTimer)
		{
			NextClick(skipbutton: true);
		}
		if (!UseChoice || !ChoiceStart)
		{
			return;
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
			{
				OptionSelect--;
				if (OptionSelect < 0)
				{
					OptionSelect = OptionButtons.Count - 1;
				}
				OptionKeySelect(OptionSelect);
				MasterAudio.PlaySound("SE_ClickButton");
			}
			if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
			{
				OptionSelect++;
				if (OptionSelect >= OptionButtons.Count)
				{
					OptionSelect = 0;
				}
				OptionKeySelect(OptionSelect);
				MasterAudio.PlaySound("SE_ClickButton");
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]))
			{
				OptionSelect--;
				if (OptionSelect < 0)
				{
					OptionSelect = OptionButtons.Count - 1;
				}
				OptionKeySelect(OptionSelect);
				MasterAudio.PlaySound("SE_ClickButton");
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]))
			{
				OptionSelect++;
				if (OptionSelect >= OptionButtons.Count)
				{
					OptionSelect = 0;
				}
				OptionKeySelect(OptionSelect);
				MasterAudio.PlaySound("SE_ClickButton");
			}
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_UP) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_UP))
		{
			OptionSelect--;
			if (OptionSelect < 0)
			{
				OptionSelect = OptionButtons.Count - 1;
			}
			OptionKeySelect(OptionSelect);
			MasterAudio.PlaySound("SE_ClickButton");
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_DOWN) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_DOWN))
		{
			OptionSelect++;
			if (OptionSelect >= OptionButtons.Count)
			{
				OptionSelect = 0;
			}
			OptionKeySelect(OptionSelect);
			MasterAudio.PlaySound("SE_ClickButton");
		}
	}

	public void FixedUpdate()
	{
		if (UIManager.GetIsdialogue && NowUseText != null)
		{
			if (GlitchText)
			{
				NowUseText.text = GlitchTextString;
			}
			else
			{
				NowUseText.text = SaveText;
			}
		}
	}

	public IEnumerator GlitchChar(float Delay, int CharNum)
	{
		while (true)
		{
			if (GlitchTextString.Length != 0)
			{
				string TempString = GlitchTextString;
				TempString = TempString.Replace(" ", "");
				TempString = TempString.Replace("\n", "");
				TempString = TempString.Replace(".", "");
				glitchSelectCharnum.Clear();
				for (int i = 0; i < CharNum; i++)
				{
					glitchSelectCharnum.Add(UnityEngine.Random.Range(0, TempString.Length));
				}
				if (!GlitchText)
				{
					break;
				}
				float Timer = 0f;
				bool flag;
				do
				{
					yield return new WaitForSecondsRealtime(0.02f);
					flag = false;
					for (int j = 0; j < CharNum; j++)
					{
						int num = UnityEngine.Random.Range(0, glitchchar.Length);
						if (TempString.Length < glitchSelectCharnum[j] - 1)
						{
							flag = true;
							break;
						}
						GlitchTextString = GlitchTextString.Replace(TempString[glitchSelectCharnum[j]], glitchchar[num]);
						Timer += Time.deltaTime;
						if (Timer >= Delay)
						{
							flag = true;
							break;
						}
					}
				}
				while (!flag);
				GlitchTextString = SaveText;
				yield return new WaitForFixedUpdate();
				StartCoroutine(GlitchChar(Delay, CharNum));
				break;
			}
			if (GlitchText)
			{
				yield return new WaitForFixedUpdate();
				continue;
			}
			break;
		}
	}

	public IEnumerator AutoTimer(float Time)
	{
		yield return new WaitForSecondsRealtime(Time);
		_currentDialogue.CallOption(_currentNodeOptions[0]);
	}

	public IEnumerator Printing()
	{
		float delay = 0.018f;
		WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();
		float Next = Time.time;
		DelayTimeUse = false;
		GlitchText = false;
		UseAutoTimer = false;
		while (MaxText != SaveText && TextIndex != -1)
		{
			NowPrinting = true;
			if (Time.time >= Next)
			{
				bool flag;
				do
				{
					flag = true;
					if (MaxText.IndexOf('<', TextIndex) == TextIndex && MaxText.IndexOf('>', TextIndex) != -1)
					{
						string[] separator = new string[2] { "<", ">" };
						string text = MaxText;
						if (TextIndex != 0)
						{
							text = MaxText.Replace(MaxText.Remove(TextIndex), "");
						}
						string[] array = text.Split(separator, 3, StringSplitOptions.None);
						SaveText = SaveText.Insert(TextIndex, "<" + array[1] + ">");
						TextIndex += array[1].Length + 2;
						flag = false;
					}
					if (MaxText.IndexOf('[', TextIndex) != TextIndex || MaxText.IndexOf(']', TextIndex) == -1)
					{
						continue;
					}
					string[] separator2 = new string[2] { "[", "]" };
					string text2 = MaxText;
					if (TextIndex != 0)
					{
						text2 = MaxText.Replace(MaxText.Remove(TextIndex), "");
					}
					string[] array2 = text2.Split(separator2, 4, StringSplitOptions.None);
					string Commend = array2[1];
					if (Commend[0] == 't')
					{
						char[] separator3 = new char[2] { 't', ']' };
						string[] array3 = Commend.Split(separator3, 3);
						yield return new WaitForSecondsRealtime(float.Parse(array3[1], CultureInfo.InvariantCulture));
					}
					if (Commend[0] == '&')
					{
						char[] separator4 = new char[2] { '&', ']' };
						MasterAudio.PlaySound(Commend.Split(separator4, 3)[1]);
					}
					if (Commend[0] == '#')
					{
						char[] separator5 = new char[2] { '#', ']' };
						string[] array4 = Commend.Split(separator5, 3);
						_currentDialogue.SendMessage(array4[1], this);
					}
					if (Commend == "glitch")
					{
						GlitchText = true;
						GlitchTextString = SaveText;
						StartCoroutine(GlitchChar(0.08f, 2));
					}
					if (Commend == "sh")
					{
						StandingShake.ShakeEndbled(70f, 20f, 17);
						WindowShake.ShakeEndbled(8f, 8f, 17);
						if (DialogueSceneMain.Inst != null)
						{
							DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Shake>().ShakeEndbled(20f, 20f, 17);
						}
						else if (BattleSystem.instance != null)
						{
							BattleSystem.instance.battlecamera.GetComponent<Shake>().ShakeEndbled(25f, 25f, 17);
						}
						else
						{
							FieldSystem.instance.MainCamera.GetComponent<Shake>().ShakeEndbled(25f, 25f, 17);
						}
					}
					if (Commend == "fl")
					{
						if (DialogueSceneMain.Inst != null)
						{
							if (DialogueSceneMain.Inst.NowCloseStandingObject != null)
							{
								DialogueSceneMain.Inst.NowCloseStandingObject.MainAni.Play("Standing_Flash", -1, 0f);
							}
							else
							{
								FlashEffect.Rebind();
								FlashEffect.Play("DIalogueFlash");
							}
						}
						else
						{
							FlashEffect.Rebind();
							FlashEffect.Play("DIalogueFlash");
						}
					}
					if (Commend.Contains("auto"))
					{
						string[] separator6 = new string[2] { "auto", "]" };
						string[] array5 = Commend.Split(separator6, 3, StringSplitOptions.None);
						UseAutoTimer = true;
						SkipButtonToggle = false;
						Debug.Log("auto");
						StartCoroutine(AutoTimer(float.Parse(array5[1], CultureInfo.InvariantCulture)));
					}
					if (Commend.Contains("long"))
					{
						string[] separator7 = new string[2] { "long", "]" };
						string[] array6 = Commend.Split(separator7, 3, StringSplitOptions.None);
						DelayTimeUse = true;
						DelayTimeChange = float.Parse(array6[1], CultureInfo.InvariantCulture);
					}
					if (Commend == "end")
					{
						TextIndex = -1;
						break;
					}
					if (Commend == "g")
					{
						int num = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num + 1, "<color=#8C8C8C>");
					}
					if (Commend == "r")
					{
						int num2 = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num2 + 1, "<color=#FF0000>");
					}
					if (Commend == "b")
					{
						int num3 = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num3 + 1, "<color=#AEA9F3>");
					}
					if (Commend == "y")
					{
						int num4 = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num4 + 1, "<color=#FFBF00>");
					}
					if (Commend == "sys")
					{
						int num5 = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num5 + 1, "<color=#58FAAC>");
					}
					if (Commend == "n")
					{
						int num6 = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num6 + 1, "</color>");
					}
					if (Commend == "name")
					{
						int num7 = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num7 + 1, Dialogue.Instance.ParameterStr);
					}
					if (Commend == "charName")
					{
						string parameterStr = Dialogue.Instance.ParameterStr;
						parameterStr = parameterStr.Replace("&sirdochixroman", Misc.ToRoman(SaveManager.NowData.DorchiKill + 2));
						parameterStr = parameterStr.Replace("&sirdochix", (SaveManager.NowData.DorchiKill + 2).ToString());
						Name.text = parameterStr;
						if (parameterStr.Contains("\r"))
						{
							parameterStr = parameterStr.Split('\r')[0];
						}
						if (parameterStr == ScriptLocalization.StoryNames.Azar)
						{
							UIManager.CharacterNameEffect("Azar");
						}
						else if (parameterStr == ScriptLocalization.StoryNames.Lucy)
						{
							UIManager.CharacterNameEffect("Lucy");
						}
						else if (parameterStr == ScriptLocalization.StoryNames.ProgramMaster)
						{
							UIManager.CharacterNameEffect("ProgramMaster");
						}
						else
						{
							UIManager.CharacterNameEffect();
						}
						NameBack.SetActive(value: true);
						int num8 = MaxText.IndexOf(']', TextIndex);
						MaxText = MaxText.Insert(num8 + 1, "");
						MaxText = MaxText.Replace("\n", "");
					}
					int num9 = MaxText.IndexOf(']', TextIndex);
					if (num9 != -1)
					{
						MaxText = MaxText.Remove(TextIndex, num9 - TextIndex + 1);
					}
					flag = false;
				}
				while (!flag);
				float num10 = ((!DelayTimeUse) ? delay : DelayTimeChange);
				Next = ((SaveManager.NowSaveSlot.SaveLanguage != 1) ? (Next + num10) : (Next + num10 / 1.8f));
				if (TextIndex >= 1 && MaxText.Length < TextIndex && MaxText[TextIndex] == '\n')
				{
					Next += num10 * 2f;
				}
				if (FastText)
				{
					Next = 0f;
				}
				while (!(Time.time >= Next))
				{
					yield return waitForFixedUpdate;
				}
				if (MaxText.Length < TextIndex + 1 || TextIndex == -1)
				{
					break;
				}
				if (GlitchText)
				{
					GlitchTextString = SaveText;
					GlitchTextString = GlitchTextString.Insert(TextIndex, MaxText[TextIndex].ToString());
				}
				SaveText = SaveText.Insert(TextIndex, MaxText[TextIndex].ToString());
				TextIndex++;
				if (!string.IsNullOrEmpty(TextBoxSound))
				{
					MasterAudio.PlaySound("UnknownText");
				}
			}
			else
			{
				yield return waitForFixedUpdate;
			}
		}
		if (!UseAutoTimer)
		{
			while (UIManager.EventUI.Count != 0)
			{
				yield return new WaitForSecondsRealtime(0.1f);
			}
			if (TextIndex == -1)
			{
				_currentDialogue.CallOption(_currentNodeOptions[0]);
				yield break;
			}
			yield return new WaitForSecondsRealtime(0.03f);
			Wait();
		}
	}

	public void Wait()
	{
		NowPrinting = false;
		if (!UseChoice)
		{
			if (m_TextComponent.textInfo.characterCount != 0)
			{
				_ = ref m_TextComponent.textInfo.characterInfo[m_TextComponent.textInfo.characterCount - 1];
				NextIcon.SetActive(value: true);
			}
			return;
		}
		ChoiceAni.Play("Choice butten_open");
		foreach (Transform item in ChoiceLIst)
		{
			item.gameObject.SetActive(value: true);
		}
		StartCoroutine(OptionSelectKeyEnable());
	}

	public IEnumerator OptionSelectKeyEnable()
	{
		OptionSelect = 0;
		OptionKeySelect(0);
		yield return new WaitForSecondsRealtime(0.5f);
		ChoiceStart = true;
		KeyDelayB = false;
		Debug.Log("false");
		yield return null;
	}

	private void Activate()
	{
		GlitchText = false;
		IsUseing = true;
		base.gameObject.SetActive(value: true);
		_currentDialogue = Dialogue.Instance;
		MainText.text = "";
		SaveText = "";
		TextIndex = 0;
		BG.material = null;
		BG.sprite = null;
		BG.color = new Color(1f, 1f, 1f, 0f);
		IsPause = false;
		ChildClear.Clear(ChoiceLIst.transform);
		NowPrinting = false;
		foreach (Transform item in base.gameObject.transform)
		{
			item.gameObject.SetActive(value: true);
		}
		CutBlack.SetActive(value: false);
		NextIcon.SetActive(value: false);
		NameBack.SetActive(value: false);
		NowUseStanding = Standing1;
		StandingNum = false;
		DelayTimeUse = false;
		FieldState = false;
		NoSkip = false;
		DialoguePlayerStop.Blur = false;
		UIManager.inst.TextDialogue.BackgroundCutsceneAni.speed = 99f;
		UIManager.inst.TextDialogue.BackgroundCutsceneAni.SetBool("On", value: false);
		UIManager.inst.TextDialogue.BackgroundCutsceneAni2.speed = 99f;
		UIManager.inst.TextDialogue.BackgroundCutsceneAni2.SetBool("On", value: false);
		if (MovingCutsc != null)
		{
			UnityEngine.Object.Destroy(MovingCutsc.gameObject);
			MovingCutsc = null;
		}
		foreach (BaseNode node in _currentDialogue.tree.nodes)
		{
			if (!(node == null) && !(node as DialogueNode == null) && !string.IsNullOrEmpty((node as DialogueNode).Standing_Path))
			{
				Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>((node as DialogueNode).Standing_Path, AddressableLoadManager.ManageType.StoryRecord);
				string text = Dialogue.StandingChangePath((node as DialogueNode).Standing_Path);
				sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text, AddressableLoadManager.ManageType.StoryRecord);
				if (!LoadStandingDic.ContainsKey(text))
				{
					LoadStandingDic.Add(text, sprite);
				}
			}
		}
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.Cam3DUIAni.SetBool("Blur", value: false);
		}
		Standing1.sprite = Alpha;
		Standing2.sprite = Alpha;
		SkipButtonToggle = false;
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		if (!_currentDialogue.BattleOnlyAllyWindowOff)
		{
			BattleSystem.instance.MainUIAni.SetBool("On", value: false);
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill == null)
			{
				continue;
			}
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				if (allExtended != null && allExtended.SkillParticleLive != null)
				{
					allExtended.SkillParticleLive.SetActive(value: false);
				}
			}
		}
	}

	public void Deactivate()
	{
		if (base.gameObject.activeInHierarchy)
		{
			if (NowEventco != null)
			{
				StopCoroutine(NowEventco);
			}
			StopCoroutine("StartDialogue");
			UIManager.inst.StopCoroutine("StartDialogue");
			if (FieldSystem.instance != null)
			{
				FieldSystem.instance.StopCoroutine("StartDialogue");
			}
			StopCoroutine("Printing");
			UIManager.inst.StopCoroutine("Printing");
			if (FieldSystem.instance != null)
			{
				FieldSystem.instance.StopCoroutine("Printing");
			}
			beforetext = "";
			StartCoroutine(_Deactive());
		}
	}

	public IEnumerator _Deactive()
	{
		UnityEvent Tempevent = null;
		if (_currentDialogue != null && _currentDialogue.DialogueEnd != null)
		{
			Tempevent = _currentDialogue.DialogueEnd;
		}
		if (BattleSystem.instance != null)
		{
			if (BattleSystem.instance != null)
			{
				BattleSystem.instance.Cam3DUIAni.SetBool("Blur", value: false);
			}
			BattleSystem.instance.battlecamera.enabled = true;
			BattleSystem.instance.MainUIAni.SetBool("On", value: true);
			BattleSystem.instance.AllyUIAni.SetBool("On", value: true);
			foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
			{
				if (skill == null)
				{
					continue;
				}
				foreach (Skill_Extended allExtended in skill.AllExtendeds)
				{
					if (allExtended != null && allExtended.SkillParticleLive != null)
					{
						allExtended.SkillParticleLive.SetActive(value: false);
					}
				}
			}
		}
		DialogueAni.SetBool("On", value: false);
		StandingAni.SetBool("On", value: false);
		ChoiceStart = false;
		TextStart = false;
		SkipButtonToggle = false;
		bool dontonui = false;
		if (_currentDialogue != null)
		{
			dontonui = _currentDialogue.DontOnUIAfterDialogue;
		}
		_currentDialogue = null;
		yield return new WaitForSecondsRealtime(0.25f);
		foreach (Transform item in base.gameObject.transform)
		{
			item.gameObject.SetActive(value: false);
		}
		BG.sprite = Alpha;
		BG2.sprite = Alpha;
		UIManager.inst.TextDialogue.BG.transform.DOKill();
		if (!dontonui)
		{
			UIManager.FieldUIOn();
		}
		if (DialogueSceneMain.Inst != null)
		{
			DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Shake>().Stop();
		}
		else if (Camera.main != null && Camera.main.GetComponent<Shake>() != null)
		{
			Camera.main.GetComponent<Shake>().Stop();
		}
		if (FieldSystem.instance != null)
		{
			FieldSystem.instance.MainCamera.GetComponent<SmoothMove>().enabled = true;
		}
		LoadStandingDic.Clear();
		AddressableLoadManager.UnloadAddressableData(AddressableLoadManager.ManageType.StoryRecord);
		Resources.UnloadUnusedAssets();
		GC.Collect();
		IsUseing = false;
		Tempevent?.Invoke();
	}

	public void NextClick(bool skipbutton = false)
	{
		if (!skipbutton)
		{
			SkipButtonToggle = false;
		}
		if (!KeyDelayB)
		{
			if (!NowPrinting && !UseChoice)
			{
				KeyDelayB = true;
				TextStart = false;
				DelayTimeUse = false;
				GlitchText = false;
				_currentDialogue.CallOption(_currentNodeOptions[0]);
				EveSound.ReceiveEvent("CodePlay", Vector3.zero);
				NextIcon.GetComponent<Animator>().Play("DialogueDiamond_Off");
			}
			else if (NowPrinting && !NoSkip && MaxText.IndexOf("[end]") == -1)
			{
				FastText = true;
				KeyDelayB = true;
				DelayTimeUse = false;
				StartCoroutine(KeyDelay());
			}
		}
	}

	public void Pause()
	{
		StopAllCoroutines();
		TextStart = false;
		IsPause = true;
		UIManager.inst.StartCoroutine(_Pause());
	}

	public void PauseOnStnading()
	{
		StopAllCoroutines();
		TextStart = false;
		IsPause = true;
		StartCoroutine(_PauseOnStanding());
	}

	public IEnumerator _PauseOnStanding()
	{
		DialogueAni.SetBool("On", value: false);
		yield return new WaitForSecondsRealtime(0.25f);
	}

	public IEnumerator _Pause()
	{
		DialogueAni.SetBool("On", value: false);
		yield return new WaitForSecondsRealtime(0.25f);
		Standing1.sprite = Alpha;
		Standing2.sprite = Alpha;
		foreach (Transform item in base.gameObject.transform)
		{
			item.gameObject.SetActive(value: false);
		}
	}

	public void Play()
	{
		IsPause = false;
		KeyDelayB = true;
		StandingNum = false;
		if (_currentDialogue == null)
		{
			return;
		}
		foreach (Transform item in base.gameObject.transform)
		{
			item.gameObject.SetActive(value: true);
		}
		CutBlack.SetActive(value: false);
		DialogueNodeSet();
	}

	public IEnumerator StartDialogue()
	{
		MaxText = _currentDialogue.GetNodeText();
		if (beforetext == MaxText)
		{
			MaxText = "";
		}
		beforetext = MaxText;
		if (SaveManager.savemanager._DebugMode)
		{
			DebugText.text = _currentDialogue.DebugNodeText;
		}
		_currentNodeOptions = _currentDialogue.GetNodeOptions();
		MainText.text = "";
		SaveText = "";
		TextIndex = 0;
		NowPrinting = true;
		UseChoice = false;
		KeyDelayB = true;
		FastText = false;
		TextStart = false;
		GlitchText = false;
		bool reset = false;
		ChoiceLIst.DestroyChildren();
		if (!StandingAni.GetBool("On"))
		{
			Standing1.sprite = Alpha;
			Standing2.sprite = Alpha;
		}
		if (string.IsNullOrEmpty(MaxText))
		{
			DialogueAni.SetBool("On", value: false);
		}
		Sprite StandingSprite;
		if (string.IsNullOrEmpty(_currentDialogue.GetNodeStandingSprite_Path()))
		{
			StandingSprite = null;
		}
		else
		{
			try
			{
				StandingSprite = LoadStandingDic[_currentDialogue.GetNodeStandingSprite_Path()];
			}
			catch
			{
				try
				{
					StandingSprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(_currentDialogue.GetNodeStandingSprite_Path(), AddressableLoadManager.ManageType.StoryRecord);
				}
				catch
				{
					StandingSprite = null;
				}
			}
		}
		if (_currentDialogue.GetNodeStandingBefore())
		{
			StandingSprite = BeforeStanding;
		}
		if (string.IsNullOrEmpty(MaxText) && _currentDialogue.GetNodeFaceSprite() == null && StandingSprite == null)
		{
			StandingAni.SetBool("On", value: false);
			DialoguePlayerStop.Blur = false;
			if (BattleSystem.instance != null)
			{
				BattleSystem.instance.Cam3DUIAni.SetBool("Blur", value: false);
			}
		}
		foreach (DialogueEvent item in _currentDialogue.GetEvents1())
		{
			NowEventco = item.EventOn();
			yield return StartCoroutine(NowEventco);
		}
		NowEventco = null;
		string Tempname = "";
		if (string.IsNullOrEmpty(MaxText))
		{
			if (_currentDialogue != null)
			{
				_currentDialogue.CallOption(_currentNodeOptions[0]);
			}
			yield break;
		}
		if (DialogueSceneMain.Inst != null && _currentDialogue.Get3DSprite() != null)
		{
			DE_StandingChange Temp = new DE_StandingChange();
			Temp.ChangeSprite = _currentDialogue.Get3DSprite();
			Temp.NotClose = false;
			if (_currentDialogue.Get3DSpriteNumber() == "")
			{
				for (int i = 0; i < UIManager.St_Infos.Infos.Count; i++)
				{
					if (UIManager.St_Infos.Infos[i].SpriteNameList.Find((string a) => a == Temp.ChangeSprite.name) == null)
					{
						continue;
					}
					for (int num = 0; num < DialogueSceneMain.Inst.Standings.Count; num++)
					{
						if (DialogueSceneMain.Inst.Standings[num].CharStandingInfo == UIManager.St_Infos.Infos[i])
						{
							Temp.StandingPosition = num;
							break;
						}
					}
					break;
				}
			}
			else
			{
				int.TryParse(_currentDialogue.Get3DSpriteNumber(), out Temp.StandingPosition);
			}
			yield return StartCoroutine(Temp.EventOn());
		}
		string text = _currentDialogue.GetName();
		bool nameback;
		if (!string.IsNullOrEmpty(text))
		{
			if (Name.text != text)
			{
				reset = true;
			}
			Tempname = text;
			nameback = true;
		}
		else if (MaxText.IndexOf('*', 0) == 0)
		{
			string[] separator = new string[2] { "*", "\n" };
			string text2 = MaxText;
			if (TextIndex != 0)
			{
				text2 = MaxText.Replace(MaxText.Remove(TextIndex), "");
			}
			string text3 = text2.Split(separator, 4, StringSplitOptions.None)[1];
			if (Name.text != text3)
			{
				reset = true;
			}
			Tempname = text3;
			int num2 = MaxText.IndexOf('\n', TextIndex);
			MaxText = MaxText.Remove(TextIndex, num2 - TextIndex + 1);
			nameback = true;
		}
		else
		{
			if (NameBack.activeInHierarchy)
			{
				reset = true;
			}
			nameback = false;
			NameBack.SetActive(value: false);
		}
		if (Face.sprite != _currentDialogue.GetNodeFaceSprite() && _currentDialogue.GetNodeFaceSprite() != null)
		{
			reset = true;
		}
		bool flag;
		if (StandingSprite != null)
		{
			flag = true;
			StandingAni.SetBool("On", value: true);
			BeforeStanding = StandingSprite;
		}
		else
		{
			flag = true;
			StandingAni.SetBool("On", value: false);
		}
		if (StandingAni.GetBool("On") && StandingSprite != null && StandingSprite != NowUseStanding.sprite)
		{
			flag = true;
			StandingNum = !StandingNum;
			StandingAni.SetBool("Standing", StandingNum);
			if (StandingNum)
			{
				NowUseStanding = Standing2;
			}
			else
			{
				NowUseStanding = Standing1;
			}
			NowUseStanding.sprite = StandingSprite;
			NowUseStanding.SetNativeSize();
			bool flag2 = false;
			bool flag3 = false;
			for (int num3 = 0; num3 < UIManager.St_Infos.Infos.Count; num3++)
			{
				if (UIManager.St_Infos.Infos[num3].SpriteNameList.Find((string a) => a == NowUseStanding.sprite.name) != null)
				{
					NowUseStanding.transform.localPosition = new Vector3(0f, (0f - UIManager.St_Infos.Infos[num3].Height) * 100f, 0f);
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				for (int num4 = 0; num4 < UIManager.St_ChangeInfos.Infos.Count; num4++)
				{
					if (UIManager.St_ChangeInfos.Infos[num4].SpriteNameList.Find((string a) => a == NowUseStanding.sprite.name) != null)
					{
						NowUseStanding.transform.localPosition = new Vector3(0f, (0f - UIManager.St_ChangeInfos.Infos[num4].Height) * 100f, 0f);
						flag3 = true;
						break;
					}
				}
			}
			if (!flag2 && !flag3)
			{
				NowUseStanding.transform.localPosition = new Vector3(0f, -540f, 0f);
			}
			DialoguePlayerStop.Blur = true;
			if (BattleSystem.instance != null)
			{
				BattleSystem.instance.Cam3DUIAni.SetBool("Blur", value: true);
			}
		}
		if (!StandingAni.GetBool("On") && StandingSprite == null)
		{
			DialoguePlayerStop.Blur = false;
			if (BattleSystem.instance != null)
			{
				BattleSystem.instance.Cam3DUIAni.SetBool("Blur", value: false);
			}
		}
		if (reset && DialogueAni.GetBool("On"))
		{
			DialogueAni.SetBool("On", value: false);
			flag = true;
		}
		if (flag)
		{
			yield return new WaitForSecondsRealtime(0.1f);
		}
		if (nameback)
		{
			Tempname = Tempname.Replace("&sirdochixroman", Misc.ToRoman(SaveManager.NowData.DorchiKill + 2));
			Tempname = Tempname.Replace("&sirdochix", (SaveManager.NowData.DorchiKill + 2).ToString());
			Name.text = Tempname;
			if (Tempname.Contains("\r"))
			{
				string[] array = Tempname.Split('\r');
				Tempname = array[0];
			}
			if (Tempname == ScriptLocalization.StoryNames.Azar)
			{
				UIManager.CharacterNameEffect("Azar");
			}
			else if (Tempname == ScriptLocalization.StoryNames.Lucy)
			{
				UIManager.CharacterNameEffect("Lucy");
			}
			else if (Tempname == ScriptLocalization.StoryNames.ProgramMaster)
			{
				UIManager.CharacterNameEffect("ProgramMaster");
			}
			else
			{
				UIManager.CharacterNameEffect();
			}
			NameBack.SetActive(value: true);
		}
		else
		{
			UIManager.CharacterNameEffect();
			NameBack.SetActive(value: false);
		}
		FaceObject.gameObject.SetActive(value: false);
		MainText.gameObject.SetActive(value: true);
		NowUseText = MainText;
		if (_currentDialogue != null && _currentDialogue.GetNodeFaceSprite() != null)
		{
			Face.sprite = _currentDialogue.GetNodeFaceSprite();
			FaceObject.gameObject.SetActive(value: true);
		}
		DialogueAni.SetBool("On", value: true);
		NextIcon.SetActive(value: false);
		if (_currentNodeOptions[0].optionText == "Continue" || _currentNodeOptions[0].optionText == "")
		{
			UseChoice = false;
		}
		else
		{
			yield return new WaitForSecondsRealtime(0.05f);
			foreach (ConversationOption currentNodeOption in _currentNodeOptions)
			{
				if (!currentNodeOption.Hidden)
				{
					GameObject obj3 = UnityEngine.Object.Instantiate(ChoiceObject);
					obj3.transform.SetParent(ChoiceLIst);
					Misc.UIInit(obj3);
					ChoiceButton componentInChildren = obj3.GetComponentInChildren<ChoiceButton>();
					componentInChildren.text.text = Misc.SS(currentNodeOption.optionText);
					componentInChildren.currentDialogue = _currentDialogue;
					componentInChildren.option = currentNodeOption;
					if (currentNodeOption.isDisabled)
					{
						componentInChildren.Disable();
					}
				}
			}
			foreach (Transform item2 in ChoiceLIst)
			{
				item2.gameObject.SetActive(value: false);
				UseChoice = true;
			}
			ChoiceLIst.gameObject.SetActive(value: true);
		}
		StartCoroutine(Printing());
		if (_currentDialogue.GetNodeFaceSprite() == null && StandingSprite == null)
		{
			StandingAni.SetBool("On", value: false);
		}
		yield return new WaitForSecondsRealtime(0.15f);
		TextStart = true;
		KeyDelayB = false;
		yield return null;
	}

	public void OptionKeySelect(int Num)
	{
		if (!UseChoice)
		{
			return;
		}
		for (int i = 0; i < OptionButtons.Count; i++)
		{
			if (i != Num)
			{
				OptionButtons[i].Exit();
			}
		}
		OptionButtons[Num].Enter();
	}

	private void DialogueNodeSet()
	{
		if (!IsPause)
		{
			if (Dialogue.Instance.UIOffDialogue)
			{
				UIManager.FieldUIOff();
			}
			if (Dialogue.Instance.StoryDialogue)
			{
				UIManager.inst.StartCoroutine(StartDialogue());
			}
			else if (SceneManager.GetActiveScene().name == "Battle" && BattleSystem.instance != null)
			{
				BattleSystem.DelayDialogueInput(StartDialogue());
			}
			else if (FieldSystem.instance != null)
			{
				FieldSystem.DelayInput(StartDialogue());
			}
			else if (UIManager.inst != null)
			{
				FieldSystem.DelayInput(StartDialogue());
			}
		}
	}
}

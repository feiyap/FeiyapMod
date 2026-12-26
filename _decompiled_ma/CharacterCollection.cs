using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterCollection : CollectionBase
{
	private int SelectNum;

	private string SelectCharacterKey;

	public Collections Collect;

	public SKillCollection Collect_Skill;

	[Header("Contain Object")]
	public GameObject Align;

	public GameObject ButtonAlign;

	public GameObject CharacterPrefab;

	private List<string> CharacterKey = new List<string>();

	public List<GDECharacterData> CharacterList = new List<GDECharacterData>();

	private List<GameObject> CharacterPrefabList = new List<GameObject>();

	public GameObject InfoWindow;

	public GameObject InfoBG;

	public GameObject IllustObj;

	public GameObject CharacterInfoObj;

	[Header("Contain UI")]
	public Sprite DealIcon;

	public Sprite TankIcon;

	public Sprite HealIcon;

	public List<GameObject> PageFlipBtn;

	public List<GameObject> CharacterFlipBtn;

	public List<GameObject> LevelControl;

	public GameObject FlipKey;

	private List<PageNum> PageNumList = new List<PageNum>();

	public bool isInfoOpen;

	public bool isIllustOpen;

	public bool isFriendShipUIOpen;

	[Header("Info UI")]
	public TextMeshProUGUI CharacterNameText;

	public Image CharacterRoleImage;

	public GameObject HopeClear;

	public GameObject NormalClear;

	public GameObject ProficiencyClear;

	public Sprite DealIconSmall;

	public Sprite TankIconSmall;

	public Sprite HealIconSmall;

	public List<CharacterStatInfo> CharStat;

	public List<CharacterStatGraph> CharGraph;

	public List<TextMeshProUGUI> Resists;

	public List<TextMeshProUGUI> Hits;

	public TextMeshProUGUI LevelText;

	public TextMeshProUGUI StoryText;

	public Button PassiveBtn;

	public TextMeshProUGUI PassiveText;

	public PassivePreview PPreview;

	public TextMeshProUGUI DifficultyText;

	public GameObject FriendShipLine;

	public GameObject FriendShipObj;

	public List<GameObject> FriendShipIcon = new List<GameObject>();

	public Transform LikeGiftAlign;

	public GameObject LikeGiftPrefab;

	public ScrollRect StoryScrollView;

	private GameObject IllustViewObj;

	private bool IsStoryTextOn;

	private int InfoTempNum;

	private int PageCount = 10;

	private int PageIndex;

	private int PNum;

	[SerializeField]
	private int PadIndex;

	private Vector2 _PadSize = Vector2.one;

	public bool PassiveOn;

	private bool IsSkillOn;

	private bool CanFriendShip;

	public void SetStoryTextOn(bool b)
	{
		IsStoryTextOn = b;
	}

	private void Start()
	{
		Init();
	}

	private void OnEnable()
	{
		IsSkillOn = false;
	}

	private void Update()
	{
		if (!Main.GetThisActive)
		{
			return;
		}
		if (SelectNum < CharacterList.Count)
		{
			if (CharacterList[SelectNum].Key == GDEItemKeys.Character_Phoenix)
			{
				FriendShipObj.SetActive(value: true);
			}
			else
			{
				FriendShipObj.SetActive(CharacterList[SelectNum].CanFriendShip);
			}
		}
		if (isInfoOpen)
		{
			if (!isIllustOpen && PassiveOn && Input.anyKeyDown)
			{
				ToolTipWindow.ToolTipDestroy();
				PPreview.OnPointerExit(null);
				PassiveOn = false;
				return;
			}
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				if (!isIllustOpen)
				{
					if (!GamepadManager.IsLayoutMode)
					{
						if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
						{
							CharacterFlipLeft();
						}
						if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
						{
							CharacterFlipRight();
						}
						if (!IsStoryTextOn)
						{
							if (Collections.Scroll > 0f)
							{
								CharacterFlipLeft();
							}
							if (Collections.Scroll < 0f)
							{
								CharacterFlipRight();
							}
						}
					}
					if (Input.GetKeyDown(KeyCode.Q))
					{
						SkillOn();
					}
					if (Input.GetKeyDown(KeyCode.E))
					{
						IllustViewOn();
						return;
					}
					if (Input.GetKeyDown(KeyCode.LeftShift))
					{
						ToolTipWindow.ToolTipDestroy();
						PassiveOn = true;
						PPreview.OnPointerEnter(null);
					}
					if (Input.GetKeyDown(KeyCode.M))
					{
						FriendShipGiftItemView();
					}
				}
			}
			else if (!isIllustOpen)
			{
				if (!GamepadManager.IsLayoutMode)
				{
					if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Collections.Scroll > 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]))
					{
						CharacterFlipLeft();
					}
					if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Collections.Scroll < 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
					{
						CharacterFlipRight();
					}
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[9]))
				{
					SkillOn();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]))
				{
					IllustViewOn();
					return;
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]))
				{
					ToolTipWindow.ToolTipDestroy();
					PassiveOn = true;
					PPreview.OnPointerEnter(null);
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[7]))
				{
					FriendShipGiftItemView();
				}
			}
			if (isInfoOpen && !isFriendShipUIOpen)
			{
				GamepadManager.LayoutStop = true;
			}
			if (isIllustOpen)
			{
				return;
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
			{
				if (PassiveOn)
				{
					ToolTipWindow.ToolTipDestroy();
					PPreview.OnPointerExit(null);
					PassiveOn = false;
					return;
				}
				CharacterFlipLeft();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
			{
				if (PassiveOn)
				{
					ToolTipWindow.ToolTipDestroy();
					PPreview.OnPointerExit(null);
					PassiveOn = false;
					return;
				}
				CharacterFlipRight();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_UP))
			{
				if (PassiveOn)
				{
					ToolTipWindow.ToolTipDestroy();
					PPreview.OnPointerExit(null);
					PassiveOn = false;
					return;
				}
				LevelUp();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_DOWN))
			{
				if (PassiveOn)
				{
					ToolTipWindow.ToolTipDestroy();
					PPreview.OnPointerExit(null);
					PassiveOn = false;
					return;
				}
				LevelDown();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_MENU_KEY))
			{
				if (PassiveOn)
				{
					ToolTipWindow.ToolTipDestroy();
					PPreview.OnPointerExit(null);
					PassiveOn = false;
					return;
				}
				ToolTipWindow.ToolTipDestroy();
				PassiveOn = true;
				PPreview.OnPointerEnter(null);
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
			{
				if (PassiveOn)
				{
					ToolTipWindow.ToolTipDestroy();
					PPreview.OnPointerExit(null);
					PassiveOn = false;
					return;
				}
				SkillOn();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_RT))
			{
				if (PassiveOn)
				{
					ToolTipWindow.ToolTipDestroy();
					PPreview.OnPointerExit(null);
					PassiveOn = false;
				}
				else
				{
					IllustViewOn();
				}
			}
			else if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
			{
				FriendShipGiftItemView();
			}
			return;
		}
		GamepadManager.LayoutStop = false;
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
		if (GamepadManager.IsLayoutMode)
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
	}

	private void InputAct()
	{
	}

	private void Init()
	{
		CharacterList.Clear();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out CharacterKey);
		foreach (string item in CharacterKey)
		{
			GDECharacterData gDECharacterData = new GDECharacterData(item);
			if (!gDECharacterData.Off)
			{
				CharacterList.Add(gDECharacterData);
			}
		}
		PadLayout padLayout = new PadLayout();
		padLayout.ColumnNum = 5;
		padLayout.Index = GamepadManager.LayoutMax;
		padLayout.LayoutType = typeof(CharacterCollection);
		padLayout.TargetType = typeof(CharacterPrefab);
		padLayout.CanChangeLayout = false;
		padLayout.PageChangeNum = 6;
		Vector2 size = new Vector2(CharacterPrefab.GetComponent<RectTransform>().sizeDelta.x + 25f, CharacterPrefab.GetComponent<RectTransform>().sizeDelta.y + 25f);
		padLayout.Size = size;
		for (int i = 0; i < CharacterList.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(CharacterPrefab, Align.transform);
			CharacterPrefab component = gameObject.GetComponent<CharacterPrefab>();
			AddressableLoadManager.LoadAsyncAction(CharacterList[i].CollectionSprite_Cover_Path, AddressableLoadManager.ManageType.Collection, component.CharacterImage);
			component.CharacterName.text = CharacterList[i].name;
			component.Index = i;
			component.Name = CharacterList[i].name;
			if (CharacterList[i].Role.Key == GDEItemKeys.CharRole_Role_DPS)
			{
				component.CharacterRole.sprite = DealIcon;
			}
			if (CharacterList[i].Role.Key == GDEItemKeys.CharRole_Role_Tank)
			{
				component.CharacterRole.sprite = TankIcon;
			}
			if (CharacterList[i].Role.Key == GDEItemKeys.CharRole_Role_Support)
			{
				component.CharacterRole.sprite = HealIcon;
			}
			if (CharacterList[i].Lock && !SaveManager.IsUnlock(CharacterList[i].Key, SaveManager.NowData.unlockList.UnlockCharacter) && !SaveManager.savemanager._DebugMode)
			{
				component.isLock = true;
				component.Lock.SetActive(value: true);
				component.CharacterName.color = new Color(1f, 1f, 1f, 0.5f);
				component.CharacterImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
				string text = CharacterList[i].UnlockString;
				if (CharacterList[i].Key == GDEItemKeys.Character_SilverStein)
				{
					text = text.Replace("&a", SaveManager.NowData.unlockList.UnlockRecord.Count.ToString());
				}
				if (CharacterList[i].Key == GDEItemKeys.Character_Sizz)
				{
					text = text.Replace("&a", SaveManager.NowData.WitchKill.ToString());
				}
				if (CharacterList[i].Key == GDEItemKeys.Character_Lian)
				{
					text = text.Replace("&a", SaveManager.NowData.LianUnlockNum.ToString());
				}
				if (CharacterList[i].Key == GDEItemKeys.Character_Control)
				{
					text = text.Replace("&a", SaveManager.NowData.JokerKill.ToString());
				}
				if (CharacterList[i].Key == GDEItemKeys.Character_Queen)
				{
					text = text.Replace("&a", SaveManager.NowData.HuzUnlockGold.ToString());
				}
				component.CharacterUnlockDesc.text = text;
			}
			padLayout.Targets.Add(component.GetComponent<RectTransform>());
			CharacterPrefabList.Add(gameObject);
		}
		Layouts.Add("CharacterLayout", padLayout);
		GamepadManager.Add(padLayout);
		PageIndex = CharacterPrefabList.Count / PageCount;
		if (CharacterPrefabList.Count % PageCount == 0)
		{
			PageIndex--;
		}
		for (int j = 0; j <= PageIndex; j++)
		{
			GameObject g = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			g.GetComponent<PageNum>().Index = j;
			g.GetComponent<PageNum>().MyButton.onClick.AddListener(delegate
			{
				InitPage(g.GetComponent<PageNum>().Index);
			});
			g.GetComponent<PageNum>().Init();
			g.GetComponent<PageNum>().Main = this;
			PageNumList.Add(g.GetComponent<PageNum>());
		}
		RightBtn.transform.SetParent(ButtonAlign.transform);
		NowPageNum = -1;
		InitPage(0);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			Main.StartCoroutine(Co_ChangeLayout(padLayout));
		}
	}

	private IEnumerator Co_ChangeLayout(PadLayout p)
	{
		yield return null;
		yield return null;
		yield return null;
		GamepadManager.ChangeLayout(p, IndexChange: true);
	}

	public void LeftFlipBtn()
	{
		PNum--;
		if (PNum < 0)
		{
			PNum = 0;
		}
		else
		{
			InitPage(PNum);
		}
	}

	public void RightFlipBtn()
	{
		PNum++;
		if (PNum > PageIndex)
		{
			PNum = PageIndex;
		}
		else
		{
			InitPage(PNum);
		}
	}

	public void InitPage(int n)
	{
		if (n == NowPageNum)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		for (int i = 0; i < Align.transform.childCount; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				Align.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				Align.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[n].Click();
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

	public void LeftCharacterFlipBtnMouseOver()
	{
		CharacterFlipBtn[0].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void LeftCharacterFlipBtnMouseExit()
	{
		CharacterFlipBtn[0].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void RightCharacterFlipBtnMouseOver()
	{
		CharacterFlipBtn[1].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void RightCharacterFlipBtnMouseExit()
	{
		CharacterFlipBtn[1].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void LevelUpBtnMouseOver()
	{
		LevelControl[0].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void LevelUpBtnMouseExit()
	{
		LevelControl[0].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void LevelDownBtnMouseOver()
	{
		LevelControl[1].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void LevelDownBtnMouseExit()
	{
		LevelControl[1].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void CharacterInfoOn(int n)
	{
		isInfoOpen = true;
		SelectNum = n;
		AddressableLoadManager.Instantiate(CharacterList[n].BattleChar_Path, AddressableLoadManager.ManageType.Collection, IllustObj.transform);
		AddressableLoadManager.Instantiate(CharacterList[n].BattleChar_Path, AddressableLoadManager.ManageType.Collection, InfoBG.transform);
		CharacterNameText.text = CharacterList[n].name;
		if (CharacterList[n].Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			CharacterRoleImage.sprite = DealIconSmall;
		}
		if (CharacterList[n].Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			CharacterRoleImage.sprite = TankIconSmall;
		}
		if (CharacterList[n].Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			CharacterRoleImage.sprite = HealIconSmall;
		}
		CharacterRoleImage.SetNativeSize();
		LoadCharStat(n);
		InfoWindow.SetActive(value: true);
		InfoWindow.GetComponent<Animator>().Play("InfoView");
		Align.GetComponent<Animator>().Play("Off");
		Align.SetActive(value: false);
		ButtonAlign.GetComponent<Animator>().Play("Off");
		ButtonAlign.SetActive(value: false);
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(CharacterList[n].Key);
		CanFriendShip = CharacterList[n].CanFriendShip;
		if (!Misc.IsOriginPlaybleChar(CharacterList[n].Key))
		{
			CanFriendShip = true;
		}
		FriendShipLine.SetActive(charData.FriendshipLV < 4 && charData.IsCrimsonDialogue && CanFriendShip);
		foreach (GameObject item in FriendShipIcon)
		{
			item.SetActive(value: false);
		}
		for (int i = 0; i < charData.FriendshipLV; i++)
		{
			FriendShipIcon[i].SetActive(value: true);
		}
		ChildClear.Clear(LikeGiftAlign);
		foreach (GDEItem_FriendshipData item2 in CharacterList[n].GoodGift)
		{
			bool flag = false;
			GameObject gameObject = Object.Instantiate(LikeGiftPrefab, LikeGiftAlign);
			foreach (string getGiftItem in SaveManager.NowData.statistics.GetCharData(CharacterList[n].Key).GetGiftItems)
			{
				if (getGiftItem == item2.Key)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				gameObject.GetComponent<TextMeshProUGUI>().text = item2.name;
			}
			else
			{
				gameObject.GetComponent<TextMeshProUGUI>().text = "???";
			}
		}
		bool flag2 = false;
		foreach (string key in Layouts.Keys)
		{
			if (key == "InfoLayout")
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			PadLayout padLayout = new PadLayout();
			padLayout.Index = GamepadManager.LayoutMax;
			padLayout.CanChangeLayoutPrev = false;
			padLayout.LayoutType = typeof(CharacterCollection);
			padLayout.TargetType = typeof(Image);
			padLayout.ColumnNum = 7;
			padLayout.Size = new Vector2(50f, 50f);
			for (int j = 0; j < CharGraph.Count - 1; j++)
			{
				padLayout.Targets.Add(CharGraph[j].GetComponent<RectTransform>());
			}
			Layouts.Add("InfoLayout", padLayout);
			GamepadManager.Add(padLayout);
			PadLayout padLayout2 = new PadLayout();
			padLayout2.Index = GamepadManager.LayoutMax;
			padLayout2.CanChangeLayoutNext = false;
			padLayout2.LayoutType = typeof(CharacterCollection);
			padLayout2.TargetType = typeof(Image);
			padLayout2.ColumnNum = 2;
			padLayout2.Size = new Vector2(50f, 50f);
			for (int k = 0; k < LevelControl.Count; k++)
			{
				padLayout2.Targets.Add(LevelControl[k].GetComponent<RectTransform>());
			}
			Layouts.Add("LevelLayout", padLayout2);
			GamepadManager.Add(padLayout2);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(StoryScrollView.GetComponent<RectTransform>());
	}

	public void CharacterInfoOnName(string Name)
	{
		if (CharacterList == null || CharacterList.Count == 0)
		{
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out CharacterKey);
			foreach (string item in CharacterKey)
			{
				GDECharacterData gDECharacterData = new GDECharacterData(item);
				if (!gDECharacterData.Off)
				{
					CharacterList.Add(gDECharacterData);
				}
			}
		}
		GDECharacterData gDECharacterData2 = null;
		for (int i = 0; i < CharacterList.Count; i++)
		{
			if (CharacterList[i].Key == Name)
			{
				gDECharacterData2 = CharacterList[i];
				SelectNum = i;
			}
		}
		isInfoOpen = true;
		AddressableLoadManager.Instantiate(gDECharacterData2.BattleChar_Path, AddressableLoadManager.ManageType.Collection, IllustObj.transform);
		AddressableLoadManager.Instantiate(gDECharacterData2.BattleChar_Path, AddressableLoadManager.ManageType.Collection, InfoBG.transform);
		CharacterNameText.text = gDECharacterData2.name;
		if (gDECharacterData2.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			CharacterRoleImage.sprite = DealIconSmall;
		}
		if (gDECharacterData2.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			CharacterRoleImage.sprite = TankIconSmall;
		}
		if (gDECharacterData2.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			CharacterRoleImage.sprite = HealIconSmall;
		}
		CharacterRoleImage.SetNativeSize();
		LoadCharStat(SelectNum);
		InfoWindow.SetActive(value: true);
		InfoWindow.GetComponent<Animator>().Play("InfoView");
		Align.GetComponent<Animator>().Play("Off");
		Align.SetActive(value: false);
		ButtonAlign.GetComponent<Animator>().Play("Off");
		ButtonAlign.SetActive(value: false);
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(gDECharacterData2.Key);
		foreach (GameObject item2 in FriendShipIcon)
		{
			item2.SetActive(value: false);
		}
		for (int j = 0; j < charData.FriendshipLV; j++)
		{
			FriendShipIcon[j].SetActive(value: true);
		}
		CanFriendShip = gDECharacterData2.CanFriendShip;
		if (!Misc.IsOriginPlaybleChar(gDECharacterData2.Key))
		{
			CanFriendShip = true;
		}
	}

	private void LoadCharStat(int n)
	{
		CharStat[0].numText.text = CharacterList[n].ATK.x.ToString();
		CharStat[1].numText.text = CharacterList[n].DEF.x.ToString();
		CharStat[2].numText.text = CharacterList[n].REG.x.ToString();
		CharStat[3].numText.text = CharacterList[n].HIT.x.ToString();
		CharStat[4].numText.text = CharacterList[n].DODGE.x.ToString();
		CharStat[5].numText.text = CharacterList[n].CRI.x.ToString();
		CharStat[6].numText.text = CharacterList[n].MAXHP.x.ToString();
		Resists[0].text = CharacterList[n].RES_DEBUFF.x.ToString();
		Resists[1].text = CharacterList[n].RES_CC.x.ToString();
		Resists[2].text = CharacterList[n].RES_DOT.x.ToString();
		Hits[0].text = CharacterList[n].HIT_DEBUFF.x.ToString();
		Hits[1].text = CharacterList[n].HIT_CC.x.ToString();
		Hits[2].text = CharacterList[n].HIT_DOT.x.ToString();
		StoryText.text = CharacterList[n].SelectInfo;
		AddressableLoadManager.LoadAsyncAction(CharacterList[n].PassiveIcon_Path, AddressableLoadManager.ManageType.Collection, PassiveBtn.image);
		Canvas.ForceUpdateCanvases();
		SelectCharacterKey = CharacterList[n].Key;
		StatGraph(CharacterList[n].StatView_Atk, CharacterList[n].StatView_Def, CharacterList[n].StatView_Heal, CharacterList[n].StatView_Sup, CharacterList[n].StatView_Debuff, CharacterList[n].StatView_CC, CharacterList[n].StatView_Dot, CharacterList[n].StatView_Difficult);
		BattleAlly battleAlly = PlayData.TempBattleChar(CharacterList[n]);
		PPreview.Info = battleAlly.Info;
		PPreview.ConfirmBtnOn = false;
		PassiveText.text = CharacterList[n].PassiveName;
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(CharacterList[n].Key);
		if (charData.HopeExpertClear >= 1)
		{
			HopeClear.SetActive(value: true);
		}
		else
		{
			HopeClear.SetActive(value: false);
		}
		if (charData.NomalClear >= 1)
		{
			NormalClear.SetActive(value: true);
			HopeClear.SetActive(value: false);
		}
		else
		{
			NormalClear.SetActive(value: false);
		}
		if (charData.ExpertClear >= 1)
		{
			ProficiencyClear.SetActive(value: true);
		}
		else
		{
			ProficiencyClear.SetActive(value: false);
		}
	}

	public void CharacterInfoOff()
	{
		ButtonAlign.SetActive(value: true);
		ButtonAlign.GetComponent<Animator>().Play("On");
		Align.SetActive(value: true);
		Align.GetComponent<Animator>().Play("On");
		InfoWindow.GetComponent<Animator>().Play("Off");
		InfoWindow.SetActive(value: false);
		ChildClear.Clear(InfoBG.transform);
		ChildClear.Clear(IllustObj.transform);
		isInfoOpen = false;
		if (!IsSkillOn)
		{
			Main.StartCoroutine(Co_ChangeLayout(Layouts["CharacterLayout"]));
		}
	}

	public void PassiveBtnMouseOver()
	{
	}

	public void PassiveBtnMouseExit()
	{
	}

	public void CharacterFlipLeft()
	{
		InfoTempNum = SelectNum;
		SelectNum--;
		LevelText.text = "1";
		MasterAudio.PlaySound("SE_ClickButton");
		if (SelectNum < 0)
		{
			SelectNum = 0;
			return;
		}
		while (CharacterList[SelectNum].Lock && !SaveManager.IsUnlock(CharacterList[SelectNum].Key, SaveManager.NowData.unlockList.UnlockCharacter) && !SaveManager.savemanager._DebugMode)
		{
			SelectNum--;
			if (SelectNum < 0)
			{
				SelectNum = InfoTempNum;
				return;
			}
		}
		ChildClear.Clear(InfoBG.transform);
		ChildClear.Clear(IllustObj.transform);
		InfoWindow.GetComponent<Animator>().Rebind();
		InfoWindow.GetComponent<Animator>().Play("InfoView");
		CharacterInfoOn(SelectNum);
	}

	public void CharacterFlipRight()
	{
		InfoTempNum = SelectNum;
		SelectNum++;
		LevelText.text = "1";
		MasterAudio.PlaySound("SE_ClickButton");
		if (SelectNum >= CharacterList.Count)
		{
			SelectNum = CharacterList.Count - 1;
			return;
		}
		while (CharacterList[SelectNum].Lock && !SaveManager.IsUnlock(CharacterList[SelectNum].Key, SaveManager.NowData.unlockList.UnlockCharacter) && !SaveManager.savemanager._DebugMode)
		{
			SelectNum++;
			if (SelectNum >= CharacterList.Count)
			{
				SelectNum = InfoTempNum;
				return;
			}
		}
		ChildClear.Clear(InfoBG.transform);
		ChildClear.Clear(IllustObj.transform);
		InfoWindow.GetComponent<Animator>().Rebind();
		InfoWindow.GetComponent<Animator>().Play("InfoView");
		CharacterInfoOn(SelectNum);
	}

	public void LevelUp()
	{
		if (LevelText.text == "MAX")
		{
			return;
		}
		int num = int.Parse(LevelText.text);
		num++;
		if (num <= Character.MAXLV)
		{
			if (num == Character.MAXLV)
			{
				LevelText.text = "MAX";
			}
			else
			{
				LevelText.text = num.ToString();
			}
			BattleAlly battleAlly = PlayData.TempBattleChar(CharacterList[SelectNum]);
			battleAlly.Info.AllyLevelPlusStat();
			Stat stat = battleAlly.Info.AllyLevelPlusStat(num - 1);
			CharStat[0].numText.text = (CharacterList[SelectNum].ATK.x + stat.atk).ToString();
			CharStat[1].numText.text = (CharacterList[SelectNum].DEF.x + stat.def).ToString();
			CharStat[2].numText.text = (CharacterList[SelectNum].REG.x + stat.reg).ToString();
			CharStat[3].numText.text = (CharacterList[SelectNum].HIT.x + stat.hit).ToString();
			CharStat[4].numText.text = (CharacterList[SelectNum].DODGE.x + stat.dod).ToString();
			CharStat[5].numText.text = (CharacterList[SelectNum].CRI.x + stat.cri).ToString();
			CharStat[6].numText.text = (CharacterList[SelectNum].MAXHP.x + (float)stat.maxhp).ToString();
			Resists[0].text = (CharacterList[SelectNum].RES_DEBUFF.x + stat.RES_DEBUFF).ToString();
			Resists[1].text = (CharacterList[SelectNum].RES_CC.x + stat.RES_CC).ToString();
			Resists[2].text = (CharacterList[SelectNum].RES_DOT.x + stat.RES_DOT).ToString();
			Hits[0].text = (CharacterList[SelectNum].HIT_DEBUFF.x + stat.HIT_DEBUFF).ToString();
			Hits[1].text = (CharacterList[SelectNum].HIT_CC.x + stat.HIT_CC).ToString();
			Hits[2].text = (CharacterList[SelectNum].HIT_DOT.x + stat.HIT_DOT).ToString();
		}
	}

	public void LevelDown()
	{
		int num = 6;
		if (!(LevelText.text == "MAX"))
		{
			num = int.Parse(LevelText.text);
		}
		num--;
		if (num > 0)
		{
			if (num == 1)
			{
				LevelText.text = num.ToString();
				CharStat[0].numText.text = CharacterList[SelectNum].ATK.x.ToString();
				CharStat[1].numText.text = CharacterList[SelectNum].DEF.x.ToString();
				CharStat[2].numText.text = CharacterList[SelectNum].REG.x.ToString();
				CharStat[3].numText.text = CharacterList[SelectNum].HIT.x.ToString();
				CharStat[4].numText.text = CharacterList[SelectNum].DODGE.x.ToString();
				CharStat[5].numText.text = CharacterList[SelectNum].CRI.x.ToString();
				CharStat[6].numText.text = CharacterList[SelectNum].MAXHP.x.ToString();
				Resists[0].text = CharacterList[SelectNum].RES_DEBUFF.x.ToString();
				Resists[1].text = CharacterList[SelectNum].RES_CC.x.ToString();
				Resists[2].text = CharacterList[SelectNum].RES_DOT.x.ToString();
				Hits[0].text = CharacterList[SelectNum].HIT_DEBUFF.x.ToString();
				Hits[1].text = CharacterList[SelectNum].HIT_CC.x.ToString();
				Hits[2].text = CharacterList[SelectNum].HIT_DOT.x.ToString();
			}
			else
			{
				LevelText.text = num.ToString();
				BattleAlly battleAlly = PlayData.TempBattleChar(CharacterList[SelectNum]);
				battleAlly.Info.AllyLevelPlusStat();
				Stat stat = battleAlly.Info.AllyLevelPlusStat(num - 1);
				CharStat[0].numText.text = (CharacterList[SelectNum].ATK.x + stat.atk).ToString();
				CharStat[1].numText.text = (CharacterList[SelectNum].DEF.x + stat.def).ToString();
				CharStat[2].numText.text = (CharacterList[SelectNum].REG.x + stat.reg).ToString();
				CharStat[3].numText.text = (CharacterList[SelectNum].HIT.x + stat.hit).ToString();
				CharStat[4].numText.text = (CharacterList[SelectNum].DODGE.x + stat.dod).ToString();
				CharStat[5].numText.text = (CharacterList[SelectNum].CRI.x + stat.cri).ToString();
				CharStat[6].numText.text = (CharacterList[SelectNum].MAXHP.x + (float)stat.maxhp).ToString();
				Resists[0].text = (CharacterList[SelectNum].RES_DEBUFF.x + stat.RES_DEBUFF).ToString();
				Resists[1].text = (CharacterList[SelectNum].RES_CC.x + stat.RES_CC).ToString();
				Resists[2].text = (CharacterList[SelectNum].RES_DOT.x + stat.RES_DOT).ToString();
				Hits[0].text = (CharacterList[SelectNum].HIT_DEBUFF.x + stat.HIT_DEBUFF).ToString();
				Hits[1].text = (CharacterList[SelectNum].HIT_CC.x + stat.HIT_CC).ToString();
				Hits[2].text = (CharacterList[SelectNum].HIT_DOT.x + stat.HIT_DOT).ToString();
			}
		}
	}

	public void SkillOn()
	{
		IsSkillOn = true;
		bool isLayoutMode = GamepadManager.IsLayoutMode;
		CharacterInfoOff();
		Collect.SelectCategory(1);
		if (isLayoutMode)
		{
			GamepadManager.LayoutStop = false;
			GamepadManager.IsLayoutMode = true;
		}
		Collect_Skill.ChangeCharacterKey(SelectCharacterKey, Click: true);
	}

	private void StatGraph(int atk, int def, int heal, int sup, int debuff, int cc, int dot, int difficulty)
	{
		for (int i = 0; i < CharGraph.Count; i++)
		{
			CharGraph[i].GetComponent<CharacterStatGraph>().Graph[0].SetActive(value: false);
			CharGraph[i].GetComponent<CharacterStatGraph>().Graph[1].SetActive(value: false);
			CharGraph[i].GetComponent<CharacterStatGraph>().Graph[2].SetActive(value: false);
		}
		for (int j = 0; j < atk; j++)
		{
			CharGraph[0].GetComponent<CharacterStatGraph>().Graph[j].SetActive(value: true);
		}
		for (int k = 0; k < def; k++)
		{
			CharGraph[1].GetComponent<CharacterStatGraph>().Graph[k].SetActive(value: true);
		}
		for (int l = 0; l < heal; l++)
		{
			CharGraph[2].GetComponent<CharacterStatGraph>().Graph[l].SetActive(value: true);
		}
		for (int m = 0; m < sup; m++)
		{
			CharGraph[3].GetComponent<CharacterStatGraph>().Graph[m].SetActive(value: true);
		}
		for (int n = 0; n < debuff; n++)
		{
			CharGraph[4].GetComponent<CharacterStatGraph>().Graph[n].SetActive(value: true);
		}
		for (int num = 0; num < cc; num++)
		{
			CharGraph[5].GetComponent<CharacterStatGraph>().Graph[num].SetActive(value: true);
		}
		for (int num2 = 0; num2 < dot; num2++)
		{
			CharGraph[6].GetComponent<CharacterStatGraph>().Graph[num2].SetActive(value: true);
		}
		for (int num3 = 0; num3 < difficulty; num3++)
		{
			CharGraph[7].GetComponent<CharacterStatGraph>().Graph[num3].SetActive(value: true);
		}
		if (difficulty == 1)
		{
			DifficultyText.text = ScriptLocalization.UI_Collections_CharacterInfo.Difficulty_Easy;
		}
		if (difficulty == 2)
		{
			DifficultyText.text = ScriptLocalization.UI_Collections_CharacterInfo.Difficulty_Normal;
		}
		if (difficulty == 3)
		{
			DifficultyText.text = ScriptLocalization.UI_Collections_CharacterInfo.Difficulty_Hard;
		}
	}

	public void IllustViewOn()
	{
		IllustViewObj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_IllustViewUI, AddressableLoadManager.ManageType.EachStage);
		IllustViewObj.GetComponent<IllustView>().Init(CharacterList[SelectNum]);
		IllustViewObj.GetComponent<IllustView>().DeleteFunc = IllustViewOff;
		isIllustOpen = true;
	}

	public void IllustViewOff()
	{
		if (IllustViewObj != null)
		{
			Object.Destroy(IllustViewObj);
		}
		isIllustOpen = false;
	}

	public void FriendShipGiftItemView()
	{
		isFriendShipUIOpen = true;
		UIManager.InstantiateActiveAddressable(UIManager.inst.GiftUI, AddressableLoadManager.ManageType.EachStage).GetComponent<SelectGiftUI>().CC = this;
		GamepadManager.LayoutStop = false;
	}
}

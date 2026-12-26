using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonsterCollection : CollectionBase
{
	private enum Stage
	{
		S1,
		S2,
		S3,
		S4,
		SC
	}

	private enum Page
	{
		First,
		Second
	}

	public enum EPadState
	{
		None,
		Category,
		Monster
	}

	private class MonsterComparer : IComparer<GameObject>
	{
		public int Compare(GameObject x, GameObject y)
		{
			if (x.GetComponent<MonsterPrefab>().IsBoss < y.GetComponent<MonsterPrefab>().IsBoss)
			{
				return -1;
			}
			if (x.GetComponent<MonsterPrefab>().IsBoss > y.GetComponent<MonsterPrefab>().IsBoss)
			{
				return 1;
			}
			return 0;
		}
	}

	[Header("Contain Object")]
	private List<GameObject> Align = new List<GameObject>();

	public GameObject S1Align;

	public GameObject S2Align;

	public GameObject S3Align;

	public GameObject S4Align;

	public GameObject SCAlign;

	public GameObject ButtonAlign;

	public GameObject MonsterPrefab;

	public GameObject IconWindow;

	public List<Sprite> BG;

	public List<Sprite> BossBG;

	private List<string> MonsterKey = new List<string>();

	private List<GameObject> S1_MonsterPrefabList = new List<GameObject>();

	private List<GameObject> S2_MonsterPrefabList = new List<GameObject>();

	private List<GameObject> S3_MonsterPrefabList = new List<GameObject>();

	private List<GameObject> S4_MonsterPrefabList = new List<GameObject>();

	private List<GameObject> SC_MonsterPrefabList = new List<GameObject>();

	private List<GameObject> NowMonsterList = new List<GameObject>();

	public List<GDEEnemyData> MonsterList = new List<GDEEnemyData>();

	public List<GDEEnemyData> AllList = new List<GDEEnemyData>();

	private List<GDEEnemyData> S1List = new List<GDEEnemyData>();

	private List<GDEEnemyData> S2List = new List<GDEEnemyData>();

	private List<GDEEnemyData> S3List = new List<GDEEnemyData>();

	private List<GDEEnemyData> S4List = new List<GDEEnemyData>();

	private List<GDEEnemyData> SCList = new List<GDEEnemyData>();

	public List<RectTransform> Categories = new List<RectTransform>();

	[Header("Contain UI")]
	private List<PageNum> PageNumList = new List<PageNum>();

	public List<GameObject> PageFlipBtn;

	public GameObject StageAlign;

	public Image S1Image;

	public GameObject S1BG;

	public TextMeshProUGUI S1Text;

	public Image S2Image;

	public GameObject S2BG;

	public TextMeshProUGUI S2Text;

	public Image S3Image;

	public GameObject S3BG;

	public TextMeshProUGUI S3Text;

	public Image S4Image;

	public GameObject S4BG;

	public TextMeshProUGUI S4Text;

	public Image SCImage;

	public GameObject SCBG;

	public TextMeshProUGUI SCText;

	public GameObject StageSelectEffect;

	[Header("Info UI")]
	public TextMeshProUGUI MonsterNameText;

	public TextMeshProUGUI MonsterSubNameText;

	public TextMeshProUGUI MonsterStageText;

	public TextMeshProUGUI MonsterStory;

	public Image MonsterImage;

	public GameObject InfoWindow;

	public List<GameObject> MonsterInfoFlipBtn;

	public GameObject Def;

	public GameObject Dod;

	public TextMeshProUGUI DefText;

	public TextMeshProUGUI DodText;

	public TextMeshProUGUI DebText;

	public TextMeshProUGUI CCText;

	public TextMeshProUGUI DotText;

	public Button DataResetBtn;

	private bool CrimsonDataOn;

	private int InfoTempNum;

	private Stage stage;

	private Page S1Page;

	private Page S2Page;

	private Page S3Page;

	private Page S4Page;

	private Page SCPage;

	private int PNum;

	private int PageCount = 10;

	private int InfoSelectNum;

	private int PageIndex;

	public EPadState PadState;

	[SerializeField]
	private int PadIndex_Monster;

	private int PadIndex_Cate;

	private int NowAlignIndex;

	private Vector2 _PadSize = Vector2.one;

	private List<Transform> CategoryTransformList = new List<Transform>();

	public bool isInfoOpen;

	public bool CantDestroy
	{
		get
		{
			if (!GamepadManager.IsLayoutMode)
			{
				return false;
			}
			if (Layouts.Count > 0 && GamepadManager.Get() == Layouts["MonsterLayout"])
			{
				return true;
			}
			return false;
		}
	}

	private void Start()
	{
		Init();
	}

	private void Update()
	{
		if (GamepadManager.IsLayoutMode && Layouts.Count > 0 && GamepadManager.Get() == Layouts["MonsterLayout"])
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
		GamepadManager.LayoutStop = isInfoOpen;
		if (GamepadManager.Get() != Layouts["MonsterLayout"])
		{
			return;
		}
		if (isInfoOpen)
		{
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				if (Input.GetKeyDown(KeyCode.A) || Collections.Scroll > 0f || Input.GetKeyDown(KeyCode.LeftArrow))
				{
					LeftMonsterInfoFlipBtnMouseClick();
				}
				if (Input.GetKeyDown(KeyCode.D) || Collections.Scroll < 0f || Input.GetKeyDown(KeyCode.RightArrow))
				{
					RightMonsterInfoFlipBtnMouseClick();
				}
			}
			else
			{
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Collections.Scroll > 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]))
				{
					LeftMonsterInfoFlipBtnMouseClick();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Collections.Scroll < 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
				{
					RightMonsterInfoFlipBtnMouseClick();
				}
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
			{
				LeftMonsterInfoFlipBtnMouseClick();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
			{
				RightMonsterInfoFlipBtnMouseClick();
			}
		}
		else if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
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
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY) && DataResetBtn.gameObject.activeInHierarchy)
		{
			SetCrimsonData();
		}
	}

	public void ChangeToCategoryLayout()
	{
		int targetIndex = 0;
		for (int i = 0; i < CategoryTransformList.Count; i++)
		{
			if (CategoryTransformList[i].gameObject.activeSelf)
			{
				targetIndex = i;
				break;
			}
		}
		GamepadManager.SetTargetIndex(targetIndex);
		GamepadManager.ChangeLayout(Layouts["CategoryLayout"], IndexChange: true);
	}

	private void Init()
	{
		Align.Add(S1Align);
		Align.Add(S2Align);
		Align.Add(SCAlign);
		Align.Add(S3Align);
		Align.Add(S4Align);
		CategoryTransformList.Add(S1BG.transform);
		CategoryTransformList.Add(S2BG.transform);
		CategoryTransformList.Add(SCBG.transform);
		CategoryTransformList.Add(S3BG.transform);
		CategoryTransformList.Add(S4BG.transform);
		PadLayout padLayout = new PadLayout();
		padLayout.Index = GamepadManager.LayoutMax;
		padLayout.LayoutType = typeof(MonsterCollection);
		padLayout.TargetType = typeof(Image);
		padLayout.ColumnNum = 1;
		padLayout.CanChangeLayout = false;
		padLayout.OnlyMoveVertical = true;
		foreach (RectTransform category in Categories)
		{
			padLayout.Targets.Add(category);
		}
		Vector2 size = new Vector2(60f, 60f);
		padLayout.Size = size;
		PadLayout padLayout2 = new PadLayout();
		padLayout2.ColumnNum = 5;
		padLayout2.Index = GamepadManager.LayoutMax;
		padLayout2.LayoutType = typeof(MonsterCollection);
		padLayout2.TargetType = typeof(MonsterPrefab);
		padLayout2.CanChangeLayout = false;
		padLayout2.PageChangeNum = 6;
		size = new Vector2(MonsterPrefab.GetComponent<RectTransform>().sizeDelta.x + 25f, MonsterPrefab.GetComponent<RectTransform>().sizeDelta.y + 25f);
		padLayout2.Size = size;
		Layouts.Add("CategoryLayout", padLayout);
		Layouts.Add("MonsterLayout", padLayout2);
		GamepadManager.Add(padLayout);
		GamepadManager.Add(padLayout2);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(padLayout);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Enemy, out MonsterKey);
		foreach (string item2 in MonsterKey)
		{
			GDEEnemyData item = new GDEEnemyData(item2);
			MonsterList.Add(item);
		}
		for (int i = 0; i < MonsterList.Count; i++)
		{
			if (MonsterList[i].CollactionEnemy == 1)
			{
				S1List.Add(MonsterList[i]);
			}
			if (MonsterList[i].CollactionEnemy == 2)
			{
				S2List.Add(MonsterList[i]);
			}
			if (MonsterList[i].CollactionEnemy == 3)
			{
				S3List.Add(MonsterList[i]);
			}
			if (MonsterList[i].CollactionEnemy == 4)
			{
				S4List.Add(MonsterList[i]);
			}
			if (MonsterList[i].CollactionEnemy == 5)
			{
				SCList.Add(MonsterList[i]);
			}
		}
		foreach (GDEEnemyData s in S1List)
		{
			AllList.Add(s);
		}
		foreach (GDEEnemyData s2 in S2List)
		{
			AllList.Add(s2);
		}
		foreach (GDEEnemyData s3 in S3List)
		{
			AllList.Add(s3);
		}
		foreach (GDEEnemyData s4 in S4List)
		{
			AllList.Add(s4);
		}
		foreach (GDEEnemyData sC in SCList)
		{
			AllList.Add(sC);
		}
		for (int j = 0; j < AllList.Count; j++)
		{
			if (AllList[j].CollactionEnemy == 1)
			{
				GameObject gameObject = Object.Instantiate(MonsterPrefab, S1Align.transform);
				MonsterPrefab component = gameObject.GetComponent<MonsterPrefab>();
				component.MonsterName.text = AllList[j].name;
				AddressableLoadManager.LoadAsyncAction(AllList[j].CollactionSprite_Cover_Path, AddressableLoadManager.ManageType.Collection, component.MonsterImage);
				component.Index = j;
				component.BG.sprite = BG[0];
				component.IsBoss = 0;
				component.MyData = AllList[j];
				if (AllList[j].Key == "S1_BossDorchiX")
				{
					string text = AllList[j].name;
					text = text.Replace("&sirdochixroman", Misc.ToRoman(SaveManager.NowData.DorchiKill + 2));
					text = text.Replace("&sirdochix", (SaveManager.NowData.DorchiKill + 2).ToString());
					text = text.Replace("&a", (SaveManager.NowData.DorchiKill + 2).ToString());
					component.MonsterName.text = text;
				}
				if (AllList[j].Boss)
				{
					component.BG.sprite = BossBG[0];
					component.BossEffect.SetActive(value: true);
					component.MonsterName.fontSize = 25f;
					component.MonsterName.fontStyle = FontStyles.Bold;
					component.Line.GetComponent<Image>().sprite = component.BossLine;
					component.IsBoss = 1;
				}
				if (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[j].Key) && !SaveManager.savemanager._DebugMode)
				{
					component.Found = false;
					component.MonsterImage.GetComponent<_2dxFX_Color>().enabled = true;
					gameObject.GetComponent<CanvasGroup>().alpha = 0.7f;
					component.MonsterName.text = ScriptLocalization.UI_Collections.Unknown;
				}
				S1_MonsterPrefabList.Add(gameObject);
			}
			if (AllList[j].CollactionEnemy == 2)
			{
				GameObject gameObject2 = Object.Instantiate(MonsterPrefab, S2Align.transform);
				MonsterPrefab component2 = gameObject2.GetComponent<MonsterPrefab>();
				component2.MonsterName.text = AllList[j].name;
				string path = AllList[j].CollactionSprite_Cover_Path;
				if (AllList[j].Key == GDEItemKeys.Enemy_S2_Shiranui && SaveManager.NowData.GameOptions.DLCBossIllustChange)
				{
					path = "Assets/GDEDatas/Image/Collections/Monster/Illust/S2_Shiranui_2.png";
				}
				AddressableLoadManager.LoadAsyncAction(path, AddressableLoadManager.ManageType.Collection, component2.MonsterImage);
				component2.Index = j;
				component2.BG.sprite = BG[1];
				component2.IsBoss = 0;
				component2.MyData = AllList[j];
				if (AllList[j].Boss)
				{
					component2.BG.sprite = BossBG[1];
					component2.BossEffect.SetActive(value: true);
					component2.MonsterName.fontSize = 25f;
					component2.MonsterName.fontStyle = FontStyles.Bold;
					component2.Line.GetComponent<Image>().sprite = component2.BossLine;
					component2.IsBoss = 1;
				}
				if (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[j].Key) && !SaveManager.savemanager._DebugMode)
				{
					component2.Found = false;
					component2.MonsterImage.GetComponent<_2dxFX_Color>().enabled = true;
					gameObject2.GetComponent<CanvasGroup>().alpha = 0.7f;
					component2.MonsterName.text = ScriptLocalization.UI_Collections.Unknown;
				}
				S2_MonsterPrefabList.Add(gameObject2);
			}
			if (AllList[j].CollactionEnemy == 3)
			{
				GameObject gameObject3 = Object.Instantiate(MonsterPrefab, S3Align.transform);
				MonsterPrefab component3 = gameObject3.GetComponent<MonsterPrefab>();
				component3.MonsterName.text = AllList[j].name;
				AddressableLoadManager.LoadAsyncAction(AllList[j].CollactionSprite_Cover_Path, AddressableLoadManager.ManageType.Collection, component3.MonsterImage);
				component3.Index = j;
				component3.BG.sprite = BG[2];
				component3.IsBoss = 0;
				component3.MyData = AllList[j];
				if (AllList[j].Boss)
				{
					component3.BG.sprite = BossBG[2];
					component3.BossEffect.SetActive(value: true);
					component3.MonsterName.fontSize = 25f;
					component3.MonsterName.fontStyle = FontStyles.Bold;
					component3.Line.GetComponent<Image>().sprite = component3.BossLine;
					component3.IsBoss = 1;
				}
				if (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[j].Key) && !SaveManager.savemanager._DebugMode)
				{
					component3.Found = false;
					component3.MonsterImage.GetComponent<_2dxFX_Color>().enabled = true;
					gameObject3.GetComponent<CanvasGroup>().alpha = 0.7f;
					component3.MonsterName.text = ScriptLocalization.UI_Collections.Unknown;
				}
				S3_MonsterPrefabList.Add(gameObject3);
			}
			if (AllList[j].CollactionEnemy == 4)
			{
				GameObject gameObject4 = Object.Instantiate(MonsterPrefab, S4Align.transform);
				MonsterPrefab component4 = gameObject4.GetComponent<MonsterPrefab>();
				component4.MonsterName.text = AllList[j].name;
				AddressableLoadManager.LoadAsyncAction(AllList[j].CollactionSprite_Cover_Path, AddressableLoadManager.ManageType.Collection, component4.MonsterImage);
				component4.Index = j;
				component4.BG.sprite = BG[3];
				component4.IsBoss = 0;
				component4.MyData = AllList[j];
				if (AllList[j].Boss)
				{
					component4.BG.sprite = BossBG[3];
					component4.BossEffect.SetActive(value: true);
					component4.MonsterName.fontSize = 25f;
					component4.MonsterName.fontStyle = FontStyles.Bold;
					component4.Line.GetComponent<Image>().sprite = component4.BossLine;
					component4.IsBoss = 1;
				}
				if (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[j].Key) && !SaveManager.savemanager._DebugMode)
				{
					component4.Found = false;
					component4.MonsterImage.GetComponent<_2dxFX_Color>().enabled = true;
					gameObject4.GetComponent<CanvasGroup>().alpha = 0.7f;
					component4.MonsterName.text = ScriptLocalization.UI_Collections.Unknown;
				}
				S4_MonsterPrefabList.Add(gameObject4);
			}
			if (AllList[j].CollactionEnemy == 5)
			{
				GameObject gameObject5 = Object.Instantiate(MonsterPrefab, SCAlign.transform);
				MonsterPrefab component5 = gameObject5.GetComponent<MonsterPrefab>();
				component5.MonsterName.text = AllList[j].name;
				AddressableLoadManager.LoadAsyncAction(AllList[j].CollactionSprite_Cover_Path, AddressableLoadManager.ManageType.Collection, component5.MonsterImage);
				component5.Index = j;
				component5.BG.sprite = BG[4];
				component5.IsBoss = 0;
				component5.MyData = AllList[j];
				if (AllList[j].Boss)
				{
					component5.BG.sprite = BossBG[4];
					component5.BossEffect.SetActive(value: true);
					component5.MonsterName.fontSize = 25f;
					component5.MonsterName.fontStyle = FontStyles.Bold;
					component5.Line.GetComponent<Image>().sprite = component5.BossLine;
					component5.IsBoss = 1;
				}
				if (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[j].Key) && !SaveManager.savemanager._DebugMode)
				{
					component5.Found = false;
					component5.MonsterImage.GetComponent<_2dxFX_Color>().enabled = true;
					gameObject5.GetComponent<CanvasGroup>().alpha = 0.7f;
					component5.MonsterName.text = ScriptLocalization.UI_Collections.Unknown;
				}
				SC_MonsterPrefabList.Add(gameObject5);
			}
		}
		SortAlign(S1Align);
		SortAlign(S2Align);
		SortAlign(S3Align);
		SortAlign(S4Align);
		SortAlign(SCAlign);
		AllList.Clear();
		for (int k = 0; k < S1Align.transform.childCount; k++)
		{
			AllList.Add(S1Align.transform.GetChild(k).GetComponent<MonsterPrefab>().MyData);
		}
		for (int l = 0; l < S2Align.transform.childCount; l++)
		{
			AllList.Add(S2Align.transform.GetChild(l).GetComponent<MonsterPrefab>().MyData);
		}
		for (int m = 0; m < S3Align.transform.childCount; m++)
		{
			AllList.Add(S3Align.transform.GetChild(m).GetComponent<MonsterPrefab>().MyData);
		}
		for (int n = 0; n < S4Align.transform.childCount; n++)
		{
			AllList.Add(S4Align.transform.GetChild(n).GetComponent<MonsterPrefab>().MyData);
		}
		for (int num = 0; num < SCAlign.transform.childCount; num++)
		{
			AllList.Add(SCAlign.transform.GetChild(num).GetComponent<MonsterPrefab>().MyData);
		}
		PageNumInit();
		NowPageNum = -1;
		InitPageNum(0);
		ChangeStage(S1Align, PageNumList, Stage.S1, First: true);
		if (SaveManager.NowData.CrimsonEnter || SaveManager.savemanager._DebugMode)
		{
			SCText.text = ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson;
		}
		base.gameObject.SetActive(value: false);
	}

	private void PageNumInit()
	{
		int num = 0;
		foreach (GameObject item in Align)
		{
			if (item.transform.childCount > num)
			{
				num = item.transform.childCount;
			}
		}
		PageIndex = num / PageCount;
		if (num % PageCount == 0)
		{
			PageIndex--;
		}
		for (int i = 0; i <= PageIndex; i++)
		{
			GameObject g = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			g.GetComponent<PageNum>().Index = i;
			g.GetComponent<PageNum>().MyButton.onClick.AddListener(delegate
			{
				InitPageNum(g.GetComponent<PageNum>().Index);
			});
			g.GetComponent<PageNum>().Init();
			g.GetComponent<PageNum>().Main = this;
			PageNumList.Add(g.GetComponent<PageNum>());
		}
		RightBtn.transform.SetParent(ButtonAlign.transform);
	}

	private void SortAlign(GameObject align)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < align.transform.childCount; i++)
		{
			list.Add(align.transform.GetChild(i).gameObject);
		}
		list.Sort(new MonsterComparer());
		int num;
		for (num = 0; num < align.transform.childCount; num++)
		{
			align.transform.GetChild(num).SetParent(null);
			num--;
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].transform.SetParent(align.transform);
			if (align == S1Align)
			{
				list[j].GetComponent<MonsterPrefab>().Index = j;
			}
			if (align == S2Align)
			{
				list[j].GetComponent<MonsterPrefab>().Index = j + S1Align.transform.childCount;
			}
			if (align == S3Align)
			{
				list[j].GetComponent<MonsterPrefab>().Index = j + S1Align.transform.childCount + S2Align.transform.childCount;
			}
			if (align == S4Align)
			{
				list[j].GetComponent<MonsterPrefab>().Index = j + S1Align.transform.childCount + S2Align.transform.childCount + S3Align.transform.childCount;
			}
			if (align == SCAlign)
			{
				list[j].GetComponent<MonsterPrefab>().Index = j + S1Align.transform.childCount + S2Align.transform.childCount + S3Align.transform.childCount + S4Align.transform.childCount;
			}
		}
	}

	private void ChangeStage(GameObject align, List<PageNum> pNum, Stage _stage, bool First = false)
	{
		foreach (GameObject item in Align)
		{
			item.SetActive(value: false);
		}
		stage = _stage;
		if (stage == Stage.SC)
		{
			DataResetBtn.gameObject.SetActive(value: true);
		}
		else
		{
			DataResetBtn.gameObject.SetActive(value: false);
		}
		align.SetActive(value: true);
		foreach (PageNum item2 in pNum)
		{
			item2.gameObject.SetActive(value: true);
		}
		Layouts["MonsterLayout"].Targets.Clear();
		for (int i = 0; i < align.transform.childCount; i++)
		{
			Layouts["MonsterLayout"].Targets.Add(align.transform.GetChild(i).GetComponent<RectTransform>());
			if (i < PageCount)
			{
				align.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				align.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		PageIndex = align.transform.childCount / PageCount;
		for (int j = 0; j < PageNumList.Count; j++)
		{
			PageNumList[j].gameObject.SetActive(value: false);
		}
		for (int k = 0; k <= PageIndex; k++)
		{
			PageNumList[k].gameObject.SetActive(value: true);
		}
		NowPageNum = -1;
		InitPageNum(0);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(Layouts["MonsterLayout"], IndexChange: true);
	}

	private IEnumerator Co_ChangeLayout(PadLayout p)
	{
		yield return null;
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(p, IndexChange: true);
	}

	public void S1MouseOver()
	{
		if (stage != Stage.S1)
		{
			S1BG.SetActive(value: false);
			S1Image.GetComponent<CanvasGroup>().alpha = 1f;
			S1Text.fontSize = 18f;
			S1Text.fontStyle = FontStyles.Normal;
			S1Text.color = Color.white;
		}
	}

	public void S1MouseExit()
	{
		if (stage != Stage.S1)
		{
			S1BG.SetActive(value: false);
			S1Image.GetComponent<CanvasGroup>().alpha = 0.3f;
			S1Text.fontSize = 18f;
			S1Text.fontStyle = FontStyles.Normal;
			S1Text.color = Color.gray;
		}
	}

	public void S1MouseClick()
	{
		stage = Stage.S1;
		MasterAudio.PlaySound("SE_ClickButton");
		S1BG.SetActive(value: true);
		S1Image.GetComponent<CanvasGroup>().alpha = 1f;
		S1Text.fontSize = 23f;
		S1Text.fontStyle = FontStyles.Bold;
		S1Text.color = Color.white;
		ChangeStage(S1Align, PageNumList, Stage.S1);
		S1Page = Page.First;
		PNum = 0;
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[0].Click();
		StageSelectEffect.transform.DOMoveY(S1BG.transform.position.y, 0.1f);
		S2MouseExit();
		S3MouseExit();
		S4MouseExit();
		SCMouseExit();
	}

	public void InitPageNum(int n)
	{
		if (NowPageNum == n)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[n].Click();
		GameObject gameObject = null;
		if (stage == Stage.S1)
		{
			gameObject = S1Align;
		}
		if (stage == Stage.S2)
		{
			gameObject = S2Align;
		}
		if (stage == Stage.S3)
		{
			gameObject = S3Align;
		}
		if (stage == Stage.S4)
		{
			gameObject = S4Align;
		}
		if (stage == Stage.SC)
		{
			gameObject = SCAlign;
		}
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				gameObject.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				gameObject.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
	}

	public void S2MouseOver()
	{
		if (stage != Stage.S2)
		{
			S2BG.SetActive(value: false);
			S2Image.GetComponent<CanvasGroup>().alpha = 1f;
			S2Text.fontSize = 18f;
			S2Text.fontStyle = FontStyles.Normal;
			S2Text.color = Color.white;
		}
	}

	public void S2MouseExit()
	{
		if (stage != Stage.S2)
		{
			S2BG.SetActive(value: false);
			S2Image.GetComponent<CanvasGroup>().alpha = 0.3f;
			S2Text.fontSize = 18f;
			S2Text.fontStyle = FontStyles.Normal;
			S2Text.color = Color.gray;
		}
	}

	public void S2MouseClick()
	{
		stage = Stage.S2;
		MasterAudio.PlaySound("SE_ClickButton");
		S2BG.SetActive(value: true);
		S2Image.GetComponent<CanvasGroup>().alpha = 1f;
		S2Text.fontSize = 23f;
		S2Text.fontStyle = FontStyles.Bold;
		S2Text.color = Color.white;
		ChangeStage(S2Align, PageNumList, Stage.S2);
		S2Page = Page.First;
		PNum = 0;
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[0].Click();
		StageSelectEffect.transform.DOMoveY(S2BG.transform.position.y, 0.1f);
		S1MouseExit();
		S3MouseExit();
		S4MouseExit();
		SCMouseExit();
	}

	public void S3MouseOver()
	{
		if (stage != Stage.S3)
		{
			S3BG.SetActive(value: false);
			S3Image.GetComponent<CanvasGroup>().alpha = 1f;
			S3Text.fontSize = 18f;
			S3Text.fontStyle = FontStyles.Normal;
			S3Text.color = Color.white;
		}
	}

	public void S3MouseExit()
	{
		if (stage != Stage.S3)
		{
			S3BG.SetActive(value: false);
			S3Image.GetComponent<CanvasGroup>().alpha = 0.3f;
			S3Text.fontSize = 18f;
			S3Text.fontStyle = FontStyles.Normal;
			S3Text.color = Color.gray;
		}
	}

	public void S3MouseClick()
	{
		stage = Stage.S3;
		MasterAudio.PlaySound("SE_ClickButton");
		S3BG.SetActive(value: true);
		S3Image.GetComponent<CanvasGroup>().alpha = 1f;
		S3Text.fontSize = 23f;
		S3Text.fontStyle = FontStyles.Bold;
		S3Text.color = Color.white;
		ChangeStage(S3Align, PageNumList, Stage.S3);
		S3Page = Page.First;
		PNum = 0;
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[0].Click();
		StageSelectEffect.transform.DOMoveY(S3BG.transform.position.y, 0.1f);
		S1MouseExit();
		S2MouseExit();
		S4MouseExit();
		SCMouseExit();
	}

	public void S4MouseOver()
	{
		if (stage != Stage.S4)
		{
			S4BG.SetActive(value: false);
			S4Image.GetComponent<CanvasGroup>().alpha = 1f;
			S4Text.fontSize = 18f;
			S4Text.fontStyle = FontStyles.Normal;
			S4Text.color = Color.white;
		}
	}

	public void S4MouseExit()
	{
		if (stage != Stage.S4)
		{
			S4BG.SetActive(value: false);
			S4Image.GetComponent<CanvasGroup>().alpha = 0.3f;
			S4Text.fontSize = 18f;
			S4Text.fontStyle = FontStyles.Normal;
			S4Text.color = Color.gray;
		}
	}

	public void S4MouseClick()
	{
		stage = Stage.S4;
		MasterAudio.PlaySound("SE_ClickButton");
		S4BG.SetActive(value: true);
		S4Image.GetComponent<CanvasGroup>().alpha = 1f;
		S4Text.fontSize = 23f;
		S4Text.fontStyle = FontStyles.Bold;
		S4Text.color = Color.white;
		ChangeStage(S4Align, PageNumList, Stage.S4);
		S4Page = Page.First;
		PNum = 0;
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[0].Click();
		StageSelectEffect.transform.DOMoveY(S4BG.transform.position.y, 0.1f);
		S1MouseExit();
		S2MouseExit();
		S3MouseExit();
		SCMouseExit();
	}

	public void SCMouseOver()
	{
		if (stage != Stage.SC && (SaveManager.NowData.CrimsonEnter || SaveManager.savemanager._DebugMode))
		{
			SCBG.SetActive(value: false);
			SCImage.GetComponent<CanvasGroup>().alpha = 1f;
			SCText.fontSize = 18f;
			SCText.fontStyle = FontStyles.Normal;
			SCText.color = Color.white;
		}
	}

	public void SCMouseExit()
	{
		if (stage != Stage.SC && (SaveManager.NowData.CrimsonEnter || SaveManager.savemanager._DebugMode))
		{
			SCBG.SetActive(value: false);
			SCImage.GetComponent<CanvasGroup>().alpha = 0.3f;
			SCText.fontSize = 18f;
			SCText.fontStyle = FontStyles.Normal;
			SCText.color = Color.gray;
		}
	}

	public void SCMouseClick()
	{
		if (!SaveManager.NowData.CrimsonEnter && !SaveManager.savemanager._DebugMode)
		{
			return;
		}
		stage = Stage.SC;
		MasterAudio.PlaySound("SE_ClickButton");
		SCBG.SetActive(value: true);
		SCImage.GetComponent<CanvasGroup>().alpha = 1f;
		SCText.fontSize = 23f;
		SCText.fontStyle = FontStyles.Bold;
		SCText.color = Color.white;
		ChangeStage(SCAlign, PageNumList, Stage.SC);
		SCPage = Page.First;
		PNum = 0;
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[0].Click();
		StageSelectEffect.transform.DOMoveY(SCBG.transform.position.y, 0.1f);
		S1MouseExit();
		S2MouseExit();
		S3MouseExit();
		S4MouseExit();
	}

	public void MonsterInfoOn(int n)
	{
		isInfoOpen = true;
		InfoSelectNum = n;
		MonsterNameText.text = AllList[n].name;
		MonsterSubNameText.text = AllList[n].SubName;
		MasterAudio.PlaySound("SE_ClickButton");
		if (AllList[n].Key == "S1_BossDorchiX")
		{
			string text = AllList[n].name;
			text = text.Replace("&sirdochixroman", Misc.ToRoman(SaveManager.NowData.DorchiKill + 2));
			text = text.Replace("&sirdochix", (SaveManager.NowData.DorchiKill + 2).ToString());
			text = text.Replace("&a", (SaveManager.NowData.DorchiKill + 2).ToString());
			MonsterNameText.text = text;
		}
		GameObject gameObject = AddressableLoadManager.LoadAsyncCompletion<GameObject>(AllList[n].BattleObject_Path, AddressableLoadManager.ManageType.Collection);
		if (gameObject.GetComponent<EnemyCustom>().CollectionSprite != null)
		{
			MonsterImage.sprite = gameObject.GetComponent<EnemyCustom>().CollectionSprite;
		}
		else
		{
			MonsterImage.sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
		}
		if (AllList[n].Key == GDEItemKeys.Enemy_S2_Shiranui)
		{
			string text2 = "";
			text2 = ((!SaveManager.NowData.GameOptions.DLCBossIllustChange) ? "Assets/Battle/EnemyIlus/Shiranui_nomal.png" : "Assets/Battle/EnemyIlus/Shiranui.png");
			AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Collection, MonsterImage);
		}
		MonsterImage.SetNativeSize();
		LoadMonsterStat(n);
		InfoWindow.SetActive(value: true);
		InfoWindow.GetComponent<Animator>().Play("InfoView");
		IconWindow.GetComponent<Animator>().Play("Off");
		IconWindow.SetActive(value: false);
		ButtonAlign.GetComponent<Animator>().Play("Off");
		ButtonAlign.SetActive(value: false);
		switch (stage)
		{
		case Stage.S1:
			S1Align.GetComponent<Animator>().Play("Off");
			S1Align.SetActive(value: false);
			break;
		case Stage.S2:
			S2Align.GetComponent<Animator>().Play("Off");
			S2Align.SetActive(value: false);
			break;
		case Stage.S3:
			S3Align.GetComponent<Animator>().Play("Off");
			S3Align.SetActive(value: false);
			break;
		case Stage.S4:
			S4Align.GetComponent<Animator>().Play("Off");
			S4Align.SetActive(value: false);
			break;
		case Stage.SC:
			SCAlign.GetComponent<Animator>().Play("Off");
			SCAlign.SetActive(value: false);
			break;
		}
		switch (AllList[n].CollactionEnemy)
		{
		case 1:
			MonsterStageText.text = "1st";
			break;
		case 2:
			MonsterStageText.text = "2nd";
			break;
		case 3:
			MonsterStageText.text = "3rd";
			break;
		case 4:
			MonsterStageText.text = "4th";
			break;
		case 5:
			MonsterStageText.text = "Crimson";
			break;
		}
	}

	private void LoadMonsterStat(int n)
	{
		if (AllList[n].def == 0)
		{
			Def.SetActive(value: false);
		}
		else
		{
			Def.SetActive(value: true);
		}
		if (AllList[n].dodge == 0)
		{
			Dod.SetActive(value: false);
		}
		else
		{
			Dod.SetActive(value: true);
		}
		CrimsonDataOn = false;
		DefText.text = AllList[n].def.ToString();
		DodText.text = AllList[n].dodge.ToString();
		DebText.text = AllList[n].RES_DEBUFF.ToString();
		CCText.text = AllList[n].RES_CC.ToString();
		DotText.text = AllList[n].RES_DOT.ToString();
		if (stage == Stage.SC)
		{
			MonsterStory.text = "<No Data>";
		}
		else
		{
			MonsterStory.text = AllList[n].EnemyStory;
		}
	}

	public void MonsterInfoOff()
	{
		ButtonAlign.SetActive(value: true);
		ButtonAlign.GetComponent<Animator>().Play("On");
		switch (stage)
		{
		case Stage.S1:
			S1Align.GetComponent<Animator>().Play("On");
			S1Align.SetActive(value: true);
			break;
		case Stage.S2:
			S2Align.GetComponent<Animator>().Play("On");
			S2Align.SetActive(value: true);
			break;
		case Stage.S3:
			S3Align.GetComponent<Animator>().Play("On");
			S3Align.SetActive(value: true);
			break;
		case Stage.S4:
			S4Align.GetComponent<Animator>().Play("On");
			S4Align.SetActive(value: true);
			break;
		case Stage.SC:
			SCAlign.GetComponent<Animator>().Play("On");
			SCAlign.SetActive(value: true);
			break;
		}
		IconWindow.SetActive(value: true);
		IconWindow.GetComponent<Animator>().Play("On");
		InfoWindow.GetComponent<Animator>().Play("Off");
		InfoWindow.SetActive(value: false);
		isInfoOpen = false;
	}

	public void LeftMonsterInfoFlipBtnMouseOver()
	{
		MonsterInfoFlipBtn[0].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void LeftMonsterInfoFlipBtnMouseExit()
	{
		MonsterInfoFlipBtn[0].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void LeftMonsterInfoFlipBtnMouseClick()
	{
		InfoTempNum = InfoSelectNum;
		switch (AllList[InfoSelectNum].CollactionEnemy)
		{
		case 1:
			InfoSelectNum--;
			if (InfoSelectNum < 0)
			{
				InfoSelectNum = 0;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum--;
				if (InfoSelectNum < 0)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "1st";
			break;
		case 2:
			InfoSelectNum--;
			if (InfoSelectNum < S1List.Count)
			{
				InfoSelectNum = S1List.Count;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum--;
				if (InfoSelectNum < S1List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "2nd";
			break;
		case 3:
			InfoSelectNum--;
			if (InfoSelectNum < S1List.Count + S2List.Count)
			{
				InfoSelectNum = S1List.Count + S2List.Count;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum--;
				if (InfoSelectNum < S1List.Count + S2List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "3rd";
			break;
		case 4:
			InfoSelectNum--;
			if (InfoSelectNum < S1List.Count + S2List.Count + S3List.Count)
			{
				InfoSelectNum = S1List.Count + S2List.Count + S3List.Count;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum--;
				if (InfoSelectNum < S1List.Count + S2List.Count + S3List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "4th";
			break;
		case 5:
			InfoSelectNum--;
			if (InfoSelectNum < S1List.Count + S2List.Count + S3List.Count + S4List.Count)
			{
				InfoSelectNum = S1List.Count + S2List.Count + S3List.Count + S4List.Count;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum--;
				if (InfoSelectNum < S1List.Count + S2List.Count + S3List.Count + S4List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "Crimson";
			break;
		}
		InfoWindow.GetComponent<Animator>().Rebind();
		InfoWindow.GetComponent<Animator>().Play("InfoView");
		isInfoOpen = true;
		MonsterNameText.text = AllList[InfoSelectNum].name;
		MonsterSubNameText.text = AllList[InfoSelectNum].SubName;
		MasterAudio.PlaySound("SE_ClickButton");
		if (AllList[InfoSelectNum].Key == "S1_BossDorchiX")
		{
			MonsterNameText.text = AllList[InfoSelectNum].name.Replace("&sirdochixroman", Misc.ToRoman(SaveManager.NowData.DorchiKill + 2));
			MonsterNameText.text = AllList[InfoSelectNum].name.Replace("&sirdochix", (SaveManager.NowData.DorchiKill + 2).ToString());
			MonsterNameText.text = AllList[InfoSelectNum].name.Replace("&a", (SaveManager.NowData.DorchiKill + 2).ToString());
		}
		GameObject gameObject = AddressableLoadManager.LoadAsyncCompletion<GameObject>(AllList[InfoSelectNum].BattleObject_Path, AddressableLoadManager.ManageType.Collection);
		if (gameObject.GetComponent<EnemyCustom>().CollectionSprite != null)
		{
			MonsterImage.sprite = gameObject.GetComponent<EnemyCustom>().CollectionSprite;
		}
		else
		{
			MonsterImage.sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
		}
		if (AllList[InfoSelectNum].Key == GDEItemKeys.Enemy_S2_Shiranui)
		{
			string text = "";
			text = ((!SaveManager.NowData.GameOptions.DLCBossIllustChange) ? "Assets/Battle/EnemyIlus/Shiranui_nomal.png" : "Assets/Battle/EnemyIlus/Shiranui.png");
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Collection, MonsterImage);
		}
		MonsterImage.SetNativeSize();
		LoadMonsterStat(InfoSelectNum);
	}

	public void RightMonsterInfoFlipBtnMouseOver()
	{
		MonsterInfoFlipBtn[1].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void RightMonsterInfoFlipBtnMouseExit()
	{
		MonsterInfoFlipBtn[1].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void RightMonsterInfoFlipBtnMouseClick()
	{
		InfoTempNum = InfoSelectNum;
		switch (AllList[InfoSelectNum].CollactionEnemy)
		{
		case 1:
			InfoSelectNum++;
			if (InfoSelectNum >= S1List.Count)
			{
				InfoSelectNum = S1List.Count - 1;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum++;
				if (InfoSelectNum >= S1List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "1st";
			break;
		case 2:
			InfoSelectNum++;
			if (InfoSelectNum >= S1List.Count + S2List.Count)
			{
				InfoSelectNum = S1List.Count + S2List.Count - 1;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum++;
				if (InfoSelectNum >= S1List.Count + S2List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "2nd";
			break;
		case 3:
			InfoSelectNum++;
			if (InfoSelectNum >= S1List.Count + S2List.Count + S3List.Count)
			{
				InfoSelectNum = S1List.Count + S2List.Count + S3List.Count - 1;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum++;
				if (InfoSelectNum >= S1List.Count + S2List.Count + S3List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "3rd";
			break;
		case 4:
			InfoSelectNum++;
			if (InfoSelectNum >= S1List.Count + S2List.Count + S3List.Count + S4List.Count)
			{
				InfoSelectNum = S1List.Count + S2List.Count + S3List.Count + S4List.Count - 1;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum++;
				if (InfoSelectNum >= S1List.Count + S2List.Count + S3List.Count + S4List.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "4th";
			break;
		case 5:
			InfoSelectNum++;
			if (InfoSelectNum >= S1List.Count + S2List.Count + S3List.Count + S4List.Count + SCList.Count)
			{
				InfoSelectNum = S1List.Count + S2List.Count + S3List.Count + S4List.Count + SCList.Count - 1;
				return;
			}
			while (!SaveManager.NowData.unlockList.FoundMonster.Contains(AllList[InfoSelectNum].Key))
			{
				InfoSelectNum++;
				if (InfoSelectNum >= S1List.Count + S2List.Count + S3List.Count + S4List.Count + SCList.Count)
				{
					InfoSelectNum = InfoTempNum;
					return;
				}
			}
			MonsterStageText.text = "Crimson";
			break;
		}
		InfoWindow.GetComponent<Animator>().Rebind();
		InfoWindow.GetComponent<Animator>().Play("InfoView");
		isInfoOpen = true;
		MonsterNameText.text = AllList[InfoSelectNum].name;
		MonsterSubNameText.text = AllList[InfoSelectNum].SubName;
		MasterAudio.PlaySound("SE_ClickButton");
		if (AllList[InfoSelectNum].Key == "S1_BossDorchiX")
		{
			MonsterNameText.text = AllList[InfoSelectNum].name.Replace("&sirdochixroman", Misc.ToRoman(SaveManager.NowData.DorchiKill + 2));
			MonsterNameText.text = AllList[InfoSelectNum].name.Replace("&sirdochix", (SaveManager.NowData.DorchiKill + 2).ToString());
			MonsterNameText.text = AllList[InfoSelectNum].name.Replace("&a", (SaveManager.NowData.DorchiKill + 2).ToString());
		}
		GameObject gameObject = AddressableLoadManager.LoadAsyncCompletion<GameObject>(AllList[InfoSelectNum].BattleObject_Path, AddressableLoadManager.ManageType.Collection);
		if (gameObject.GetComponent<EnemyCustom>().CollectionSprite != null)
		{
			MonsterImage.sprite = gameObject.GetComponent<EnemyCustom>().CollectionSprite;
		}
		else
		{
			MonsterImage.sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
		}
		if (AllList[InfoSelectNum].Key == GDEItemKeys.Enemy_S2_Shiranui)
		{
			string text = "";
			text = ((!SaveManager.NowData.GameOptions.DLCBossIllustChange) ? "Assets/Battle/EnemyIlus/Shiranui_nomal.png" : "Assets/Battle/EnemyIlus/Shiranui.png");
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Collection, MonsterImage);
		}
		MonsterImage.SetNativeSize();
		LoadMonsterStat(InfoSelectNum);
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

	public void LeftFlipBtn()
	{
		PNum--;
		if (PNum < 0)
		{
			PNum = 0;
		}
		else
		{
			InitPageNum(PNum);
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
			InitPageNum(PNum);
		}
	}

	public void SetCrimsonData()
	{
		CrimsonDataOn = !CrimsonDataOn;
		if (CrimsonDataOn)
		{
			MonsterStory.text = AllList[InfoSelectNum].EnemyStory;
		}
		else
		{
			MonsterStory.text = "<No Data>";
		}
	}
}

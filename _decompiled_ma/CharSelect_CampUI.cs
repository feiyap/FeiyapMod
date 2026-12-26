using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharSelect_CampUI : UI
{
	[HideInInspector]
	public string NowSelectedKey;

	private int NowNum;

	public GameObject CharDocumentPrefab;

	public Transform Align;

	public HorizontalLayoutGroup KeyAlign;

	public Transform LeftTr;

	public Transform RightTr;

	public TextMeshProUGUI SelectDesc;

	[HideInInspector]
	public Camp Main;

	public List<CharacterDocument> CharList = new List<CharacterDocument>();

	public List<GDECharacterData> CharDatas = new List<GDECharacterData>();

	private List<Vector3> PosList = new List<Vector3>();

	private List<Quaternion> RotList = new List<Quaternion>();

	private List<int> OrderList = new List<int>();

	public PassivePreview Preview;

	private bool PassiveOn;

	private bool CollectionOn;

	private bool SelectOn;

	public GameObject RecruitWindow;

	public Transform RecruitFaceAlign;

	public RectTransform RecruitBtn;

	public RectTransform CancelBtn;

	public Button SkinBtn;

	public List<CharSelect_Face> FaceList = new List<CharSelect_Face>();

	private bool RecruitOn;

	private PadLayout CharSelectLayout;

	private PadLayout RecruitLayout;

	public void OpenRecruitWindow()
	{
		RecruitWindow.SetActive(value: true);
	}

	private void Update()
	{
		if (CollectionOn)
		{
			return;
		}
		if (SaveManager.savemanager._DebugMode && Input.GetKeyDown(KeyCode.F8))
		{
			ChildClear.Clear(Align);
			CharList.Clear();
			for (int i = 0; i < FaceList.Count; i++)
			{
				ChildClear.Clear(FaceList[i].transform.GetChild(0));
			}
			Init(Main);
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.D))
			{
				SetListPrevTr();
			}
			if (Input.GetKeyDown(KeyCode.A))
			{
				SetListNextTr();
			}
			if (Input.GetKeyDown(KeyCode.Tab))
			{
				OpenProfile();
			}
			if (Input.GetKeyDown(KeyCode.E))
			{
				if (!RecruitWindow.activeSelf)
				{
					RecruitWindowOn(NowSelectedKey);
				}
				else
				{
					Apply();
				}
			}
			if (Input.GetKeyDown(KeyCode.LeftShift))
			{
				if (PassiveOn)
				{
					RemovePassive();
					return;
				}
				ShowPassive();
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]))
			{
				SetListPrevTr();
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]))
			{
				SetListNextTr();
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[8]))
			{
				OpenProfile();
			}
			Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]);
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]))
			{
				if (!RecruitWindow.activeSelf)
				{
					RecruitWindowOn(NowSelectedKey);
				}
				else
				{
					Apply();
				}
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]))
			{
				if (PassiveOn)
				{
					RemovePassive();
					return;
				}
				ShowPassive();
			}
		}
		if (RecruitWindow.activeInHierarchy)
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				RecruitWindowOff();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
			{
				RecruitWindowOff();
			}
			RecruitBtn.transform.SetAsLastSibling();
			CancelBtn.transform.SetAsLastSibling();
		}
		else if (!RecruitOn)
		{
			if (GamepadManager.IsPad && !SelectOn)
			{
				GamepadManager.LayoutStop = true;
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
			{
				SetListNextTr();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
			{
				SetListPrevTr();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
			{
				RecruitWindowOn(NowSelectedKey);
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY) && SkinBtn.gameObject.activeInHierarchy)
			{
				ChangeSkin();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
			{
				OpenProfile();
			}
		}
	}

	public void RecruitWindowOn()
	{
		RecruitWindowOn(NowSelectedKey);
	}

	public void RecruitWindowOn(string key)
	{
		ChildClear.Clear(RecruitFaceAlign);
		GDECharacterData gDECharacterData = new GDECharacterData(key);
		string text = "";
		text = ((!CharacterSkinData.SkinCheck(gDECharacterData.Key)) ? gDECharacterData.FaceOriginChar_Path : CharacterSkinData.GetSkinData(gDECharacterData.Key).FaceOriginChar_Path);
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, RecruitFaceAlign);
		RecruitOn = true;
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = false;
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			UIManager.inst.StartCoroutine(Co_ChangeLayout(RecruitLayout));
		}
		OpenRecruitWindow();
	}

	private IEnumerator Co_ChangeLayout(PadLayout p)
	{
		yield return null;
		yield return null;
		yield return null;
		GamepadManager.ChangeLayout(p, IndexChange: true);
	}

	public void RecruitWindowOff()
	{
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			UIManager.inst.StartCoroutine(Co_ChangeLayout(CharSelectLayout));
		}
		GamepadManager.LayoutStop = true;
		UIManager.inst.StartCoroutine(Co_Delay2());
		RecruitWindow.SetActive(value: false);
	}

	private IEnumerator Co_Delay2()
	{
		yield return new WaitForSeconds(0.25f);
		RecruitOn = false;
	}

	public void Init(Camp _Camp)
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		Main = _Camp;
		foreach (string item in dataKeys)
		{
			SaveManager.NowData.statistics.GetCharData(item);
		}
		foreach (string i in dataKeys)
		{
			if (i == GDEItemKeys.Character_TW_Blue || i == GDEItemKeys.Character_TW_Red || PlayData.TSavedata.DonAliveChars.Find((string a) => a == i) != null)
			{
				continue;
			}
			GDECharacterData gDECharacterData = new GDECharacterData(i);
			if (gDECharacterData.Off)
			{
				continue;
			}
			if (gDECharacterData.Lock)
			{
				if (SaveManager.IsUnlock(gDECharacterData.Key, SaveManager.NowData.unlockList.UnlockCharacter))
				{
					CharDatas.Add(gDECharacterData);
				}
			}
			else
			{
				CharDatas.Add(gDECharacterData);
			}
		}
		int num = 3;
		if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_RecruitSlot))
		{
			num = 4;
		}
		foreach (CharSelect_Face face in FaceList)
		{
			face.gameObject.SetActive(value: false);
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (num2 == 0)
			{
				flag = true;
				flag2 = true;
				flag3 = true;
				foreach (Character item2 in PlayData.TSavedata.Party)
				{
					if (item2.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
					{
						flag2 = false;
					}
					if (item2.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
					{
						flag = false;
					}
					if (item2.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
					{
						flag3 = false;
					}
				}
			}
			if (SaveManager.NowData.storydata.MainStoryProgress >= 7 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode && string.IsNullOrEmpty(PlayData.SpalcialRule))
			{
				for (int num3 = 0; num3 < CharDatas.Count; num3++)
				{
					if (CharDatas[num3].Key == "Azar" || CharDatas[num3].Key == "Phoenix")
					{
						CharDatas.Remove(CharDatas[num3]);
					}
				}
			}
			if (CharDatas.Count <= 0)
			{
				continue;
			}
			GDECharacterData gDECharacterData2 = CharDatas.Random(RandomClassKey.Party);
			if (flag)
			{
				List<GDECharacterData> list = new List<GDECharacterData>();
				foreach (GDECharacterData charData in CharDatas)
				{
					if (charData.Role.Key == GDEItemKeys.CharRole_Role_Support)
					{
						list.Add(charData);
					}
				}
				if (list.Count != 0)
				{
					gDECharacterData2 = list.Random(RandomClassKey.Party);
				}
			}
			else if (flag2)
			{
				List<GDECharacterData> list2 = new List<GDECharacterData>();
				foreach (GDECharacterData charData2 in CharDatas)
				{
					if (charData2.Role.Key == GDEItemKeys.CharRole_Role_DPS)
					{
						list2.Add(charData2);
					}
				}
				if (list2.Count != 0)
				{
					gDECharacterData2 = list2.Random(RandomClassKey.Party);
				}
			}
			else if (flag3)
			{
				List<GDECharacterData> list3 = new List<GDECharacterData>();
				foreach (GDECharacterData charData3 in CharDatas)
				{
					if (charData3.Role.Key == GDEItemKeys.CharRole_Role_Tank)
					{
						list3.Add(charData3);
					}
				}
				if (list3.Count != 0)
				{
					gDECharacterData2 = list3.Random(RandomClassKey.Party);
				}
			}
			CharacterDocument component = UnityEngine.Object.Instantiate(CharDocumentPrefab, Align).GetComponent<CharacterDocument>();
			component.Main = this;
			component.Index = num2;
			component.Init(gDECharacterData2);
			CharList.Add(component);
			CharDatas.Remove(gDECharacterData2);
			string text = "";
			if (CharacterSkinData.SkinCheck(gDECharacterData2.Key))
			{
				text = CharacterSkinData.GetFaceChar(gDECharacterData2, out var isFaceSmallEmpty);
				if (isFaceSmallEmpty)
				{
					FaceList[num2].FaceAlign.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
				}
			}
			else
			{
				text = (gDECharacterData2.FaceSmallChar_Path.IsEmpty() ? gDECharacterData2.FaceOriginChar_Path : gDECharacterData2.FaceSmallChar_Path);
				if (gDECharacterData2.FaceSmallChar_Path.IsEmpty())
				{
					FaceList[num2].FaceAlign.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
				}
			}
			AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, FaceList[num2].FaceAlign);
			FaceList[num2].Key = gDECharacterData2.Key;
			FaceList[num2].gameObject.SetActive(value: true);
			FaceList[num2].Off();
		}
		if (CharSelectLayout == null)
		{
			CharSelectLayout = new PadLayout
			{
				ColumnNum = CharList.Count,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(CharacterDocument),
				LayoutType = typeof(CharSelect_CampUI),
				CanMoveThroughManager = false,
				CanChangeLayout = false,
				UseBox = false
			};
			foreach (CharacterDocument @char in CharList)
			{
				CharSelectLayout.Targets.Add(@char.GetComponent<RectTransform>());
			}
			RecruitLayout = new PadLayout
			{
				ColumnNum = 2,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(CharSelect_CampUI),
				CanChangeLayout = false,
				UseBox = false
			};
			RecruitLayout.Targets.Add(RecruitBtn);
			RecruitLayout.Targets.Add(CancelBtn);
			if (GamepadManager.IsPad)
			{
				GamepadManager.Add(RecruitLayout);
				GamepadManager.Add(CharSelectLayout, change: true);
			}
		}
		MoveCharacterDoc(num, Save: true);
		FieldSystem.instance.FieldAllyWindowTrans.SetParent(base.transform);
		FieldSystem.instance.FieldAllyWindowTrans.GetChild(0).GetComponent<Animator>().enabled = false;
		FieldSystem.instance.FieldAllyWindowTrans.GetChild(0).GetComponent<CanvasGroup>().interactable = false;
		FieldSystem.instance.FieldAllyWindowTrans.GetChild(0).GetComponent<CanvasGroup>().blocksRaycasts = false;
	}

	private void MoveCharacterDoc(int Slot, bool Save = false)
	{
		float[] array = new float[5] { 0.5f, 0.85f, 0f, 0.25f, 1f };
		switch (Slot)
		{
		case 3:
			array = new float[5] { 0.5f, 0.85f, 0.25f, 0.25f, 1f };
			break;
		case 4:
			array = new float[5] { 0.5f, 0.85f, 0f, 0.25f, 1f };
			break;
		}
		for (int i = 0; i < CharList.Count; i++)
		{
			Vector3 vector = Vector3.Lerp(LeftTr.position, RightTr.position, array[i]);
			Quaternion identity = Quaternion.identity;
			float num = Mathf.Sqrt(Mathf.Pow(0.5f, 2f) - Mathf.Pow(array[i] - 0.5f, 2f));
			vector.y += num * 2f;
			identity = Quaternion.Slerp(LeftTr.rotation, RightTr.rotation, array[i]);
			CharList[i].transform.DOMove(vector, 0.1f);
			CharList[i].transform.DORotateQuaternion(identity, 0.1f);
			if (i == 0)
			{
				CharList[i].NonSelectFGObj.SetActive(value: false);
				NowSelectedKey = CharList[i].data.Key;
			}
			if (Save)
			{
				PosList.Add(vector);
				RotList.Add(identity);
			}
		}
	}

	public void OpenProfile()
	{
		CollectionOn = true;
		GameObject obj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_CollectionsUI, AddressableLoadManager.ManageType.Collection);
		obj.GetComponent<Collections>().cc.CharacterInfoOnName(NowSelectedKey);
		obj.GetComponent<Collections>().IsOnce = true;
		Collections component = obj.GetComponent<Collections>();
		component.DeleteAction = (Action)Delegate.Combine(component.DeleteAction, new Action(SelectUIOn));
		SelectUIOff();
	}

	public void OpenSkill()
	{
		StartCoroutine(Co_OpenSkill());
	}

	private IEnumerator Co_OpenSkill()
	{
		GameObject g = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_CollectionsUI, AddressableLoadManager.ManageType.Collection);
		yield return new WaitForSeconds(2f);
		g.GetComponent<Collections>().sc.ChangeCharacterKey(NowSelectedKey);
		g.GetComponent<Collections>().IsOnce = true;
		Collections component = g.GetComponent<Collections>();
		component.DeleteAction = (Action)Delegate.Combine(component.DeleteAction, new Action(SelectUIOn));
		SelectUIOff();
	}

	public void ChangeSkin()
	{
		CharList.Find((CharacterDocument v) => v.data.Key == NowSelectedKey).ChangeSkin();
	}

	public void Apply()
	{
		Main.NewParty = new GDECharacterData(NowSelectedKey);
		GetComponent<CanvasGroup>().interactable = false;
		GetComponent<CanvasGroup>().blocksRaycasts = false;
		GamepadManager.IsLayoutMode = false;
		GetComponent<CanvasGroup>().DOFade(0f, 1f).OnComplete(delegate
		{
			Main.UIObject.CampUIOn();
			UIManager.inst.PartyInven.gameObject.SetActive(value: true);
			FieldSystem.instance.MainUICanvas.gameObject.SetActive(value: true);
			SelfDestroy();
		});
		GamepadManager.Remove(RecruitLayout);
		GamepadManager.Remove(CharSelectLayout);
		FieldSystem.instance.FieldAllyWindowTrans.GetChild(0).GetComponent<Animator>().enabled = true;
		FieldSystem.instance.FieldAllyWindowTrans.GetChild(0).GetComponent<CanvasGroup>().interactable = true;
		FieldSystem.instance.FieldAllyWindowTrans.GetChild(0).GetComponent<CanvasGroup>().blocksRaycasts = true;
		FieldSystem.instance.FieldAllyWindowTrans.SetParent(FieldSystem.instance.MainUICanvas.transform);
	}

	public void SelectUIOff()
	{
		GamepadManager.LayoutStop = true;
		GetComponent<CanvasGroup>().alpha = 0f;
		GetComponent<CanvasGroup>().blocksRaycasts = false;
		GetComponent<CanvasGroup>().interactable = false;
		SelectOn = false;
	}

	public void SelectUIOn()
	{
		GamepadManager.LayoutStop = true;
		GetComponent<CanvasGroup>().alpha = 1f;
		GetComponent<CanvasGroup>().blocksRaycasts = true;
		GetComponent<CanvasGroup>().interactable = true;
		SelectOn = true;
		StartCoroutine(Co_Delay());
	}

	public void SkinChange()
	{
		Transform faceAlign = CharList.Find((CharacterDocument v) => v.data.Key == NowSelectedKey).FaceAlign;
		Transform faceAlign2 = FaceList.Find((CharSelect_Face v) => v.Key == NowSelectedKey).FaceAlign;
		ChildClear.Clear(faceAlign);
		ChildClear.Clear(faceAlign2);
		string text = "";
		string text2 = "";
		GDECharacterData gDECharacterData = new GDECharacterData(NowSelectedKey);
		if (CharacterSkinData.SkinCheck(NowSelectedKey))
		{
			text = CharacterSkinData.GetBattleChar(NowSelectedKey);
			text2 = CharacterSkinData.GetFaceChar(gDECharacterData, out var _);
		}
		else
		{
			text = new GDECharacterData(NowSelectedKey).BattleChar_Path;
			text2 = (gDECharacterData.FaceSmallChar_Path.IsEmpty() ? gDECharacterData.FaceOriginChar_Path : gDECharacterData.FaceSmallChar_Path);
		}
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, faceAlign);
		AddressableLoadManager.Instantiate(text2, AddressableLoadManager.ManageType.Stage, faceAlign2);
	}

	private IEnumerator Co_Delay()
	{
		yield return null;
		CollectionOn = false;
		base.transform.SetParent(UIManager.inst.FadeUp.transform);
	}

	private int GetNextIndex(int MyIndex)
	{
		int num = MyIndex;
		num++;
		if (num >= CharList.Count)
		{
			num = 0;
		}
		return num;
	}

	private int GetPrevIndex(int MyIndex)
	{
		int num = MyIndex;
		num--;
		if (num < 0)
		{
			num = CharList.Count - 1;
		}
		return num;
	}

	public void SetListNextTr()
	{
		for (int i = 0; i < CharList.Count; i++)
		{
			int nextIndex = GetNextIndex(CharList[i].Index);
			CharList[i].MoveList(PosList, RotList, OrderList, nextIndex);
		}
	}

	public void SetListPrevTr()
	{
		for (int i = 0; i < CharList.Count; i++)
		{
			int prevIndex = GetPrevIndex(CharList[i].Index);
			CharList[i].MoveList(PosList, RotList, OrderList, prevIndex);
		}
	}

	public void ESC()
	{
	}

	private void RemovePassive()
	{
		if (PassiveOn)
		{
			Preview.OnPointerExit(null);
			PassiveOn = false;
			Preview.enabled = true;
		}
	}

	private void ShowPassive()
	{
		Preview.OnPointerEnter(null);
		PassiveOn = true;
		Preview.enabled = false;
	}
}

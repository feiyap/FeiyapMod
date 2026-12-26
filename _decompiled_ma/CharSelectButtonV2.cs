using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharSelectButtonV2 : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public CharSelectMainUIV2 Main;

	public Transform FaceAlign;

	public Image Box;

	public Image Icon;

	public Image ClearIcon;

	public Image Line;

	public Sprite RecruitLine;

	public Sprite SelectLine;

	public Sprite DealIcon;

	public Sprite HealIcon;

	public Sprite TankIcon;

	public GameObject OverObj;

	public GameObject CheckObj;

	public GameObject LockObj;

	public GameObject SelectedObj;

	public Sprite Clear_ExpertSprite;

	[HideInInspector]
	public GDECharacterData data;

	public GameObject NonSelectObj;

	[HideInInspector]
	public CharShowType type;

	[HideInInspector]
	public bool Selected;

	[HideInInspector]
	public int Index;

	[HideInInspector]
	public bool Lock;

	private GameObject Face;

	[HideInInspector]
	public bool isBox;

	public GameObject AzarGlitch;

	public Image FaceImage;

	public Mask FaceMask;

	private bool IsFocus => Main.NowSelectNum == Index;

	public bool IsGlich => AzarGlitch.activeSelf;

	private void MaskSet(bool b)
	{
		FaceMask.enabled = b;
		FaceMask.GetComponent<Image>().enabled = b;
		FaceImage.gameObject.SetActive(!b);
	}

	private void Update()
	{
		if (!isBox)
		{
			CheckObj?.SetActive(Selected);
			SelectedObj?.SetActive(Selected);
		}
	}

	public void InitOnlyBox()
	{
		ChildClear.Clear(base.transform);
		isBox = true;
	}

	public void Init(CharSelectMainUIV2 _Main, GDECharacterData c, int _index)
	{
		ChildClear.Clear(FaceAlign);
		if (c == null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		if (!SaveManager.savemanager._DebugMode && c.Lock && !SaveManager.IsUnlock(c.Key, SaveManager.NowData.unlockList.UnlockCharacter))
		{
			Lock = true;
			LockObj.SetActive(value: true);
		}
		Main = _Main;
		data = c;
		Index = _index;
		if (data.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			Icon.sprite = DealIcon;
			type = CharShowType.Deal;
		}
		else if (data.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			Icon.sprite = TankIcon;
			type = CharShowType.Tank;
		}
		else
		{
			Icon.sprite = HealIcon;
			type = CharShowType.Heal;
		}
		string text = "";
		if (CharacterSkinData.SkinCheck(data.Key))
		{
			text = CharacterSkinData.GetFace_CharSelect(data);
			if (text.IsEmpty())
			{
				MaskSet(b: true);
				text = CharacterSkinData.GetFaceChar(data, out var isFaceSmallEmpty);
				if (isFaceSmallEmpty)
				{
					FaceAlign.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
				}
				Face = AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, FaceAlign);
			}
			else
			{
				MaskSet(b: false);
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, FaceImage);
			}
		}
		else
		{
			if (SaveManager.NowData.GameOptions.DeleteGlasses)
			{
				text = data.Face_CharSelect_NG_Path;
			}
			if (text.IsEmpty())
			{
				text = data.Face_CharSelect_Path;
			}
			if (text.IsEmpty())
			{
				MaskSet(b: true);
				text = (data.FaceSmallChar_Path.IsEmpty() ? data.FaceOriginChar_Path : data.FaceSmallChar_Path);
				if (data.FaceSmallChar_Path.IsEmpty())
				{
					FaceAlign.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
				}
				Face = AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, FaceAlign);
			}
			else
			{
				MaskSet(b: false);
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, FaceImage);
			}
		}
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(data.Key);
		bool flag = false;
		bool flag2 = false;
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			if (charData.HopeExpertClear >= 1)
			{
				flag = true;
			}
			else if (charData.HopeNomalClear >= 1)
			{
				flag2 = true;
			}
		}
		else if (charData.ExpertClear >= 1)
		{
			flag = true;
		}
		else if (charData.NomalClear >= 1)
		{
			flag2 = true;
		}
		ClearIcon.gameObject.SetActive(flag || flag2);
		if (flag)
		{
			ClearIcon.sprite = Clear_ExpertSprite;
		}
	}

	public void Click(PointerEventData eventData)
	{
		if (isBox || IsGlich)
		{
			return;
		}
		Main.RemovePassive();
		foreach (CharSelectButtonV2 charButton in Main.CharButtons)
		{
			charButton.Box.color = Misc.HexColor("1e1e1e");
		}
		Box.color = Misc.HexColor("ADBCFF");
		Main.ShowInfo(Index, Lock);
		MasterAudio.PlaySound("SE_ClickButton");
		SetLine(SelectLine);
		bool flag = false;
		if (eventData == null || eventData.pointerId != -2)
		{
			return;
		}
		foreach (SelectedAllyV2 item in Main.Selected)
		{
			if (item != null && item.data != null && item.data == data)
			{
				flag = true;
			}
		}
		if (flag)
		{
			Main.Output(Index);
		}
		else
		{
			Main.Input(Index);
		}
	}

	public void Over()
	{
		if (!isBox && !IsGlich)
		{
			OverObj.SetActive(value: true);
		}
	}

	public void Exit()
	{
		if (!isBox && !IsFocus && !IsGlich)
		{
			OverObj.SetActive(value: false);
			Line.gameObject.SetActive(value: false);
		}
	}

	public void NonSelectOn()
	{
		NonSelectObj.SetActive(value: true);
	}

	public void NonSelectOff()
	{
		NonSelectObj.SetActive(value: false);
	}

	public void SetLine(Sprite s)
	{
		if (!isBox)
		{
			Line.sprite = s;
			Line.gameObject.SetActive(value: true);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Click(eventData);
	}

	public void OnPointerExit()
	{
		Exit();
	}

	public void OnPointerEnter()
	{
		if (GamepadManager.IsPad)
		{
			Click(null);
		}
		else
		{
			Over();
		}
	}

	public void PadClick()
	{
		if (!GamepadManager.IsPad || !Main.IsMain)
		{
			return;
		}
		if (GamepadManager.IsCursorMode)
		{
			bool flag = false;
			foreach (SelectedAllyV2 item in Main.Selected)
			{
				if (item.gameObject.activeSelf && item.CharacterNum == Index)
				{
					flag = true;
				}
			}
			if (flag)
			{
				Main.Output(Index);
			}
			else
			{
				Main.Input(Index);
			}
			return;
		}
		if (Main.ApplyOn)
		{
			if (Main.SpRuleApplyBtn.activeSelf)
			{
				Main.SpecialApply();
			}
			else if (Main.ApplyBtn.activeSelf)
			{
				Main.Apply();
			}
			return;
		}
		bool flag2 = false;
		foreach (SelectedAllyV2 item2 in Main.Selected)
		{
			if (item2.gameObject.activeSelf && item2.CharacterNum == Index)
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			Main.Output(Index);
		}
		else
		{
			Main.Input(Index);
		}
	}
}

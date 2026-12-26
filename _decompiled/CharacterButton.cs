using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharacterButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public Transform FaceTrans;

	public GameObject SelectObject;

	public bool Lock;

	public bool Unknow;

	public GameObject LockObject;

	public GameObject LockBG;

	public GameObject LevelupObject;

	public Transform Face;

	private Image FaceImage;

	public Image Role;

	public Image LockImage;

	public Sprite NormalClearBar;

	public Sprite NormalClearBG;

	public Sprite ExpertClearBar;

	public Sprite ExpertClearBG;

	public Image MainFrame;

	public Image ClearBar;

	public Image ClearBG;

	private int Mynum;

	public StartPartySelect main;

	public string CharName = "";

	public int Index;

	private GDECharacterData CharD;

	public GameObject BG;

	public GameObject FG;

	public Sprite NormalBG;

	public Sprite MouseOverBG;

	public Sprite MouseLeftLine;

	public Sprite MouseLeftBG;

	public Sprite MouseRightLine;

	public Sprite OriginFrame;

	public Transform TextAlign;

	public GameObject AzarGlitch;

	public int MyNum => Mynum;

	private void Update()
	{
		if (Unknow)
		{
			return;
		}
		if (Lock)
		{
			FaceImage.color = new Color(0.2f, 0.2f, 0.2f);
		}
		else
		{
			if (Face == null)
			{
				return;
			}
			FaceImage.color = Color.white;
			SelectedAlly[] selected = main.Selected;
			for (int i = 0; i < selected.Length; i++)
			{
				if (selected[i].CharacterNum == Mynum)
				{
					BG.GetComponent<Image>().sprite = null;
					BG.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
					MainFrame.sprite = MouseRightLine;
					MainFrame.SetNativeSize();
					break;
				}
			}
		}
		MainFrame.SetNativeSize();
	}

	public void Init(StartPartySelect Main, GDECharacterData CharData, int MyInt)
	{
		main = Main;
		Mynum = MyInt;
		if (CharData != null)
		{
			CharName = CharData.Key;
		}
		if (PlayData.TSavedata.Party.Count == 3)
		{
			LevelupObject.SetActive(value: true);
		}
		if (CharData == null)
		{
			Unknow = true;
			Role.gameObject.SetActive(value: false);
			Lock = true;
			LockImage.gameObject.SetActive(value: true);
			LockBG.SetActive(value: true);
			return;
		}
		Face = AddressableLoadManager.Instantiate(CharData.FaceOriginChar_Path, AddressableLoadManager.ManageType.Stage, FaceTrans).transform;
		Face.transform.localPosition = Vector3.zero;
		FaceImage = Face.GetComponent<Image>();
		CharD = CharData;
		if (CharData.Lock && !SaveManager.IsUnlock(CharData.Key, SaveManager.NowData.unlockList.UnlockCharacter))
		{
			Role.gameObject.SetActive(value: false);
			LockImage.gameObject.SetActive(value: true);
			LockBG.SetActive(value: true);
			Lock = true;
			LockObject.SetActive(value: false);
			FaceImage.color = new Color(0.2f, 0.2f, 0.2f);
		}
		else
		{
			if (CharData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
			{
				Role.sprite = main.Role_DPS;
			}
			if (CharData.Role.Key == GDEItemKeys.CharRole_Role_Support)
			{
				Role.sprite = main.Role_Sup;
			}
			if (CharData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
			{
				Role.sprite = main.Role_Tank;
			}
			LockObject.SetActive(value: false);
		}
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(CharData.Key);
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			if (charData.HopeExpertClear >= 1)
			{
				ClearBG.sprite = ExpertClearBG;
				MainFrame.sprite = ExpertClearBar;
				ClearBG.gameObject.SetActive(value: true);
				MainFrame.gameObject.SetActive(value: true);
			}
			else if (charData.HopeNomalClear >= 1)
			{
				ClearBG.sprite = NormalClearBG;
				MainFrame.sprite = NormalClearBar;
				ClearBG.gameObject.SetActive(value: true);
				MainFrame.gameObject.SetActive(value: true);
			}
		}
		else if (charData.ExpertClear >= 1)
		{
			ClearBG.sprite = ExpertClearBG;
			MainFrame.sprite = ExpertClearBar;
			ClearBG.gameObject.SetActive(value: true);
			MainFrame.gameObject.SetActive(value: true);
		}
		else if (charData.NomalClear >= 1)
		{
			ClearBG.sprite = NormalClearBG;
			MainFrame.sprite = NormalClearBar;
			ClearBG.gameObject.SetActive(value: true);
			MainFrame.gameObject.SetActive(value: true);
		}
		MainFrame.SetNativeSize();
		OriginFrame = MainFrame.sprite;
	}

	public void Click()
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (AzarGlitch.activeSelf || Lock)
		{
			return;
		}
		main.InfoView(Mynum);
		main.NowSelectedName = CharName;
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			for (int i = main.Locked; i < main.Selected.Length; i++)
			{
				if (main.Selected[i].CharacterNum == main.NowSelectedVIew)
				{
					main.Selected[i].OutPut();
					BG.GetComponent<Image>().sprite = NormalBG;
					MainFrame.sprite = OriginFrame;
					MainFrame.SetNativeSize();
					main.NowShowNum = -1;
					return;
				}
			}
			MasterAudio.PlaySound("SE_ClickButton");
			main.SelectLeftBtn(Index);
			main.SelectRightBtn(Index);
			main.Select();
		}
		else if (eventData.button == PointerEventData.InputButton.Left)
		{
			main.SelectLeftBtn(Index);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (AzarGlitch.activeSelf)
		{
			return;
		}
		if (Unknow)
		{
			ToolTipWindow.NewToolTip(base.transform, ScriptLocalization.UI_SelectParty.Soon, 500, Vector2.zero, Vector2.zero, Vector2.zero);
		}
		else if (Lock)
		{
			if (CharD.UnlockString == "")
			{
				ToolTipWindow.NewToolTip(base.transform, ScriptLocalization.UI_SelectParty.CantUnlock, 500, Vector2.zero, Vector2.zero, Vector2.zero);
				return;
			}
			string text = CharD.UnlockString;
			if (CharD.Key == GDEItemKeys.Character_SilverStein)
			{
				text = text.Replace("&a", SaveManager.NowData.unlockList.UnlockRecord.Count.ToString());
			}
			if (CharD.Key == GDEItemKeys.Character_Sizz)
			{
				text = text.Replace("&a", SaveManager.NowData.WitchKill.ToString());
			}
			if (CharD.Key == GDEItemKeys.Character_Lian)
			{
				text = text.Replace("&a", SaveManager.NowData.LianUnlockNum.ToString());
			}
			if (CharD.Key == GDEItemKeys.Character_Control)
			{
				text = text.Replace("&a", SaveManager.NowData.JokerKill.ToString());
			}
			if (CharD.Key == GDEItemKeys.Character_Queen)
			{
				text = text.Replace("&a", SaveManager.NowData.HuzUnlockGold.ToString());
			}
			ToolTipWindow.NewToolTip(base.transform, text, 500, Vector2.zero, Vector2.zero, Vector2.zero);
		}
		else if (main.NowShowNum != Index)
		{
			BG.GetComponent<Image>().sprite = MouseOverBG;
			ClearBG.GetComponent<Image>().enabled = false;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!AzarGlitch.activeSelf)
		{
			ToolTipWindow.ToolTipDestroy();
			if (main.NowShowNum != Index)
			{
				BG.GetComponent<Image>().sprite = NormalBG;
				ClearBG.GetComponent<Image>().enabled = true;
			}
		}
	}
}

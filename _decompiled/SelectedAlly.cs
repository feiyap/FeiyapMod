using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectedAlly : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public GameObject FaceImage;

	public GameObject Lock;

	private bool IsLock;

	public int CharacterNum;

	public StartPartySelect Main;

	public GameObject Out;

	public GameObject MinusIcon;

	private void Start()
	{
		CharacterNum = -1;
	}

	private void Update()
	{
		if (CharacterNum != -1)
		{
			Out.SetActive(value: true);
			MinusIcon.SetActive(value: true);
		}
		else
		{
			Out.SetActive(value: false);
			MinusIcon.SetActive(value: false);
		}
	}

	public void InitLock(int Num)
	{
		Lock.SetActive(value: true);
		IsLock = true;
		ChildClear.Clear(FaceImage.transform);
		Misc.UIInstAddressable(PlayData.TSavedata.Party[Num].GetData.FaceOriginChar_Path, FaceImage.transform, AddressableLoadManager.ManageType.Stage);
	}

	public void Input(int Num)
	{
		CharacterNum = Num;
		ChildClear.Clear(FaceImage.transform);
		Misc.UIInstAddressable(Main.Chars[Num].FaceOriginChar_Path, FaceImage.transform, AddressableLoadManager.ManageType.Stage);
	}

	public void OutPut()
	{
		if (IsLock)
		{
			return;
		}
		Main.CBList[CharacterNum].BG.GetComponent<Image>().sprite = Main.CBList[CharacterNum].NormalBG;
		Main.CBList[CharacterNum].MainFrame.sprite = Main.CBList[CharacterNum].OriginFrame;
		Main.NowShowNum = -1;
		int characterNum = CharacterNum;
		CharacterNum = -1;
		ChildClear.Clear(FaceImage.transform);
		MasterAudio.PlaySound("SE_ClickButton");
		if (Main.Chars[characterNum].Key == GDEItemKeys.Character_TW_Red)
		{
			SelectedAlly[] selected = Main.Selected;
			foreach (SelectedAlly selectedAlly in selected)
			{
				if (selectedAlly.CharacterNum != -1 && Main.Chars[selectedAlly.CharacterNum].Key == GDEItemKeys.Character_TW_Blue)
				{
					selectedAlly.OutPut();
					break;
				}
			}
		}
		if (Main.Chars[characterNum].Key == GDEItemKeys.Character_TW_Blue)
		{
			SelectedAlly[] selected = Main.Selected;
			foreach (SelectedAlly selectedAlly2 in selected)
			{
				if (selectedAlly2.CharacterNum != -1 && Main.Chars[selectedAlly2.CharacterNum].Key == GDEItemKeys.Character_TW_Red)
				{
					selectedAlly2.OutPut();
					break;
				}
			}
		}
		Main.CBListGrayOff();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		GetComponent<Animator>().Play("Over");
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		GetComponent<Animator>().Play("Exit");
	}
}

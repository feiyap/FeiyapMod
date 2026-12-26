using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class SelectedAllyV2 : MonoBehaviour
{
	public Transform Face;

	public GDECharacterData data;

	public bool Lock;

	public bool On;

	public GameObject Choice;

	public CharSelectMainUIV2 Main;

	public CharSelect_CampUI Main_Camp;

	public Image FaceImage;

	public Mask FaceMask;

	public int CharacterNum = -1;

	private void Awake()
	{
		CharacterNum = -1;
	}

	public void Input(int num, bool _Lock = false)
	{
		ChildClear.Clear(Face);
		FaceImage.gameObject.SetActive(value: false);
		CharacterNum = num;
		if (Main != null)
		{
			data = Main.CharDatas[num];
			Main.CharButtons[num].Selected = true;
		}
		else if (Main_Camp != null)
		{
			data = Main_Camp.CharDatas[num];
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
					Face.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
				}
				Misc.UIInstAddressable(text, Face, AddressableLoadManager.ManageType.Stage);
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
					Face.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
				}
				else
				{
					Face.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
				}
				Misc.UIInstAddressable(text, Face, AddressableLoadManager.ManageType.Stage);
			}
			else
			{
				MaskSet(b: false);
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, FaceImage);
			}
		}
		Lock = _Lock;
		On = true;
	}

	public void InputGDE(GDECharacterData c, bool _Lock)
	{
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
					Face.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
				}
			}
			else
			{
				MaskSet(b: false);
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, FaceImage);
			}
			return;
		}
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
				Face.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
			}
			else
			{
				Face.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			}
			Misc.UIInstAddressable(text, Face, AddressableLoadManager.ManageType.Stage);
		}
		else
		{
			MaskSet(b: false);
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, FaceImage);
		}
		data = c;
		CharacterNum = 0;
		Lock = _Lock;
		On = true;
	}

	public void Output()
	{
		ChildClear.Clear(Face);
		FaceImage.gameObject.SetActive(value: false);
		On = false;
		if (!(Main != null))
		{
			return;
		}
		Main.CharButtons[CharacterNum].Selected = false;
		int characterNum = CharacterNum;
		CharacterNum = -1;
		data = null;
		if (Main.CharDatas[characterNum].Key == GDEItemKeys.Character_TW_Red)
		{
			foreach (SelectedAllyV2 item in Main.Selected)
			{
				if (item.CharacterNum != -1 && Main.CharDatas[item.CharacterNum].Key == GDEItemKeys.Character_TW_Blue)
				{
					item.Output();
					break;
				}
			}
		}
		if (!(Main.CharDatas[characterNum].Key == GDEItemKeys.Character_TW_Blue))
		{
			return;
		}
		foreach (SelectedAllyV2 item2 in Main.Selected)
		{
			if (item2.CharacterNum != -1 && Main.CharDatas[item2.CharacterNum].Key == GDEItemKeys.Character_TW_Red)
			{
				item2.Output();
				break;
			}
		}
	}

	public void Click()
	{
		if (!Lock && On)
		{
			Output();
		}
	}

	private void MaskSet(bool b)
	{
		FaceMask.enabled = b;
		FaceImage.gameObject.SetActive(!b);
	}
}

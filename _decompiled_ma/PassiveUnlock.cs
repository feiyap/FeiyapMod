using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PassiveUnlock : UI
{
	public TextMeshProUGUI Title;

	public TextMeshProUGUI Desc;

	public Image PassiveImage;

	public VideoPlayer PassiveMovie;

	public RectTransform WindowRect;

	public GameObject ConfirmBtn;

	public TextMeshProUGUI PassiveName;

	public TextMeshProUGUI CharacterName;

	public GameObject TextHolder;

	public VerticalLayoutGroup Holder;

	public Transform FaceAlign;

	public GameObject DecoImageObj;

	public void Init(Character info, bool ConfirmOn = true)
	{
		if (!string.IsNullOrEmpty(info.GetData.PassiveIcon_Path))
		{
			AddressableLoadManager.LoadAsyncAction(info.GetData.PassiveIcon_Path, AddressableLoadManager.ManageType.Character, PassiveImage);
		}
		Desc.text = info.PassiveDes;
		PassiveName.text = info.PassiveName;
		CharacterName.text = string.Format(ScriptLocalization.UI.PassiveUnlock, info.Name);
		string text = "";
		string text2 = "";
		if (CharacterSkinData.SkinCheck(info.GetData.Key))
		{
			text = CharacterSkinData.GetBattleChar(info.GetData);
			text2 = CharacterSkinData.GetSkinData(info.GetData).FaceOriginChar_Path;
		}
		else
		{
			text = info.GetData.BattleChar_Path;
			text2 = info.GetData.FaceOriginChar_Path;
		}
		AddressableLoadManager.Instantiate(text2, AddressableLoadManager.ManageType.Character, FaceAlign);
		CharInfos component = AddressableLoadManager.LoadAsyncCompletion<GameObject>(text, AddressableLoadManager.ManageType.Character).GetComponent<CharInfos>();
		if (component != null && component.Passive != null)
		{
			PassiveMovie.clip = component.Passive;
			DecoImageObj.SetActive(value: false);
		}
		else
		{
			PassiveMovie.gameObject.SetActive(value: false);
			DecoImageObj.SetActive(value: true);
			Desc.alignment = TextAlignmentOptions.Center;
			PassiveName.alignment = TextAlignmentOptions.Center;
			CharacterName.alignment = TextAlignmentOptions.Center;
			PassiveName.rectTransform.sizeDelta = new Vector2(1050f, PassiveName.rectTransform.sizeDelta.y);
			CharacterName.rectTransform.sizeDelta = new Vector2(1050f, CharacterName.rectTransform.sizeDelta.y);
			Holder.childAlignment = TextAnchor.UpperCenter;
			Holder.padding.left = 0;
			Holder.padding.top = 0;
			PassiveImage.transform.SetParent(null);
			TextHolder.transform.SetParent(null);
			Desc.transform.SetParent(null);
			ConfirmBtn.transform.SetParent(null);
			PassiveImage.transform.SetParent(Holder.transform);
			TextHolder.transform.SetParent(Holder.transform);
			Desc.transform.SetParent(Holder.transform);
			ConfirmBtn.transform.SetParent(Holder.transform);
		}
		ConfirmBtn.SetActive(ConfirmOn);
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = true;
			ConfirmBtn.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			ESC();
		}
		if (GamepadManager.IsPad)
		{
			ConfirmBtn.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			ESC();
		}
	}

	public void ESC()
	{
		SelfDestroy();
	}

	public override void SelfDestroy()
	{
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = false;
		}
		base.SelfDestroy();
	}
}

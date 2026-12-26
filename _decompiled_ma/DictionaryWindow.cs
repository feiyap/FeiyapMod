using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DictionaryWindow : ReplayBase
{
	private struct InfoStruct
	{
		public string Title;

		public List<string> Data_Desc;
	}

	public TextMeshProUGUI DictTitle;

	public Image DictImage;

	public GameObject ImageAlign;

	public GameObject DescObj;

	public GameObject LineObj;

	public GameObject DictPrefabObj;

	public Transform DictAlign;

	public Transform DescAlign;

	public Image TitleToggleImage;

	public Sprite NonToggleSprite;

	public Sprite ToggleSprite;

	public GameObject FixBG;

	public Sprite Icon_NowOpen;

	public Sprite Icon_CanOpen;

	public Sprite BG_Normal;

	public Sprite BG_Over;

	public Sprite BG_Click;

	public Sprite PercentBG_Over;

	public Sprite PercentBG_Click;

	public Sprite Select_Normal;

	public Sprite Select_Over;

	public Sprite Select_Click;

	public DictWindow_Select DictSelect_Character;

	public DictWindow_Select DictSelect_Term;

	public GameObject ToggleButtonImage;

	public GameObject OffText;

	public GameObject OnText;

	public Sprite ToggleOffSprite;

	public Sprite ToggleOnSprite;

	private Dict_Time NowTime;

	public TextMeshProUGUI AchieveText;

	private int NowSelectIndex = -1;

	private int NowSelectType = -1;

	private int NowFocus = -1;

	public int FixIndex = -1;

	public GameObject ViewWindow;

	public GameObject NonFocusText;

	private List<GameObject> DictList = new List<GameObject>();

	private List<DictionaryPrefab> Dict_CharList = new List<DictionaryPrefab>();

	private List<DictionaryPrefab> Dict_TermList = new List<DictionaryPrefab>();

	private void Start()
	{
		Init();
	}

	private void Update()
	{
		if ((Input.GetMouseButtonUp(1) || Input.GetKeyDown(KeyCode.Escape)) && FixIndex != -1)
		{
			FixIndex = -1;
			MasterAudio.PlaySound("ArkSystemTap");
			DictionaryExit(0);
		}
		if (FixIndex == -1)
		{
			FixBG.SetActive(value: false);
			TitleToggleImage.sprite = NonToggleSprite;
		}
		else
		{
			FixBG.SetActive(value: true);
			TitleToggleImage.sprite = ToggleSprite;
		}
	}

	private IEnumerator LayoutDelayCo(GameObject g)
	{
		g.GetComponent<VerticalLayoutGroup>().enabled = false;
		yield return new WaitForSeconds(0.001f);
		g.GetComponent<VerticalLayoutGroup>().enabled = true;
		yield return new WaitForSeconds(0.001f);
		g.GetComponent<VerticalLayoutGroup>().enabled = false;
		yield return new WaitForSeconds(0.001f);
		g.GetComponent<VerticalLayoutGroup>().enabled = true;
	}

	private void Init()
	{
		DictInfo[] array = Resources.LoadAll<DictInfo>("Dicts");
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < array.Length; i++)
		{
			InfoStruct infoStruct = new InfoStruct
			{
				Title = array[i].Title,
				Data_Desc = new List<string>()
			};
			if (SaveManager.NowSaveSlot.SaveLanguage != 0)
			{
				LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Dict", array[i].name + "_Title"), ref infoStruct.Title);
				DictDesc[] desc = array[i].Desc;
				for (int j = 0; j < desc.Length; j++)
				{
					DictDesc dictDesc = desc[j];
					infoStruct.Data_Desc.Add(dictDesc.Desc);
				}
			}
			GameObject gameObject = Object.Instantiate(DictPrefabObj, DictAlign);
			gameObject.GetComponent<DictionaryPrefab>().Main = this;
			gameObject.GetComponent<DictionaryPrefab>().Index = i;
			gameObject.GetComponent<DictionaryPrefab>().Title.text = array[i].Title;
			gameObject.GetComponent<DictionaryPrefab>().Desc = array[i].Desc;
			gameObject.GetComponent<DictionaryPrefab>().type = array[i].Type;
			gameObject.GetComponent<DictionaryPrefab>().MainImage = array[i].MainImage;
			gameObject.GetComponent<DictionaryPrefab>().time = array[i].Time;
			gameObject.GetComponent<DictionaryPrefab>().ObjectName = array[i].name;
			if (infoStruct.Title != null)
			{
				gameObject.GetComponent<DictionaryPrefab>().Title.text = infoStruct.Title;
			}
			int num3 = 0;
			for (int k = 0; k < gameObject.GetComponent<DictionaryPrefab>().Desc.Length; k++)
			{
				if (SaveManager.NowSaveSlot.SaveLanguage != 0)
				{
					string LocalizeText = "";
					LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Dict", array[i].name + "_Title" + k), ref LocalizeText);
					infoStruct.Data_Desc[k] = LocalizeText;
					if (infoStruct.Data_Desc[k] != null)
					{
						gameObject.GetComponent<DictionaryPrefab>().Desc[k].Desc = infoStruct.Data_Desc[k];
					}
				}
				num2++;
				if (SaveManager.NowData.unlockList.UnlockDictsKey.Contains(gameObject.GetComponent<DictionaryPrefab>().ObjectName + k))
				{
					num3++;
					num++;
				}
			}
			gameObject.GetComponent<DictionaryPrefab>().PercentGuage.fillAmount = (float)num3 / (float)array[i].Desc.Length;
			gameObject.GetComponent<DictionaryPrefab>().PercentText.text = Mathf.FloorToInt((float)num3 / (float)array[i].Desc.Length * 100f) + "<size=25>%</size>";
			if (gameObject.GetComponent<DictionaryPrefab>().type == Dict_Type.CHARACTER)
			{
				Dict_CharList.Add(gameObject.GetComponent<DictionaryPrefab>());
			}
			if (gameObject.GetComponent<DictionaryPrefab>().type == Dict_Type.TERM)
			{
				Dict_TermList.Add(gameObject.GetComponent<DictionaryPrefab>());
			}
			if (SaveManager.NowData.unlockList.NewCheckKey.Contains(array[i].name))
			{
				gameObject.GetComponent<DictionaryPrefab>().NewAlarm.SetActive(value: false);
			}
			else
			{
				gameObject.GetComponent<DictionaryPrefab>().NewAlarm.SetActive(value: true);
			}
			if (!SaveManager.NowData.unlockList.UnlockDictsKey.Contains(array[i].name))
			{
				gameObject.GetComponent<DictionaryPrefab>().UnlockObj.SetActive(value: false);
				gameObject.GetComponent<DictionaryPrefab>().LockObj.SetActive(value: true);
				gameObject.GetComponent<DictionaryPrefab>().Lock = true;
			}
			else
			{
				gameObject.GetComponent<DictionaryPrefab>().UnlockObj.SetActive(value: true);
				gameObject.GetComponent<DictionaryPrefab>().LockObj.SetActive(value: false);
				gameObject.GetComponent<DictionaryPrefab>().Lock = false;
			}
			DictList.Add(gameObject);
		}
		string format = "<color=#4F71EA>{0}</color> <size=15>/</size> <color=#7f7e81>{1}</color>";
		AchieveText.text = string.Format(format, num, num2);
		DictSelect_CharacterClick();
		DictionaryExit(0);
		Canvas.ForceUpdateCanvases();
		base.gameObject.SetActive(value: false);
	}

	public void DictionaryOver(int index)
	{
		if (DictList[index].GetComponent<DictionaryPrefab>().Lock || (FixIndex != index && FixIndex != -1))
		{
			return;
		}
		ViewWindow.SetActive(value: true);
		NonFocusText.SetActive(value: false);
		OpenDict(DictList[index].GetComponent<DictionaryPrefab>());
		NowFocus = index;
		if (NowSelectIndex == index)
		{
			return;
		}
		foreach (GameObject dict in DictList)
		{
			if (dict.GetComponent<DictionaryPrefab>().Index != NowSelectIndex && !dict.GetComponent<DictionaryPrefab>().Lock)
			{
				dict.GetComponent<DictionaryPrefab>().BG.sprite = BG_Normal;
				dict.GetComponent<DictionaryPrefab>().Title.color = Color.gray;
				dict.GetComponent<DictionaryPrefab>().PercentText.color = new Color(1f, 1f, 1f, 0.2f);
			}
		}
		DictList[index].GetComponent<DictionaryPrefab>().BG.sprite = BG_Over;
		DictList[index].GetComponent<DictionaryPrefab>().Title.color = Color.white;
		DictList[index].GetComponent<DictionaryPrefab>().PercentGuage.color = new Color(1f, 1f, 1f, 1f);
		DictList[index].GetComponent<DictionaryPrefab>().PercentGuage.sprite = PercentBG_Over;
		DictList[index].GetComponent<DictionaryPrefab>().PercentText.color = Misc.HexColor("838383FF");
	}

	public void DictionaryClick(int index)
	{
		if (DictList[index].GetComponent<DictionaryPrefab>().Lock)
		{
			return;
		}
		MasterAudio.PlaySound("ArkSystemTap");
		if (NowSelectIndex == index)
		{
			if (FixIndex == -1)
			{
				FixIndex = index;
			}
			return;
		}
		FixIndex = index;
		DictionaryOver(index);
		NowSelectIndex = index;
		NowFocus = index;
		foreach (GameObject dict in DictList)
		{
			if (dict.GetComponent<DictionaryPrefab>().Index != NowSelectIndex && !dict.GetComponent<DictionaryPrefab>().Lock)
			{
				dict.GetComponent<DictionaryPrefab>().BG.sprite = BG_Normal;
				dict.GetComponent<DictionaryPrefab>().Icon.sprite = Icon_CanOpen;
				dict.GetComponent<DictionaryPrefab>().Title.color = Color.gray;
				dict.GetComponent<DictionaryPrefab>().PercentGuage.color = new Color(1f, 1f, 1f, 0f);
				dict.GetComponent<DictionaryPrefab>().PercentText.color = new Color(1f, 1f, 1f, 0.2f);
			}
		}
		DictList[index].GetComponent<DictionaryPrefab>().BG.sprite = BG_Click;
		DictList[index].GetComponent<DictionaryPrefab>().Icon.sprite = Icon_NowOpen;
		DictList[index].GetComponent<DictionaryPrefab>().Title.color = Color.black;
		DictList[index].GetComponent<DictionaryPrefab>().PercentGuage.color = new Color(1f, 1f, 1f, 1f);
		DictList[index].GetComponent<DictionaryPrefab>().PercentGuage.sprite = PercentBG_Click;
		DictList[index].GetComponent<DictionaryPrefab>().PercentText.color = new Color(1f, 1f, 1f, 1f);
		OpenDict(DictList[index].GetComponent<DictionaryPrefab>());
	}

	public void DictionaryExit(int index)
	{
		NowFocus = -1;
		if (FixIndex == -1)
		{
			ViewWindow.SetActive(value: false);
			NonFocusText.SetActive(value: true);
			NowSelectIndex = -1;
			foreach (GameObject dict in DictList)
			{
				if (!dict.GetComponent<DictionaryPrefab>().Lock)
				{
					dict.GetComponent<DictionaryPrefab>().BG.sprite = BG_Normal;
					dict.GetComponent<DictionaryPrefab>().Icon.sprite = Icon_CanOpen;
					dict.GetComponent<DictionaryPrefab>().Title.color = Color.gray;
					dict.GetComponent<DictionaryPrefab>().PercentGuage.color = new Color(1f, 1f, 1f, 0f);
					dict.GetComponent<DictionaryPrefab>().PercentText.color = new Color(1f, 1f, 1f, 0.2f);
				}
			}
		}
		if (DictList[index].GetComponent<DictionaryPrefab>().Lock || NowSelectIndex == index)
		{
			return;
		}
		foreach (GameObject dict2 in DictList)
		{
			if (dict2.GetComponent<DictionaryPrefab>().Index != NowSelectIndex && !dict2.GetComponent<DictionaryPrefab>().Lock)
			{
				dict2.GetComponent<DictionaryPrefab>().BG.sprite = BG_Normal;
				dict2.GetComponent<DictionaryPrefab>().Icon.sprite = Icon_CanOpen;
				dict2.GetComponent<DictionaryPrefab>().Title.color = Color.gray;
				dict2.GetComponent<DictionaryPrefab>().PercentGuage.color = new Color(1f, 1f, 1f, 0f);
				dict2.GetComponent<DictionaryPrefab>().PercentText.color = new Color(1f, 1f, 1f, 0.2f);
			}
		}
	}

	private void OpenDict(DictionaryPrefab NowDict)
	{
		if (NowDict.Lock)
		{
			return;
		}
		DictTitle.text = NowDict.Title.text;
		if (NowDict.MainImage is Sprite)
		{
			DictImage.gameObject.SetActive(value: true);
			ImageAlign.SetActive(value: false);
			DictImage.sprite = (Sprite)NowDict.MainImage;
			DictImage.preserveAspect = true;
		}
		else if (NowDict.MainImage is Texture2D)
		{
			DictImage.gameObject.SetActive(value: true);
			ImageAlign.SetActive(value: false);
			DictImage.sprite = Sprite.Create((Texture2D)NowDict.MainImage, new Rect(0f, 0f, (NowDict.MainImage as Texture2D).width, (NowDict.MainImage as Texture2D).height), new Vector2(0.5f, 0.5f));
			DictImage.preserveAspect = true;
		}
		else
		{
			DictImage.gameObject.SetActive(value: false);
			ImageAlign.SetActive(value: true);
			ChildClear.Clear(ImageAlign.transform);
			_ = (GameObject)Object.Instantiate(NowDict.MainImage, ImageAlign.transform);
		}
		ChildClear.Clear(DescAlign);
		GameObject gameObject = null;
		for (int i = 0; i < NowDict.Desc.Length; i++)
		{
			if (SaveManager.NowData.unlockList.UnlockDictsKey.Contains(NowDict.ObjectName + i))
			{
				Object.Instantiate(DescObj, DescAlign).GetComponent<TextMeshProUGUI>().text += NowDict.Desc[i].Desc;
				if (i == NowDict.Desc.Length)
				{
					break;
				}
				gameObject = Object.Instantiate(LineObj, DescAlign);
			}
		}
		for (int j = 0; j < DescAlign.childCount; j++)
		{
			if (DescAlign.GetChild(j).gameObject == gameObject)
			{
				Object.Destroy(gameObject);
			}
		}
		if (SaveManager.NowData.unlockList.NewCheckKey.Contains(NowDict.Title.text))
		{
			NowDict.NewAlarm.SetActive(value: false);
		}
		else
		{
			SaveManager.NowData.unlockList.NewCheckKey.Add(NowDict.Title.text);
			NowDict.NewAlarm.SetActive(value: false);
		}
		Canvas.ForceUpdateCanvases();
	}

	public void DictSelect_CharacterOver()
	{
		if (NowSelectType != 0)
		{
			DictSelect_Character.BG.sprite = Select_Over;
			DictSelect_Character.Desc.color = Misc.HexColor("1d1d1e");
			if (NowSelectType != 1)
			{
				DictSelect_Term.BG.sprite = Select_Normal;
				DictSelect_Term.Desc.color = Misc.HexColor("6e6f75");
				DictSelect_Term.Desc.fontStyle = FontStyles.Normal;
			}
		}
	}

	public void DictSelect_CharacterClick()
	{
		if (NowSelectType != 0)
		{
			NowSelectType = 0;
			DictSelect_Character.BG.sprite = Select_Click;
			DictSelect_Character.Desc.color = Misc.HexColor("1d1d1e");
			DictSelect_Character.Desc.fontStyle = FontStyles.Bold;
			if (NowSelectType != 1)
			{
				DictSelect_Term.BG.sprite = Select_Normal;
				DictSelect_Term.Desc.color = Misc.HexColor("6e6f75");
				DictSelect_Term.Desc.fontStyle = FontStyles.Normal;
				OpenType((Dict_Type)NowSelectType);
			}
		}
	}

	public void DictSelect_CharacterExit()
	{
		if (NowSelectType != 0)
		{
			DictSelect_Character.BG.sprite = Select_Normal;
			DictSelect_Character.Desc.color = Misc.HexColor("6e6f75");
			DictSelect_Character.Desc.fontStyle = FontStyles.Normal;
			if (NowSelectType != 1)
			{
				DictSelect_Term.BG.sprite = Select_Normal;
				DictSelect_Term.Desc.color = Misc.HexColor("6e6f75");
				DictSelect_Term.Desc.fontStyle = FontStyles.Normal;
			}
		}
	}

	public void DictSelect_TermOver()
	{
		if (NowSelectType != 1)
		{
			DictSelect_Term.BG.sprite = Select_Over;
			DictSelect_Term.Desc.color = Misc.HexColor("1d1d1e");
			if (NowSelectType != 0)
			{
				DictSelect_Character.BG.sprite = Select_Normal;
				DictSelect_Character.Desc.color = Misc.HexColor("6e6f75");
				DictSelect_Character.Desc.fontStyle = FontStyles.Normal;
			}
		}
	}

	public void DictSelect_TermClick()
	{
		if (NowSelectType != 1)
		{
			NowSelectType = 1;
			DictSelect_Term.BG.sprite = Select_Click;
			DictSelect_Term.Desc.color = Misc.HexColor("1d1d1e");
			DictSelect_Term.Desc.fontStyle = FontStyles.Bold;
			if (NowSelectType != 0)
			{
				DictSelect_Character.BG.sprite = Select_Normal;
				DictSelect_Character.Desc.color = Misc.HexColor("6e6f75");
				DictSelect_Character.Desc.fontStyle = FontStyles.Normal;
				OpenType((Dict_Type)NowSelectType);
			}
		}
	}

	public void DictSelect_TermExit()
	{
		if (NowSelectType != 1)
		{
			DictSelect_Term.BG.sprite = Select_Normal;
			DictSelect_Term.Desc.color = Misc.HexColor("6e6f75");
			DictSelect_Term.Desc.fontStyle = FontStyles.Normal;
			if (NowSelectType != 0)
			{
				DictSelect_Character.BG.sprite = Select_Normal;
				DictSelect_Character.Desc.color = Misc.HexColor("6e6f75");
				DictSelect_Character.Desc.fontStyle = FontStyles.Normal;
			}
		}
	}

	private void OpenType(Dict_Type type)
	{
		if (NowTime == Dict_Time.REAL)
		{
			if (type == Dict_Type.CHARACTER)
			{
				foreach (DictionaryPrefab dict_Term in Dict_TermList)
				{
					dict_Term.gameObject.SetActive(value: false);
				}
				foreach (DictionaryPrefab dict_Char in Dict_CharList)
				{
					if (dict_Char.time == Dict_Time.REAL)
					{
						dict_Char.gameObject.SetActive(value: true);
					}
				}
			}
			if (type == Dict_Type.TERM)
			{
				foreach (DictionaryPrefab dict_Term2 in Dict_TermList)
				{
					if (dict_Term2.time == Dict_Time.REAL)
					{
						dict_Term2.gameObject.SetActive(value: true);
					}
				}
				foreach (DictionaryPrefab dict_Char2 in Dict_CharList)
				{
					dict_Char2.gameObject.SetActive(value: false);
				}
			}
		}
		if (NowTime != Dict_Time.VIRTUAL)
		{
			return;
		}
		if (type == Dict_Type.CHARACTER)
		{
			foreach (DictionaryPrefab dict_Term3 in Dict_TermList)
			{
				dict_Term3.gameObject.SetActive(value: false);
			}
			foreach (DictionaryPrefab dict_Char3 in Dict_CharList)
			{
				if (dict_Char3.time == Dict_Time.VIRTUAL)
				{
					dict_Char3.gameObject.SetActive(value: true);
				}
			}
		}
		if (type != Dict_Type.TERM)
		{
			return;
		}
		foreach (DictionaryPrefab dict_Term4 in Dict_TermList)
		{
			if (dict_Term4.time == Dict_Time.VIRTUAL)
			{
				dict_Term4.gameObject.SetActive(value: true);
			}
		}
		foreach (DictionaryPrefab dict_Char4 in Dict_CharList)
		{
			dict_Char4.gameObject.SetActive(value: false);
		}
	}

	public void ChangeTime()
	{
		if (NowTime == Dict_Time.REAL)
		{
			NowTime = Dict_Time.VIRTUAL;
			ToggleButtonImage.transform.DOMoveX(OnText.transform.position.x, 0.1f);
			ToggleButtonImage.GetComponent<Image>().sprite = ToggleOffSprite;
			OffText.SetActive(value: true);
			OnText.SetActive(value: false);
		}
		else if (NowTime == Dict_Time.VIRTUAL)
		{
			NowTime = Dict_Time.REAL;
			ToggleButtonImage.transform.DOMoveX(OffText.transform.position.x, 0.1f);
			ToggleButtonImage.GetComponent<Image>().sprite = ToggleOnSprite;
			OffText.SetActive(value: false);
			OnText.SetActive(value: true);
		}
		foreach (GameObject dict in DictList)
		{
			if (dict.GetComponent<DictionaryPrefab>().time == NowTime && dict.GetComponent<DictionaryPrefab>().type == (Dict_Type)NowSelectType)
			{
				dict.SetActive(value: true);
			}
			else
			{
				dict.SetActive(value: false);
			}
		}
	}
}

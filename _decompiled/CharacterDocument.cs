using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterDocument : MonoBehaviour
{
	public struct Myskins(string _charKey, string _skinKey)
	{
		public string charKey = _charKey;

		public string skinKey = _skinKey;
	}

	public TextMeshProUGUI Name;

	public Image PositionImage;

	public Transform FaceAlign;

	public TextMeshProUGUI CharDesc;

	public TextMeshProUGUI SelectWord;

	public Sprite DealIcon;

	public Sprite TankIcon;

	public Sprite HealIcon;

	public GameObject ExpertClearObj;

	public GameObject NormalClearObj;

	public GameObject NonSelectFGObj;

	public CharSelect_CampUI Main;

	public GDECharacterData data;

	public GameObject MouseOverLine;

	public GameObject LevelText;

	public GameObject FriendShipLine;

	public GameObject FriendShipObj;

	public List<GameObject> FriendShipIcon = new List<GameObject>();

	[SerializeField]
	public int Index;

	public int SkinIndex;

	public List<Myskins> MySkinList = new List<Myskins>();

	public void Init(GDECharacterData _data)
	{
		if (_data == null)
		{
			return;
		}
		data = _data;
		CharInfoSet();
		MoveAfterAction(Index);
		if (PlayData.TSavedata.Party.Count == 3)
		{
			LevelText.SetActive(value: true);
		}
		else
		{
			LevelText.SetActive(value: false);
		}
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(data.Key);
		if (data.Key == GDEItemKeys.Character_Phoenix)
		{
			FriendShipObj.SetActive(value: true);
			FriendShipLine.SetActive(value: false);
		}
		else if (!Misc.IsOriginPlaybleChar(data.Key))
		{
			FriendShipObj.SetActive(value: true);
			FriendShipLine.SetActive(charData.FriendshipLV < 4 && charData.IsCrimsonDialogue);
		}
		else
		{
			FriendShipObj.SetActive(data.CanFriendShip);
			FriendShipLine.SetActive(charData.FriendshipLV < 4 && charData.IsCrimsonDialogue && data.CanFriendShip);
		}
		foreach (GameObject item in FriendShipIcon)
		{
			item.SetActive(value: false);
		}
		for (int i = 0; i < charData.FriendshipLV; i++)
		{
			FriendShipIcon[i].SetActive(value: true);
		}
		GetSkinData();
		if (Index == 0)
		{
			Main.SkinBtn.gameObject.SetActive(MySkinList.Count > 1);
		}
		if (MySkinList.Count <= 1)
		{
			return;
		}
		int j;
		for (j = 0; j < MySkinList.Count; j++)
		{
			if (SaveManager.NowData.EnableSkins.Any((SkinData v) => v.skinKey == MySkinList[j].skinKey))
			{
				SkinIndex = j;
				break;
			}
		}
	}

	private void GetSkinData()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character_Skin, out dataKeys);
		List<GDECharacter_SkinData> skinDatas = new List<GDECharacter_SkinData>();
		dataKeys.ForEach(delegate(string v)
		{
			skinDatas.Add(new GDECharacter_SkinData(v));
		});
		skinDatas = skinDatas.Where((GDECharacter_SkinData v) => v.Character.Key == data.Key).ToList();
		MySkinList.Add(new Myskins(data.Key, null));
		foreach (GDECharacter_SkinData item in skinDatas)
		{
			if ((!(item.SkinType.Key == GDEItemKeys.Character_SkinType_Swim) || CharacterSkinData.SteamDLCCheck(2780000u)) && (!(item.SkinType.Key == GDEItemKeys.Character_SkinType_Casino) || CharacterSkinData.SteamDLCCheck(3193720u)))
			{
				MySkinList.Add(new Myskins(item.Character.Key, item.Key));
			}
		}
	}

	public void ChangeSkin()
	{
		SkinIndex++;
		if (SkinIndex >= MySkinList.Count)
		{
			SkinIndex = 0;
		}
		CharacterSkinData.ChangeSkin(MySkinList[SkinIndex].charKey, MySkinList[SkinIndex].skinKey);
		Main.SkinChange();
	}

	private void Update()
	{
		if (Index == 0)
		{
			GetComponent<RectTransform>().SetAsLastSibling();
			LevelText.GetComponent<Image>().color = Color.white;
			Main.FaceList.Find((CharSelect_Face a) => a.Key == data.Key).On();
		}
		else
		{
			LevelText.GetComponent<Image>().color = Misc.HexColor("3C3C3C");
			Main.FaceList.Find((CharSelect_Face a) => a.Key == data.Key).Off();
		}
		if (Index == 2)
		{
			GetComponent<RectTransform>().SetAsFirstSibling();
		}
		if (Main.NowSelectedKey != data.Key)
		{
			MouseOverLine.SetActive(value: false);
		}
	}

	private void CharInfoSet()
	{
		Name.text = data.name;
		CharDesc.text = data.SelectInfo;
		SelectWord.text = data.CampSelectWord;
		if (data.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			PositionImage.sprite = DealIcon;
		}
		else if (data.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			PositionImage.sprite = TankIcon;
		}
		else
		{
			PositionImage.sprite = HealIcon;
		}
		string text = "";
		text = ((!CharacterSkinData.SkinCheck(data.Key)) ? data.BattleChar_Path : CharacterSkinData.GetBattleChar(data));
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, FaceAlign);
		ClearObjSet();
	}

	private void ClearObjSet()
	{
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(data.Key);
		bool flag = false;
		bool active = false;
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			if (charData.HopeExpertClear >= 1)
			{
				flag = true;
			}
			else if (charData.HopeNomalClear >= 1)
			{
				active = true;
			}
		}
		else if (charData.ExpertClear >= 1)
		{
			flag = true;
		}
		else if (charData.NomalClear >= 1)
		{
			active = true;
		}
		ExpertClearObj.SetActive(flag);
		if (!flag)
		{
			NormalClearObj.SetActive(active);
		}
	}

	public void MoveList(List<Vector3> _posList, List<Quaternion> _rotList, List<int> _orderList, int i)
	{
		Index = i;
		NonSelectFGObj.SetActive(value: true);
		base.transform.DOMove(_posList[i], 0.15f);
		base.transform.DORotateQuaternion(_rotList[i], 0.15f);
		MoveAfterAction(i);
	}

	private void MoveAfterAction(int i)
	{
		if (i == 0)
		{
			NonSelectFGObj.SetActive(value: false);
			Main.NowSelectedKey = data.Key;
			BattleAlly battleAlly = PlayData.TempBattleChar(data);
			Main.Preview.Info = battleAlly.Info;
			Main.SkinBtn.gameObject.SetActive(MySkinList.Count > 1);
		}
		else
		{
			NonSelectFGObj.SetActive(value: true);
		}
	}

	public void OnPointerEnter()
	{
		if (Index == 0)
		{
			MouseOverLine.SetActive(value: true);
		}
	}

	public void OnPointerExit()
	{
		if (Index == 0)
		{
			MouseOverLine.SetActive(value: false);
		}
	}

	public void OnPointerClick()
	{
		if (Index != 0)
		{
			return;
		}
		for (int i = 0; i < Main.CharList.Count; i++)
		{
			if (Index == 0)
			{
				break;
			}
			Main.SetListNextTr();
		}
		Main.NowSelectedKey = data.Key;
		Main.RecruitWindowOn(data.Key);
	}

	private Vector2 GetRenderedTextSize(TextMeshProUGUI tmp)
	{
		TMP_TextInfo textInfo = tmp.textInfo;
		TMP_CharacterInfo[] characterInfo = textInfo.characterInfo;
		Vector2 vector = characterInfo[0].bottomLeft;
		Vector2 vector2 = characterInfo[0].topRight;
		for (int i = 1; i < textInfo.characterCount; i++)
		{
			if (characterInfo[i].isVisible)
			{
				vector.x = Mathf.Min(vector.x, characterInfo[i].bottomLeft.x);
				vector.y = Mathf.Min(vector.y, characterInfo[i].bottomLeft.y);
				vector2.x = Mathf.Max(vector2.x, characterInfo[i].topRight.x);
				vector2.y = Mathf.Max(vector2.y, characterInfo[i].topRight.y);
			}
		}
		return vector2 - vector;
	}

	private bool CheckTMProOver()
	{
		Vector2 renderedTextSize = GetRenderedTextSize(CharDesc);
		Vector2 sizeDelta = CharDesc.rectTransform.sizeDelta;
		if (!(renderedTextSize.x > sizeDelta.x))
		{
			return renderedTextSize.y > sizeDelta.y;
		}
		return true;
	}
}

using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RuleItemPrefab : MonoBehaviour
{
	public Image MyBox;

	public Image MyIcon;

	public TextMeshProUGUI Title;

	public TextMeshProUGUI Desc;

	public GameObject DifficultyStar;

	public Transform StarAlign;

	public Image ClearIcon;

	public GDESpecialRuleData Mydata;

	public ChallengeUI Main;

	public int index;

	public bool Lock;

	public Sprite Star_NoColor;

	public EClear ClearState;

	public bool Clear;

	public GameObject LockObj;

	public GameObject ClearObj;

	public Sprite NormalClearSprite;

	public Sprite ExpertClearSprite;

	public GameObject Window;

	public GameObject Basic;

	public List<ItemBase> Reward = new List<ItemBase>();

	public VerticalLayoutGroup TextAlign;

	public void Init(GDESpecialRuleData data)
	{
		if (data == null)
		{
			return;
		}
		Mydata = data;
		AddressableLoadManager.LoadAsyncAction(Mydata.Icon_Path, AddressableLoadManager.ManageType.Stage, MyIcon);
		Title.text = Mydata.Name;
		Desc.text = Mydata.SimpleText;
		MyIcon.color = new Color(1f, 1f, 1f, 0.3f);
		for (int i = 0; i < data.Reward.Count; i++)
		{
			string key = data.Reward[i];
			if (data.Reward[i].Contains("S_"))
			{
				key = "SkillBookLucy";
			}
			Reward.Add(ItemBase.GetItem(key, data.RewardCount[i]));
		}
		Main.Reward.Add(Reward);
		if (!SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Contains(Mydata.Key) && !SaveManager.savemanager._DebugMode)
		{
			Lock = true;
			MyIcon.color = new Color(1f, 1f, 1f, 0.1f);
			Title.text = ScriptLocalization.UI_Collections_ItemInfo.Lock;
			Desc.text = "???";
			DifficultyStar.GetComponent<Image>().sprite = Star_NoColor;
		}
		if (SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Normal.Contains(Mydata.Key))
		{
			ClearState = EClear.Normal;
			ClearIcon.sprite = NormalClearSprite;
		}
		if (SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Expert.Contains(Mydata.Key))
		{
			ClearState = EClear.Expert;
			ClearIcon.sprite = ExpertClearSprite;
		}
		if (ClearState != EClear.None)
		{
			Clear = true;
		}
		ClearObj.SetActive(Clear);
		LockObj.SetActive(Lock);
		for (int j = 0; j < Mydata.Difficulty; j++)
		{
			Object.Instantiate(DifficultyStar, StarAlign).SetActive(value: true);
		}
		StartCoroutine(Co_Delay());
	}

	private IEnumerator Co_Delay()
	{
		TextAlign.enabled = false;
		yield return null;
		TextAlign.enabled = true;
	}

	public void OnPointerClick()
	{
		if (!Lock)
		{
			Main.RuleApply();
		}
	}

	public void OnPointerEnter()
	{
		Main.Click(index);
	}

	public void OnPointerExit()
	{
	}
}

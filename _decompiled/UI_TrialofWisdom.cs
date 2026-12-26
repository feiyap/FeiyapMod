using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_TrialofWisdom : UI
{
	public List<Skill> ListofSkills = new List<Skill>();

	public List<Skill> ListofSkillsOpen = new List<Skill>();

	public List<GDESkillData> DeckLists = new List<GDESkillData>();

	public List<GameObject> ButtonChilds;

	public GameObject Button;

	public List<Transform> Positions;

	public int NowDrawNum;

	public Transform MainPosition;

	public Button DrawBtn;

	public int QuestNum;

	public TextMeshProUGUI CheckText;

	public TextMeshProUGUI ConditionalText;

	public TextMeshProUGUI RemainText;

	public override void Start()
	{
		base.Start();
		NowDrawNum = 0;
		QuestNum = 2;
		foreach (BattleChar @char in PlayData.TempBattleTeam.Chars)
		{
			foreach (Skill skill in @char.Skills)
			{
				ListofSkills.Add(skill);
			}
		}
		ListofSkills = Misc.Shuffle(ListofSkills);
	}

	public void Update()
	{
		if (NowDrawNum <= 5)
		{
			DrawBtn.interactable = true;
		}
		else
		{
			DrawBtn.interactable = false;
		}
	}

	public void DrawButton()
	{
		if (NowDrawNum > 5)
		{
			return;
		}
		Skill skill = ListofSkills.Dequeue();
		ListofSkillsOpen.Add(skill);
		GameObject gameObject = new GameObject("Temp");
		GameObject obj = Object.Instantiate(Button);
		gameObject.transform.SetParent(MainPosition);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		obj.transform.SetParent(gameObject.transform);
		Misc.UIInit(obj);
		obj.GetComponent<SkillButtonMain>().Skillbutton.gameObject.SetActive(value: false);
		obj.GetComponent<SkillButtonMain>().SkillbuttonBig.gameObject.SetActive(value: true);
		obj.GetComponent<SkillButtonMain>().SkillbuttonBig.InputData(skill, null, IsUseMain: true);
		gameObject.transform.DOMove(Positions[NowDrawNum].position, 0.2f);
		NowDrawNum++;
		RemainText.text = "남은 횟수 : " + (6 - NowDrawNum) + "회";
		if (NowDrawNum != 6)
		{
			return;
		}
		CheckText.gameObject.SetActive(value: true);
		foreach (GameObject buttonChild in ButtonChilds)
		{
			buttonChild.SetActive(value: false);
		}
		if (ClearCheck())
		{
			CheckText.text = "성공";
		}
		else
		{
			CheckText.text = "실패";
		}
	}

	public bool ClearCheck()
	{
		int num = 0;
		switch (QuestNum)
		{
		case 1:
			foreach (Skill item in ListofSkillsOpen)
			{
				num += item.AP;
			}
			if (num >= 10)
			{
				return true;
			}
			break;
		case 2:
			foreach (Skill item2 in ListofSkillsOpen)
			{
				if (item2.AP >= 3)
				{
					return true;
				}
			}
			break;
		case 3:
			foreach (Skill item3 in ListofSkillsOpen)
			{
				foreach (BuffTag item4 in item3.ReturnAllBuffs())
				{
					if (item4.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
					{
						num++;
						if (num >= 2)
						{
							return true;
						}
						break;
					}
				}
			}
			break;
		case 4:
			foreach (Skill item5 in ListofSkillsOpen)
			{
				foreach (BuffTag item6 in item5.ReturnAllBuffs())
				{
					if (item6.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl || item6.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
					{
						num++;
						if (num >= 2)
						{
							return true;
						}
						break;
					}
				}
			}
			break;
		case 5:
			foreach (Skill item7 in ListofSkillsOpen)
			{
				foreach (BuffTag item8 in item7.ReturnAllBuffs())
				{
					if (!item8.BuffData.Debuff)
					{
						num++;
						if (num >= 2)
						{
							return true;
						}
						break;
					}
				}
			}
			break;
		case 6:
			foreach (Skill item9 in ListofSkillsOpen)
			{
				if (item9.IsHeal)
				{
					num++;
					if (num >= 3)
					{
						return true;
					}
				}
			}
			break;
		case 7:
			foreach (Skill item10 in ListofSkillsOpen)
			{
				if (item10.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}

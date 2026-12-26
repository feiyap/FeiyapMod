using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using UnityEngine;

public class SkillWindow : MonoBehaviour
{
	private RectTransform rectTransform;

	public GameObject SkillButton;

	public RectTransform StartPos;

	public RectTransform WastePos;

	private Vector3 ViewNumPos;

	private List<SkillButton> G_WindowSkills = new List<SkillButton>();

	public AnimationCurve XCurve;

	public AnimationCurve YCurve;

	public GameObject DrawParticle;

	public bool SkillCo;

	private List<SkillButton> G_WindowSkillsAll = new List<SkillButton>();

	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).tag == "SkillButton")
			{
				base.transform.GetChild(i).gameObject.tag = "Untagged";
				Object.Destroy(base.transform.GetChild(i).gameObject);
			}
		}
		rectTransform = GetComponent<RectTransform>();
		ViewNumPos = new Vector3(25f, 0f);
	}

	private void Update()
	{
		if (SaveManager.NowData.GameOptions.ViewSkillNum)
		{
			rectTransform.anchoredPosition = ViewNumPos;
		}
		else
		{
			rectTransform.anchoredPosition = Vector3.zero;
		}
	}

	private bool SkillClickCheck(SkillButton s)
	{
		if (s.Myskill.Master.Dummy)
		{
			return true;
		}
		if (s.IsNowCasting)
		{
			return true;
		}
		if (s.isBattleMainSkills && (BattleSystem.instance.DelayWait || !BattleSystem.instance.ActWindow.On))
		{
			return true;
		}
		if (BattleSystem.instance.TargetSelecting && !s.Myskill.BasicSkill && BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_skill)
		{
			if (BattleSystem.instance.SkillTargetReturn(BattleSystem.instance.SelectedSkill, s.Myskill))
			{
				return true;
			}
			BattleSystem.instance.SkillTargetAdd(s.Myskill);
		}
		return false;
	}

	public IEnumerator SkillInstantiate(BattleTeam data, bool itsdraw)
	{
		SkillCo = true;
		GetSkillData(data);
		G_WindowSkills.Clear();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).tag == "SkillButton")
			{
				SkillButtonMain component = base.transform.GetChild(i).GetComponent<SkillButtonMain>();
				if (component != null)
				{
					G_WindowSkills.Add(component.Skillbutton);
				}
			}
		}
		for (int j = 0; j < G_WindowSkills.Count; j++)
		{
			bool flag = false;
			for (int k = 0; k < data.Skills.Count; k++)
			{
				if (G_WindowSkills[j].Myskill == data.Skills[k])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				BattleSystem.instance.ListWait = true;
				G_WindowSkills[j].Remove();
			}
		}
		for (int l = 0; l < data.Skills.Count; l++)
		{
			bool flag2 = false;
			for (int m = 0; m < G_WindowSkills.Count; m++)
			{
				if (data.Skills[l] == G_WindowSkills[m].Myskill)
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				continue;
			}
			BattleSystem.instance.ListWait = true;
			GameObject Temp = Object.Instantiate(SkillButton, base.transform);
			Skill Tempsss = data.Skills[l];
			Temp.GetComponent<SkillButtonMain>().Skillbutton.InputData(data.Skills[l]);
			yield return new WaitForFixedUpdate();
			if (l != data.Skills.Count - 1)
			{
				G_WindowSkillsAll.Clear();
				for (int n = 0; n < base.transform.childCount; n++)
				{
					if (base.transform.childCount > n)
					{
						SkillButtonMain component2 = base.transform.GetChild(n).GetComponent<SkillButtonMain>();
						if (component2 != null)
						{
							G_WindowSkillsAll.Add(component2.Skillbutton);
						}
					}
				}
				_ = l;
				for (int num = 0; num < G_WindowSkillsAll.Count; num++)
				{
					if (G_WindowSkillsAll[num].AlreadyWasted && l > num)
					{
						l++;
					}
				}
				Temp.transform.SetSiblingIndex(l);
			}
			if (itsdraw)
			{
				yield return new WaitForFixedUpdate();
				GameObject gameObject = Object.Instantiate(DrawParticle, StartPos);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.SetParent(BattleSystem.instance.MainUICanvas.transform);
				gameObject.transform.DOPath(Misc.GetQuadraticBezierPointsRight(gameObject.transform.position, Temp.GetComponent<SkillButtonMain>().Trashbutton.transform.position, Random.Range(3f, 6f)), 0.25f).SetEase(Ease.InOutSine);
				if (Tempsss.MySkill.User == "Lucy" || Tempsss.MySkill.Rare)
				{
					gameObject.GetComponent<CardAniParticle>().ColorChangeRed();
				}
				else if (Tempsss.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill || Tempsss.MySkill.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
				{
					gameObject.GetComponent<CardAniParticle>().ColorChangeWhite();
				}
				else
				{
					gameObject.GetComponent<CardAniParticle>().ColorChangeYello();
				}
			}
			yield return new WaitForSeconds(0.25f);
		}
		GetSkillData(data);
		BattleSystem.instance.ListWait = false;
		yield return null;
		SkillCo = false;
	}

	public void GetSkillData(BattleTeam data)
	{
		List<SkillButton> list = new List<SkillButton>();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).tag == "SkillButton")
			{
				SkillButtonMain component = base.transform.GetChild(i).GetComponent<SkillButtonMain>();
				if (component != null)
				{
					list.Add(component.Skillbutton);
				}
			}
		}
		foreach (SkillButton item in list)
		{
			item.init();
			item.InputData(item.Myskill);
		}
	}

	public void WasteLightMove(Transform StartP, Skill sk)
	{
		GameObject gameObject = Object.Instantiate(DrawParticle, StartP);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.SetParent(BattleSystem.instance.MainUICanvas.transform);
		gameObject.transform.DOPath(Misc.GetQuadraticBezierPointsRight(gameObject.transform.position, WastePos.transform.position, Random.Range(4f, 6f)), 0.25f).SetEase(Ease.InOutSine);
		if (sk.MySkill.User == "Lucy" || sk.MySkill.Rare)
		{
			gameObject.GetComponent<CardAniParticle>().ColorChangeRed();
		}
		else if (sk.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill || sk.MySkill.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
		{
			gameObject.GetComponent<CardAniParticle>().ColorChangeWhite();
		}
		else
		{
			gameObject.GetComponent<CardAniParticle>().ColorChangeYello();
		}
	}

	public void DeckShuffle(Skill sk)
	{
		GameObject gameObject = Object.Instantiate(DrawParticle, WastePos);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.SetParent(BattleSystem.instance.MainUICanvas.transform);
		gameObject.transform.DOPath(Misc.GetQuadraticBezierPointsRight(gameObject.transform.position, StartPos.transform.position, Random.Range(3f, 6f)), 0.25f).SetEase(Ease.InOutSine);
		if (sk.MySkill.User == "Lucy" || sk.MySkill.Rare)
		{
			gameObject.GetComponent<CardAniParticle>().ColorChangeRed();
		}
		else if (sk.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill || sk.MySkill.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
		{
			gameObject.GetComponent<CardAniParticle>().ColorChangeWhite();
		}
		else
		{
			gameObject.GetComponent<CardAniParticle>().ColorChangeYello();
		}
	}
}

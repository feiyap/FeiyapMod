using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillTextPrefab : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public BattleChar MyChar;

	public Skill MySkill;

	public TextMeshProUGUI MyText;

	public Material EnforceMaterial;

	public bool IsBasic;

	public void OnPointerEnter(PointerEventData eventData)
	{
		ToolTipWindow.SkillToolTip(base.transform, MySkill, MyChar);
		MyText.fontStyle = FontStyles.Bold;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ToolTipWindow.ToolTipDestroy();
		MyText.fontStyle = FontStyles.Normal;
	}

	public void Init()
	{
		string text = MyText.text;
		List<char> list = new List<char>();
		string text2 = text;
		foreach (char item in text2)
		{
			list.Add(item);
		}
		if (list.Count > 10)
		{
			list.RemoveRange(10, list.Count - 10);
			list.Add('.');
			list.Add('.');
			list.Add('.');
		}
		char[] array = new char[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			array[j] = list[j];
		}
		string text3 = new string(array);
		if (IsBasic)
		{
			MyText.text = "<sprite name=Basic>" + text3;
		}
		else
		{
			MyText.text = text3;
		}
		if (MySkill.Enforce)
		{
			MyText.text += "+";
			MyText.color = SkillButton.EnforceColor;
			MyText.fontSharedMaterial = EnforceMaterial;
		}
		else if (MySkill.Enforce_Weak || MySkill.Enforce_CantUse)
		{
			MyText.color = SkillButton.EnforceWeakColor;
		}
	}
}

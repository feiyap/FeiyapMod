using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class CharacterColleStatChange : MonoBehaviour
{
	internal CharacterStatGraph Graph;

	internal string Field;

	internal CharacterInfoColle Main;

	public TMP_Dropdown Dropdown;

	public void ValueChange(int New)
	{
		Main.ChangeField(Field, Mathf.Clamp(New, 0, 3));
	}

	public void UpdateInfo()
	{
		if (Main.Main_Schema.Get(Field, includeGame: true) is JValue value)
		{
			int info = value.Value<int>();
			SetInfo(info);
		}
		else
		{
			SetInfo(0);
		}
	}

	public void SetInfo(int A)
	{
		A = Mathf.Clamp(A, 0, 3);
		for (int i = 0; i < Graph.Graph.Count; i++)
		{
			Graph.Graph[i].SetActive(i < A);
		}
		Dropdown.SetValueWithoutNotify(A);
		if (Field == "StatView_Difficult")
		{
			if (A == 0)
			{
				Main.DifficultyText.text = "";
			}
			if (A == 1)
			{
				Main.DifficultyText.text = ScriptLocalization.UI_Collections_CharacterInfo.Difficulty_Easy;
			}
			if (A == 2)
			{
				Main.DifficultyText.text = ScriptLocalization.UI_Collections_CharacterInfo.Difficulty_Normal;
			}
			if (A == 3)
			{
				Main.DifficultyText.text = ScriptLocalization.UI_Collections_CharacterInfo.Difficulty_Hard;
			}
		}
	}

	public void Delete()
	{
		Main.DeleteField(Field);
	}
}

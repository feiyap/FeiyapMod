using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class CharacterStatusChange : MonoBehaviour
{
	public CharacterStatus Main;

	public string Field;

	public TextMeshProUGUI Label;

	public TMP_InputField InputField_A;

	public TMP_InputField InputField_B;

	public TextMeshProUGUI Show;

	public void ValueChange(string New)
	{
		string text = InputField_A.text;
		string text2 = InputField_B.text;
		if (int.TryParse(text, out var result) && int.TryParse(text2, out var result2))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "x", result },
				{ "y", result2 }
			};
			Main.ChangeField(Field, dictionary);
		}
	}

	public void UpdateInfo()
	{
		if (Main.Main_Schema.Get(Field, includeGame: true) is JObject jObject)
		{
			int a = 0;
			if (jObject.ContainsKey("x"))
			{
				a = jObject["x"].Value<int>();
			}
			int b = 0;
			if (jObject.ContainsKey("y"))
			{
				b = jObject["y"].Value<int>();
			}
			SetInfo(a, b);
		}
		else
		{
			SetInfo(0, 0);
		}
	}

	public void SetInfo(int A, int B)
	{
		InputField_A.text = A.ToString();
		InputField_B.text = B.ToString();
		string text = "";
		for (int i = 1; i <= 6; i++)
		{
			text += (int)(((float)B - (float)A) / 8f * ((float)i - 1f) + (float)A);
			if (i != 6)
			{
				text += "\t";
			}
		}
		Show.text = text;
	}

	public void Delete()
	{
		Main.DeleteField(Field);
	}
}

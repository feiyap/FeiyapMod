using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using ChronoArkMod.ModEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

public class CharacterTextChange : MonoBehaviour
{
	public CharacterText Main;

	public string Field;

	public TextMeshProUGUI Label;

	public ListEditorV2 ListEditor;

	public TMP_InputField InputField;

	public void UpdateInfo()
	{
		List<string> list = new List<string>();
		foreach (JToken item in (Main.Main_Schema.Get(Field, includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item is JValue)
			{
				string text = (item as JValue).Value<string>();
				if (!text.IsNullOrEmpty())
				{
					list.Add(text);
				}
			}
		}
		ListEditor.SetDatas(list);
	}

	public void ChangeItem()
	{
		List<string> list = ListEditor.Get<string>();
		Main.ChangeField(Field, list);
	}

	public void DeleteItem()
	{
		Main.DeleteField(Field);
	}

	public void AddItem()
	{
		string text = InputField.text;
		if (!text.IsNullOrEmpty())
		{
			ListEditor.AddData(text);
			ChangeItem();
		}
	}
}

using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace ChronoArkMod.ModEditor;

public class ChooseKeyID : MonoBehaviour
{
	public TMP_Dropdown Source;

	public TMP_InputField KeyIDContains;

	public TMP_InputField NameContains;

	public TMP_Dropdown MainDropDown;

	internal string FieldNameString = "Name";

	internal string Schema;

	internal UnityAction<string> ApplyDel;

	public TextMeshProUGUI Title;

	internal bool ContainsEmpty;

	internal bool ContainsNull;

	internal bool OnlyGame;

	public void InitFilter()
	{
		Source.ClearOptions();
		if (OnlyGame)
		{
			Source.AddOptions(new List<string> { "Game" });
		}
		else
		{
			Source.AddOptions(new List<string> { "Mod", "Game" });
		}
		MainDropDown.onValueChanged.RemoveAllListeners();
		Source.onValueChanged.AddListener(delegate
		{
			RefreshFilter();
		});
		KeyIDContains.text = "";
		KeyIDContains.onEndEdit.RemoveAllListeners();
		KeyIDContains.onEndEdit.AddListener(delegate
		{
			RefreshFilter();
		});
		NameContains.text = "";
		NameContains.onEndEdit.RemoveAllListeners();
		NameContains.onEndEdit.AddListener(delegate
		{
			RefreshFilter();
		});
		RefreshFilter();
	}

	public void RefreshFilter()
	{
		MainDropDown.ClearOptions();
		if (ContainsEmpty)
		{
			MainDropDown.options.Add(new TMP_Dropdown.OptionData(""));
		}
		if (ContainsNull)
		{
			MainDropDown.options.Add(new TMP_Dropdown.OptionData("null"));
		}
		ModEditorPanel_Schema panel = ModEditorV2.instance.GetPanel(Schema);
		if (panel == null)
		{
			return;
		}
		if (Source.options[Source.value].text == "Game")
		{
			foreach (string gameKey in panel.GameKeys)
			{
				if (!gameKey.ToLower().Contains(KeyIDContains.text.ToLower()))
				{
					continue;
				}
				if (NameContains.text.IsNullOrEmpty())
				{
					MainDropDown.options.Add(new TMP_Dropdown.OptionData(gameKey));
					continue;
				}
				JToken jToken = ModEditorInfo.GameData.gdataGet(gameKey, FieldNameString);
				if (jToken != null)
				{
					panel.GetTranslation(jToken, FieldNameString, gameKey);
					if (jToken?.Value<string>()?.ToLower().Contains(NameContains.text.ToLower()) ?? false)
					{
						MainDropDown.options.Add(new TMP_Dropdown.OptionData(gameKey));
					}
				}
			}
		}
		else
		{
			foreach (string key in panel.AddKeyAndPath.Keys)
			{
				if (!key.ToLower().Contains(KeyIDContains.text.ToLower()))
				{
					continue;
				}
				if (NameContains.text.IsNullOrEmpty())
				{
					MainDropDown.options.Add(new TMP_Dropdown.OptionData(key));
					continue;
				}
				JObject value = null;
				ModEditorV2.instance?.info?.gdata_Add.TryGetValue(panel.AddKeyAndPath[key], out value);
				if ((value?.gdataGet(key, FieldNameString))?.Value<string>()?.ToLower().Contains(NameContains.text.ToLower()) ?? false)
				{
					MainDropDown.options.Add(new TMP_Dropdown.OptionData(key));
				}
			}
		}
		MainDropDown.RefreshShownValue();
		MainDropDown.value = 0;
	}

	public void Init(string title, string schema, UnityAction<string> applydel, string fieldnamestring = "Name", bool empty_option = false, bool null_option = false, bool onlygame = false, bool CantName = false)
	{
		Title.text = title;
		Schema = schema;
		ApplyDel = applydel;
		FieldNameString = fieldnamestring;
		ContainsEmpty = empty_option;
		ContainsNull = null_option;
		base.gameObject.SetActive(value: true);
		NameContains.enabled = !CantName;
		OnlyGame = onlygame;
		InitFilter();
	}

	public void Apply()
	{
		int value = MainDropDown.value;
		string arg = "";
		if (MainDropDown.options.Count > value)
		{
			arg = MainDropDown.options[value].text;
		}
		if (ApplyDel != null)
		{
			ApplyDel(arg);
		}
		ESC();
	}

	public void ESC()
	{
		base.gameObject.SetActive(value: false);
	}
}

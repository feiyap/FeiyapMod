using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using Newtonsoft.Json.Linq;

namespace ChronoArkMod.ModEditor;

public class RandomEventPanel : ModEditorPanel_Schema
{
	public override string PanelTitle => "Random Event";

	public override bool interactable => base.info != null;

	public override string Schema => GDESchemaKeys.RandomEvent;

	public override IEnumerable<string> KeyInfo(string Key)
	{
		yield return Get("Name", includeGame: false, Key)?.Value<string>();
		yield return Get("Desc", includeGame: false, Key)?.Value<string>();
		yield return Get("Desc_2Stage", includeGame: false, Key)?.Value<string>();
		yield return Get("Desc_3Stage", includeGame: false, Key)?.Value<string>();
		yield return "Button";
		foreach (JToken item in (Get("UseButton", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item is JValue)
			{
				string text = (item as JValue).Value<string>();
				if (!text.IsNullOrEmpty())
				{
					yield return text;
				}
			}
		}
		yield return "ButtonToolTip";
		foreach (JToken item2 in (Get("UseButtonTooltip", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
		{
			if (item2 is JValue)
			{
				string text2 = (item2 as JValue).Value<string>();
				if (!text2.IsNullOrEmpty())
				{
					yield return text2;
				}
			}
		}
	}
}

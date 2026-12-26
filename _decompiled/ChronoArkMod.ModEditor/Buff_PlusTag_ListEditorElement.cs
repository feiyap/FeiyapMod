using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class Buff_PlusTag_ListEditorElement : ListEditorElement<Buff_PlusTag>
{
	public TMP_InputField BuffKeyInputfield;

	public TMP_InputField TagPlusInputfield;

	public TextMeshProUGUI DebuffTagLabel;

	public TextMeshProUGUI TotalDebuffTagLabel;

	public TextMeshProUGUI TotalTagPlus;

	public GameObject DebuffRegion;

	public void Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Buff", GDESchemaKeys.Buff, ChangeBuffKey);
	}

	public override void RefreshUI()
	{
		BuffKeyInputfield.text = Value.BuffKey;
		TagPlusInputfield.text = Value.TagPlus.ToString();
		DebuffTagLabel.text = "Additional ";
		TotalDebuffTagLabel.text = "Total            ";
		TotalTagPlus.text = (Value.TagPlus + Value.OriginalTagPer).ToString();
		DebuffRegion.SetActive(value: true);
		string text = "";
		switch (Value.DebuffTag)
		{
		case "Debuff":
			text = ScriptLocalization.System_StatDesc.Hit_DEBUFF.Replace(" {0}", "");
			break;
		case "CrowdControl":
			text = ScriptLocalization.System_StatDesc.Hit_CC.Replace(" {0}", "");
			break;
		case "DOT":
			text = ScriptLocalization.System_StatDesc.Hit_DOT.Replace(" {0}", "");
			break;
		default:
			DebuffRegion.SetActive(value: false);
			break;
		}
		DebuffTagLabel.text += text;
		TotalDebuffTagLabel.text += text;
	}

	public void ChangeBuffKey(string NewBuff)
	{
		Buff_PlusTag buff_PlusTag = GetBuff_PlusTag(NewBuff);
		if (buff_PlusTag.BuffKey != Value.BuffKey || buff_PlusTag.DebuffTag != Value.DebuffTag || buff_PlusTag.OriginalTagPer != Value.OriginalTagPer)
		{
			Set(buff_PlusTag);
		}
	}

	public void ChangePlusTag(string New)
	{
		if (int.TryParse(New, out var result))
		{
			Value.TagPlus = result;
			Set(Value);
		}
	}

	public static Buff_PlusTag GetBuff_PlusTag(string Buff)
	{
		Buff_PlusTag result = new Buff_PlusTag
		{
			BuffKey = Buff,
			DebuffTag = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Buff).Get("BuffTag", includeGame: true, Buff) as JValue)?.Value<string>()
		};
		if (result.DebuffTag == "null" || result.DebuffTag.IsNullOrEmpty())
		{
			result.TagPlus = 0;
		}
		result.OriginalTagPer = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Buff).Get("TagPer", includeGame: true, Buff) as JValue)?.Value<int>() ?? 0;
		return result;
	}
}

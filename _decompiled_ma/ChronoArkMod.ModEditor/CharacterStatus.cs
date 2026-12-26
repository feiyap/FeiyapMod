using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class CharacterStatus : ModEditorSubPanel_Schema
{
	private List<CharacterStatusChange> changes = new List<CharacterStatusChange>();

	public Transform StatusChangeAlign;

	public GameObject StatusChangePrefab;

	public override string SubPanelTitle => ScriptLocalization.UI_CharInfo.Stat;

	public override bool interactable
	{
		get
		{
			if (!base.NowKeyID.IsNullOrEmpty())
			{
				return base.info != null;
			}
			return false;
		}
	}

	private static Dictionary<string, string> Field_Text => new Dictionary<string, string>
	{
		["MAXHP"] = "HP",
		["ATK"] = ScriptLocalization.UI_Collections_CharacterInfo.ATK,
		["CRI"] = ScriptLocalization.UI_Collections_CharacterInfo.CRI,
		["DODGE"] = ScriptLocalization.UI_Collections_CharacterInfo.DOD,
		["DEF"] = ScriptLocalization.UI_Collections_CharacterInfo.DEF,
		["REG"] = ScriptLocalization.UI_Collections_CharacterInfo.HEAL,
		["HIT"] = ScriptLocalization.UI_Collections_CharacterInfo.HIT,
		["RES_CC"] = ScriptLocalization.UI_Collections_CharacterInfo.CC + " " + ScriptLocalization.UI_Collections_CharacterInfo.Resist,
		["RES_DEBUFF"] = ScriptLocalization.UI_Collections_CharacterInfo.Debuff + " " + ScriptLocalization.UI_Collections_CharacterInfo.Resist,
		["RES_DOT"] = ScriptLocalization.UI_Collections_CharacterInfo.Dot + " " + ScriptLocalization.UI_Collections_CharacterInfo.Resist,
		["HIT_CC"] = ScriptLocalization.UI_Collections_CharacterInfo.CC + " " + ScriptLocalization.UI_Collections_CharacterInfo.HitPercent,
		["HIT_DEBUFF"] = ScriptLocalization.UI_Collections_CharacterInfo.Debuff + " " + ScriptLocalization.UI_Collections_CharacterInfo.HitPercent,
		["HIT_DOT"] = ScriptLocalization.UI_Collections_CharacterInfo.Dot + " " + ScriptLocalization.UI_Collections_CharacterInfo.HitPercent
	};

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		if (changes.Count == 0)
		{
			foreach (KeyValuePair<string, string> item in Field_Text)
			{
				CharacterStatusChange component = Object.Instantiate(StatusChangePrefab, StatusChangeAlign).GetComponent<CharacterStatusChange>();
				component.Main = this;
				component.Field = item.Key;
				component.Label.text = string.Format(item.Value, "");
				changes.Add(component);
			}
		}
		foreach (CharacterStatusChange change in changes)
		{
			change.UpdateInfo();
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}
}

using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;

namespace ChronoArkMod.ModEditor;

public class ItemItem_Potions : ItemSubPanel
{
	public TMP_InputField BattleUseInputfield;

	public override void UpdateItemInfo()
	{
		string text = (base.SchemaPanel.Get("BattleUse", includeGame: true) as JValue)?.Value<string>();
		BattleUseInputfield.text = text;
	}

	public void BattleUse_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Use in Battle(Skill)", GDESchemaKeys.Skill, delegate(string s)
		{
			BattleUseInputfield.text = s;
			BattleUseChange(s);
		}, "Name", empty_option: true);
	}

	public void BattleUseChange(string NewBattleUse)
	{
		base.SchemaPanel.ChangeField("BattleUse", NewBattleUse);
	}

	public void BattleUseDelete()
	{
		base.SchemaPanel.DeleteField("BattleUse");
	}
}

using System.Collections.Generic;
using GameDataEditor;
using Newtonsoft.Json.Linq;

namespace ChronoArkMod.ModEditor;

public class SkillPanel : ModEditorPanel_Schema
{
	public override string PanelTitle => "Skill";

	public override bool interactable => base.info != null;

	public override string Schema => GDESchemaKeys.Skill;

	public override IEnumerable<string> KeyInfo(string Key)
	{
		yield return Get("Name", includeGame: false, Key)?.Value<string>();
		yield return Get("Description", includeGame: false, Key)?.Value<string>();
	}
}

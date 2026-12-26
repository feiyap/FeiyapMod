using System.Collections.Generic;
using GameDataEditor;
using Newtonsoft.Json.Linq;

namespace ChronoArkMod.ModEditor;

public class SkillExtendedPanel : ModEditorPanel_Schema
{
	public override string PanelTitle => "Skill Extended";

	public override bool interactable => base.info != null;

	public override string Schema => GDESchemaKeys.SkillExtended;

	public override IEnumerable<string> KeyInfo(string Key)
	{
		yield return Get("Name", includeGame: false, Key)?.Value<string>();
		yield return Get("Des", includeGame: false, Key)?.Value<string>();
		yield return Get("EnforceString", includeGame: false, Key)?.Value<string>();
	}
}

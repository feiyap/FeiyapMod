using System.Collections.Generic;
using GameDataEditor;
using Newtonsoft.Json.Linq;

namespace ChronoArkMod.ModEditor;

public class CharacterPanel : ModEditorPanel_Schema
{
	public override string PanelTitle => "Character";

	public override bool interactable => base.info != null;

	public override string Schema => GDESchemaKeys.Character;

	public override IEnumerable<string> KeyInfo(string Key)
	{
		yield return Get("name", includeGame: false, Key)?.Value<string>();
		yield return "Passive:";
		yield return Get("PassiveDes", includeGame: false, Key)?.Value<string>();
	}
}

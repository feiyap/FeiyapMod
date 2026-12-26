using System.Collections.Generic;
using GameDataEditor;
using Newtonsoft.Json.Linq;

namespace ChronoArkMod.ModEditor;

public class EnemyPanel : ModEditorPanel_Schema
{
	public override string PanelTitle => "Enemy";

	public override bool interactable => base.info != null;

	public override string Schema => GDESchemaKeys.Enemy;

	public override IEnumerable<string> KeyInfo(string Key)
	{
		yield return Get("name", includeGame: false, Key)?.Value<string>();
	}
}

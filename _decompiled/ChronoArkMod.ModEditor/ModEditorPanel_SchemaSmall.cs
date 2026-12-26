using Newtonsoft.Json.Linq;

namespace ChronoArkMod.ModEditor;

public abstract class ModEditorPanel_SchemaSmall : ModEditorPanel_Schema
{
	public override bool interactable => base.info != null;

	public override bool NoButton => true;

	public override void Refresh()
	{
	}

	public void QuickLoad(string Key)
	{
		string text = ModEditorUtil.ValidFileName(Key);
		text += ".json";
		if (base.GameKeys.Contains(Key))
		{
			if (!base.ReplaceKeyAndPath.ContainsKey(Key))
			{
				if (!base.info.gdata_Replace.ContainsKey(text))
				{
					base.info.gdata_Replace[text] = new JObject();
				}
				base.info.gdata_Replace[text].gdataSet(Key, "_gdeSchema", Schema);
			}
		}
		else if (!base.AddKeyAndPath.ContainsKey(Key))
		{
			if (!base.info.gdata_Add.ContainsKey(text))
			{
				base.info.gdata_Add[text] = new JObject();
				if (base.info.KeyIDWithModID)
				{
					Key = base.info.ModID + "_" + Key;
				}
			}
			base.info.gdata_Add[text].gdataSet(Key, "_gdeSchema", Schema);
		}
		base.NowKeyID = Key;
	}

	public void QuickDelete()
	{
		if (base.AddKeyAndPath.ContainsKey(base.NowKeyID))
		{
			base.info.gdata_Add.TryGetValue(base.AddKeyAndPath[base.NowKeyID], out var value);
			value.Remove(base.NowKeyID);
		}
		if (base.ReplaceKeyAndPath.ContainsKey(base.NowKeyID))
		{
			base.info.gdata_Replace.TryGetValue(base.ReplaceKeyAndPath[base.NowKeyID], out var value2);
			value2.Remove(base.NowKeyID);
		}
		base.NowKeyID = "";
	}
}

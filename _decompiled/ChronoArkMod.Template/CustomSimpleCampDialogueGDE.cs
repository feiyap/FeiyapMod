using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomSimpleCampDialogueGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _CharA = "null";

	private string _CharB = "null";

	private List<string> _Dialogues = new List<string>();

	public string CharA
	{
		get
		{
			gdata["CharA"] = _CharA;
			return _CharA;
		}
		set
		{
			_CharA = value;
			gdata["CharA"] = value;
		}
	}

	public string CharB
	{
		get
		{
			gdata["CharB"] = _CharB;
			return _CharB;
		}
		set
		{
			_CharB = value;
			gdata["CharB"] = value;
		}
	}

	public List<string> Dialogues
	{
		get
		{
			gdata["Dialogues"] = _Dialogues;
			return _Dialogues;
		}
		set
		{
			_Dialogues = value;
			gdata["Dialogues"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "SimpleCampDialogue";
	}
}

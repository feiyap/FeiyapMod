namespace ChronoArkMod.ModEditor;

public class CampDialogueTexts
{
	public bool isCharA;

	public string Text = "";

	public override string ToString()
	{
		return (isCharA ? "[A]" : "[B]") + Text;
	}
}

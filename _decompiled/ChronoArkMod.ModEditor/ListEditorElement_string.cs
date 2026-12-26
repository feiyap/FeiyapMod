using TMPro;

namespace ChronoArkMod.ModEditor;

public class ListEditorElement_string : ListEditorElement<string>
{
	public TextMeshProUGUI @string;

	public override void RefreshUI()
	{
		@string.text = Value;
	}
}

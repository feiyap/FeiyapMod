using TMPro;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class CharacterCampDialogueListEditorElement : ListEditorElement<CampDialogueTexts>
{
	public TMP_InputField Text;

	public Toggle CharA;

	public Toggle CharB;

	public override void RefreshUI()
	{
		CharA.SetNoCallback(Value.isCharA);
		CharB.SetNoCallback(!Value.isCharA);
		Text.text = Value.Text;
	}

	public void ChangeCharA(bool New)
	{
		Value.isCharA = New;
		Set(Value);
	}

	public void ChangeCharB(bool New)
	{
		Value.isCharA = !New;
		Set(Value);
	}

	public void ChangeText(string New)
	{
		Value.Text = New;
		Set(Value);
	}
}

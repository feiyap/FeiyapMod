namespace ChronoArkMod.ModEditor;

public class MiscPanel : ModEditorPanel
{
	public override string PanelTitle => "Misc";

	public override bool interactable => ModEditorV2.instance?.info != null;
}

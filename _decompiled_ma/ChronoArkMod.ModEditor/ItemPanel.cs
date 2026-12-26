namespace ChronoArkMod.ModEditor;

public class ItemPanel : ModEditorPanel
{
	public override string PanelTitle => "Item";

	public override bool interactable => ModEditorV2.instance?.info != null;
}

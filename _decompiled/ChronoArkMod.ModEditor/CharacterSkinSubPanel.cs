namespace ChronoArkMod.ModEditor;

public class CharacterSkinSubPanel : ModEditorSubPanel
{
	public CharacterSkinSmallPanel_Main SchemaPanel => GetComponent<CharacterSkinSmallPanel_Main>();

	public override string SubPanelTitle => SchemaPanel.PanelTitle;

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		base.UpdateInfo();
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}
}

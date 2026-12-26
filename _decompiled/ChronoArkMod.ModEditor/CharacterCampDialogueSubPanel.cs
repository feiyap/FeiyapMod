namespace ChronoArkMod.ModEditor;

public class CharacterCampDialogueSubPanel : ModEditorSubPanel
{
	public CharacterCampDialogueSmallPanel_Main SchemaPanel => GetComponent<CharacterCampDialogueSmallPanel_Main>();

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

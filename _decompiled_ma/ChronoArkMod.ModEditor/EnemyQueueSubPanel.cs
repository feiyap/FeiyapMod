namespace ChronoArkMod.ModEditor;

public class EnemyQueueSubPanel : ModEditorSubPanel
{
	public EnemyQueueSmallPanel_Main SchemaPanel => GetComponent<EnemyQueueSmallPanel_Main>();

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

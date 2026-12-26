namespace ChronoArkMod.ModEditor;

public class BasicInfoPreset : ModEditorSubPanel
{
	public BattlePresetSmallPanel SchemaPanel;

	public EnemyQueueSmallPanel EnemyQueueSmallPanel;

	public override string SubPanelTitle => "Battle Preset";

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (interactable)
		{
			SchemaPanel.UpdateInfo();
			EnemyQueueSmallPanel.UpdateInfo();
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		SchemaPanel.ClearInfo();
		EnemyQueueSmallPanel.ClearInfo();
	}
}

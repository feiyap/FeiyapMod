namespace ChronoArkMod.ModEditor;

public abstract class ItemSubPanel : ModEditorSubPanel
{
	public ItemSmallPanel SchemaPanel => GetComponent<ItemSmallPanel>();

	public override string SubPanelTitle => SchemaPanel.PanelTitle;

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		SchemaPanel.UpdateInfo();
		if (interactable && !SchemaPanel.NowKeyID.IsNullOrEmpty())
		{
			UpdateItemInfo();
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		SchemaPanel.ClearInfo();
	}

	public abstract void UpdateItemInfo();
}

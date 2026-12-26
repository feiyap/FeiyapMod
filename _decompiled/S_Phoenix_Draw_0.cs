using GameDataEditor;

public class S_Phoenix_Draw_0 : Skill_Extended
{
	public override bool ButtonSelectTerms()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Bread) == 0)
		{
			return false;
		}
		return base.ButtonSelectTerms();
	}
}

using GameDataEditor;

namespace Scrolls;

public class Scroll_Item : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		base.ScrollUse();
		InventoryManager.Reward(GDEItemKeys.Reward_R_SmallReward);
		return true;
	}
}

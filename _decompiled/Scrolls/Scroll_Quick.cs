namespace Scrolls;

public class Scroll_Quick : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		if (StageSystem.instance.gameObject.activeInHierarchy && (bool)StageSystem.instance)
		{
			PlayData.BattleLucy.BuffAdd("Scroll_Quick_Buff", PlayData.BattleLucy);
		}
		return base.ScrollUse();
	}
}

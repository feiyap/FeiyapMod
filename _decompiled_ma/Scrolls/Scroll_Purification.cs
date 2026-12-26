namespace Scrolls;

public class Scroll_Purification : Scroll_Uncurse
{
	public override bool ScrollUse()
	{
		base.ScrollUse();
		if (StageSystem.instance.gameObject.activeInHierarchy && StageSystem.instance != null && StageSystem.instance.Map != null)
		{
			StageSystem.instance.Purfication();
		}
		return true;
	}
}

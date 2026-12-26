namespace Scrolls;

public class Scroll_Dark : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		if (StageSystem.instance.gameObject.activeInHierarchy && StageSystem.instance != null && StageSystem.instance.Map != null)
		{
			StageSystem.instance.FogOn();
		}
		return base.ScrollUse();
	}
}

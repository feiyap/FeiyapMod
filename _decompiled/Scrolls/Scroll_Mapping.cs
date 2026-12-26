namespace Scrolls;

public class Scroll_Mapping : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		if (StageSystem.instance.gameObject.activeInHierarchy && StageSystem.instance != null && StageSystem.instance.Map != null)
		{
			StageSystem.instance.Fogout(fasttrip: false);
		}
		return base.ScrollUse();
	}
}

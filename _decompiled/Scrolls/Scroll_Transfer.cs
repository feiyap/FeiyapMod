namespace Scrolls;

public class Scroll_Transfer : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		base.ScrollUse();
		PlayData.TSavedata.StageArkPartOn = true;
		return true;
	}
}

public class P_Leryn : Passive_Char
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlayData.TSavedata.LerynPassive = true;
	}
}

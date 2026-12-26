public class Buff_Reaper_1_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -2 * base.StackNum;
		PlusStat.crihit = 5 * base.StackNum;
	}
}

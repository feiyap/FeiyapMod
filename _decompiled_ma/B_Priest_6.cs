public class B_Priest_6 : Buff
{
	public override void Init()
	{
		base.Init();
		BarrierHP += (int)Misc.PerToNum(base.Usestate_L.GetStat.reg, 100f);
	}
}

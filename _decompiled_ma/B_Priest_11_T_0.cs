public class B_Priest_11_T_0 : Buff
{
	public override void Init()
	{
		base.Init();
		BarrierHP += (int)Misc.PerToNum(base.Usestate_L.GetStat.reg, 50f);
	}
}

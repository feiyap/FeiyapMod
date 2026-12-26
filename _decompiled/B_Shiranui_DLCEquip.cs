public class B_Shiranui_DLCEquip : Buff
{
	public override void Init()
	{
		base.Init();
		BarrierHP += BChar.GetStat.maxhp / 2;
	}
}

public class B_Pierrot_Bat_1_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = -10f;
		PlusStat.RES_DEBUFF = -10f;
	}
}

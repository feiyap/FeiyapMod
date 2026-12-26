public class B_Potion_Target_2 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.IgnoreTaunt_EnemySelf = true;
	}
}

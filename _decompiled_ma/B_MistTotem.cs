public class B_MistTotem : Buff
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.Strength = true;
	}
}

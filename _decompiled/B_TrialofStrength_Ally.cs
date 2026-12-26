public class B_TrialofStrength_Ally : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.CantOverHealing = true;
	}
}

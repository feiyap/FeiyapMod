namespace Curse;

public class Curse_healing_refusal : EquipCurse
{
	public override void Init()
	{
		base.Init();
		PlusStat.HEALTaken = -50f;
	}
}

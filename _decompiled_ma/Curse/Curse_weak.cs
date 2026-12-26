namespace Curse;

public class Curse_weak : EquipCurse
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = -1f;
		PlusStat.reg = -1f;
	}
}

namespace Curse;

public class Curse_misfortune : EquipCurse
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -300f;
		PlusStat.cri = -300f;
	}
}

namespace Curse;

public class Curse_cantresist : EquipCurse
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = -300f;
		PlusStat.RES_DOT = -300f;
		PlusStat.RES_DEBUFF = -300f;
	}
}

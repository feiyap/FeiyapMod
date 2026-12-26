public class B_ImmunePotion : Buff
{
	public override void Init()
	{
		PlusStat.RES_CC = 20f;
		PlusStat.RES_DEBUFF = 20f;
		PlusStat.RES_DOT = 20f;
	}
}

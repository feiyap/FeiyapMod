public class B_Mummy_1_S : Buff
{
	public int PlusHP;

	public void Mummyinit(BattleChar Target)
	{
		int num = Target.GetStat.maxhp / 2;
		PlusHP += num;
		PlusStat.maxhp = PlusHP;
		BChar.Heal(BChar, num, Cri: false);
	}
}

public class B_Story_WitchBoss_Summon : Buff, IP_HPChange
{
	public void HPChange(BattleChar Char, bool Healed)
	{
		if (BChar.HP <= 0)
		{
			BChar.HP = 1;
		}
	}
}

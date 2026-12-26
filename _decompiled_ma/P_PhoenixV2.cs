public class P_PhoenixV2 : Passive_Char
{
	public void Eat()
	{
		MyChar.Incapacitated = false;
		MyChar.HealHP();
	}
}

public class B_KitchenMaid_P : Buff, IP_Hit
{
	public BattleChar TagetChar;

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a == SP.UseStatus) != null && Dmg >= 1)
		{
			TagetChar = BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a == SP.UseStatus);
		}
	}
}

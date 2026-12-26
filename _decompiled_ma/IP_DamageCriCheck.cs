public interface IP_DamageCriCheck
{
	void DamageCriCheck(BattleChar Hit, BattleChar User, int Dmg, ref bool Cri, bool Pain, bool NOEFFECT = false);
}

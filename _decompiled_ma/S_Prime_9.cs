public class S_Prime_9 : Skill_Extended, IP_Healed
{
	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		SkillBasePlus.Target_BaseDMG += HealNum;
	}
}

using GameDataEditor;

public class S_LBoss_Summons_0_0 : Skill_Extended, IP_DamageChange
{
	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		int num = Damage;
		if (Target.BuffFind(GDEItemKeys.Buff_B_LBossFirst_2_T))
		{
			num *= 2;
		}
		return num;
	}
}

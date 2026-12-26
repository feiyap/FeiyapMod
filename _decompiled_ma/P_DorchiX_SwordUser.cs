using GameDataEditor;

public class P_DorchiX_SwordUser : Buff, IP_DamageChange
{
	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (Target.Info.KeyData == GDEItemKeys.Enemy_S1_BossDorchiX_Sword && (SkillD.IgnoreTaunt || SkillD.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
		{
			return Damage * 2;
		}
		return Damage;
	}
}

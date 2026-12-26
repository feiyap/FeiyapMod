using GameDataEditor;

public class P_S2_MainBoss_1_Right : P_S2_MainBoss_1, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		hit.BuffAdd(GDEItemKeys.Buff_B_S2_Mainboss_1_RightDebuf, BChar);
	}
}

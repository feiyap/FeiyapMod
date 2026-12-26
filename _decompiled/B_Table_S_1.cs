using GameDataEditor;

public class B_Table_S_1 : Buff, IP_Awake, IP_Hit
{
	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally && !SP.SkillData.PlusHit)
		{
			Skill skill = BChar.Skills[1].CloneSkill();
			skill.PlusHit = true;
			BChar.ParticleOut(skill, SP.UseStatus);
		}
	}

	public void Awake()
	{
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Table_S_0))
		{
			BChar.BuffReturn(GDEItemKeys.Buff_B_Table_S_0).SelfDestroy();
		}
	}
}

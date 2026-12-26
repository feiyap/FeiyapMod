using GameDataEditor;

public class B_Table_S_0 : Buff, IP_Awake, IP_Hit
{
	public void Awake()
	{
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Table_S_1))
		{
			BChar.BuffReturn(GDEItemKeys.Buff_B_Table_S_1).SelfDestroy();
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (!SP.SkillData.PlusHit)
		{
			Skill skill = BChar.Skills[0].CloneSkill();
			skill.PlusHit = true;
			BChar.ParticleOut(skill, SP.UseStatus);
		}
	}
}

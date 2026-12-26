using GameDataEditor;

public class B_Blade_0 : Buff, IP_Hit
{
	public override void Init()
	{
		base.Init();
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (!SP.UseStatus.IsLucy && !SP.UseStatus.Dummy)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Blade_1, BChar, BChar.MyTeam).CloneSkill();
			skill.MySkill.Effect_Target.DMG_Base = Dmg;
			BChar.ParticleOut(skill, SP.UseStatus);
		}
		else if (SP.UseStatus.IsLucyC)
		{
			Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Blade_1, BChar, BChar.MyTeam).CloneSkill();
			skill2.MySkill.Effect_Target.DMG_Base = Dmg;
			BChar.ParticleOut(skill2, SP.UseStatus);
		}
		BChar.BuffRemove(GDEItemKeys.Buff_B_Blade_0, ForceRemove: true);
	}
}

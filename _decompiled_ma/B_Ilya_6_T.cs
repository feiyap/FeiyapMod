using GameDataEditor;

public class B_Ilya_6_T : Buff, IP_Hit, IP_Dodge
{
	public override void Init()
	{
		base.Init();
		PlusStat.Strength = true;
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Ilya_6_0, base.Usestate_F, BChar.MyTeam);
			skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, UseButton: false, Debuff: false, Quick: true));
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1 && !SP.UseStatus.Info.Ally)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Ilya_6_0, base.Usestate_F, BChar.MyTeam);
			skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, UseButton: false, Debuff: false, Quick: true));
		}
	}
}

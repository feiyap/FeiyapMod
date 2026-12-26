using GameDataEditor;

public class B_MissChain_S_7 : Buff, IP_Hit, IP_Dodge
{
	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_MissChain_7_0, BChar, BChar.MyTeam);
			skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, UseButton: false, Debuff: false, Quick: true));
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1 && !SP.UseStatus.Info.Ally)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_MissChain_7_0, BChar, BChar.MyTeam);
			skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, UseButton: false, Debuff: false, Quick: true));
		}
	}
}

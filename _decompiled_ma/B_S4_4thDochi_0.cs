public class B_S4_4thDochi_0 : Buff, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (hit.Info.Ally)
		{
			BattleSystem.instance.AllyTeam.Draw(DrawInput);
		}
	}

	public void DrawInput(Skill skill)
	{
		skill.Except();
	}
}

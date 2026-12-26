public class Extended_ForbiddenLibram : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		PlusSkillPerStat.Heal = 0;
		NoClone = true;
	}

	public override void BeforeHeal(BattleChar hit, SkillParticle SP, float Heal, bool Cri)
	{
		base.BeforeHeal(hit, SP, Heal, Cri);
		int target_BaseHeal = (int)((double)RandomManager.RandomInt(BChar.GetRandomClass().Main, -4, 5) * 0.25 * (double)Heal);
		SkillBasePlus.Target_BaseHeal = target_BaseHeal;
	}
}

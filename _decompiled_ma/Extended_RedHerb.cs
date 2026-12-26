public class Extended_RedHerb : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		for (int i = 0; i < hit.Buffs.Count; i++)
		{
			if (hit.Buffs[i].BuffData.Debuff && !hit.Buffs[i].CantDisable)
			{
				hit.Buffs[i].SelfDestroy();
			}
		}
	}
}

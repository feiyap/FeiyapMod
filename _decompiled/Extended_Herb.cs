using GameDataEditor;

public class Extended_Herb : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		for (int i = 0; i < hit.Buffs.Count; i++)
		{
			if (hit.Buffs[i].BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT && !hit.Buffs[i].CantDisable)
			{
				hit.Buffs[i].SelfDestroy();
			}
		}
	}
}

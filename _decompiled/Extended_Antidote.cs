using GameDataEditor;

public class Extended_Antidote : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		for (int i = 0; i < hit.Buffs.Count; i++)
		{
			if (!hit.Buffs[i].CantDisable && (hit.Buffs[i].BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT || hit.Buffs[i].BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff || hit.Buffs[i].BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl))
			{
				hit.Buffs[i].SelfDestroy();
			}
		}
	}
}

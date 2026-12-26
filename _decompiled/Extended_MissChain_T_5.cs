using System.Collections.Generic;
using GameDataEditor;

public class Extended_MissChain_T_5 : MissChainPBase
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		for (int i = 0; i < hit.Buffs.Count; i++)
		{
			if (hit.Buffs[i].BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				hit.Buffs[i].SelfDestroy();
			}
		}
	}

	public override void SkillTargetSingle(List<Skill> Targets)
	{
	}
}

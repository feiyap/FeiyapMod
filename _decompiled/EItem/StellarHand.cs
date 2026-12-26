using GameDataEditor;

namespace EItem;

public class StellarHand : EquipBase, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (SP.SkillData.FreeUse)
		{
			if (SP.SkillData.AP >= 1 && DMG >= 1 && !hit.Info.Ally)
			{
				hit.BuffAdd(GDEItemKeys.Buff_B_StellarHand, BChar);
			}
		}
		else if (SP.SkillData.UsedApNum >= 1 && DMG >= 1 && !hit.Info.Ally)
		{
			hit.BuffAdd(GDEItemKeys.Buff_B_StellarHand, BChar);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
		PlusPerStat.Heal = 10;
		PlusStat.cri = -5f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = -25f;
		PlusStat.hit = 3f;
	}
}

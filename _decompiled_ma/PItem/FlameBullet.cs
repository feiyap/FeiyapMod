using GameDataEditor;

namespace PItem;

public class FlameBullet : PassiveItemBase, IP_SkillUse_Target
{
	public override void Init()
	{
		base.Init();
		base.Stack = 0;
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (!hit.Info.Ally && (SP.SkillData.PlusHit || SP.SkillData.ExtendedFind("Lian_Ex_Counter") != null))
		{
			base.Stack++;
			if (base.Stack >= 2)
			{
				base.Stack = 0;
				hit.BuffAdd(GDEItemKeys.Buff_B_FlameBullet, BattleSystem.instance.DummyChar);
				ShinyEffect();
			}
		}
	}
}

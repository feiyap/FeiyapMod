using GameDataEditor;

public class SkillEn_MissChain_1 : Skill_Extended
{
	public BattleChar MissChain;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_MissChain_Ex_P).Particle_Path;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP <= 2 && MainSkill.IsDamage)
		{
			return true;
		}
		return false;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MissChain == null)
		{
			foreach (BattleAlly ally in BattleSystem.instance.AllyList)
			{
				if (ally.Info.KeyData == GDEItemKeys.Character_MissChain)
				{
					MissChain = ally;
					break;
				}
			}
		}
		if (MissChain != null && !MissChain.IsDead && MissChain.BuffFind(GDEItemKeys.Buff_B_MissChain_P))
		{
			SkillParticleOn();
			PlusSkillPerFinal.Damage = 25;
		}
		else
		{
			SkillParticleOff();
			PlusSkillPerFinal.Damage = 0;
		}
	}
}

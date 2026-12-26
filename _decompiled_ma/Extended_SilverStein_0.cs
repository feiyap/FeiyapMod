using System.Collections.Generic;
using GameDataEditor;

public class Extended_SilverStein_0 : Skill_Extended, IP_TurnEnd, IP_ForceEnemyTargetSelect
{
	private bool flag;

	public bool ForceEnemyTargetSelect(Skill skill, BattleEnemy Target)
	{
		return BattleSystem.TargetNoTauntSelect(Target);
	}

	public override void Init()
	{
		base.Init();
		flag = false;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].GetStat.maxhp <= Targets[0].HP)
		{
			PlusSkillStat.cri = 100f;
		}
	}

	public void TurnEnd()
	{
		SkillParticleOn();
		PlusSkillStat.cri = 100f;
	}
}

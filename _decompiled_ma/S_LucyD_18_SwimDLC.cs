using System.Collections.Generic;
using GameDataEditor;

public class S_LucyD_18_SwimDLC : Skill_Extended
{
	private bool flag;

	private int num;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData("Ex_LucyD_18_SwimDLC").Particle_Path;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		num = 99;
		FixedUpdate();
		if (flag)
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
		BattleSystem.instance.AllyTeam.Draw(2);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		num++;
		if (num >= 12)
		{
			num = 0;
			if (MySkill.GetIsSkillinHand && BattleSystem.instance.AllyTeam.Skills.FindAll((Skill s) => s != MySkill).Count >= 5)
			{
				flag = true;
				SkillParticleOn();
			}
			else
			{
				flag = false;
				SkillParticleOff();
			}
		}
	}
}

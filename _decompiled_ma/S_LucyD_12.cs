using System.Collections.Generic;
using GameDataEditor;

public class S_LucyD_12 : Skill_Extended, IP_SkillUseHand_Team
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		APChange = 0;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill != MySkill)
		{
			flag = false;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (flag)
		{
			BattleSystem.instance.AllyTeam.Draw(3);
		}
		else
		{
			BattleSystem.instance.AllyTeam.Draw(2);
		}
	}

	public override void HandInit()
	{
		base.HandInit();
		flag = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!MySkill.GetIsSkillinHand)
		{
			APChange = 0;
		}
		else if (flag)
		{
			SkillParticleOn();
			APChange = 0;
		}
		else
		{
			SkillParticleOff();
			APChange = 1;
		}
	}
}

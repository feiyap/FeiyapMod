using System.Collections.Generic;
using GameDataEditor;

public class S_LucySwimDLC_0 : Skill_Extended
{
	private int num;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		AddressableLoadManager.Instantiate(SkillD.MySkill.Particle_Path, AddressableLoadManager.ManageType.Character);
		if (BattleSystem.instance.AllyTeam.AP == 0)
		{
			BattleSystem.instance.AllyTeam.AP += 2;
		}
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			aliveChar.Overload = 0;
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		num++;
		if (num >= 12)
		{
			num = 0;
			if (BattleSystem.instance.AllyTeam.AP == 0)
			{
				SkillParticleOn();
			}
			else
			{
				SkillParticleOff();
			}
		}
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData("Ex_LucyD_18_SwimDLC").Particle_Path;
	}
}

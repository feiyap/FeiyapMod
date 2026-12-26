using System.Collections.Generic;
using GameDataEditor;

public class S_LucySwimDLC_0_Plus : Skill_Extended
{
	private int num;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		AddressableLoadManager.Instantiate(SkillD.MySkill.Particle_Path, AddressableLoadManager.ManageType.Character);
		BattleSystem.instance.AllyTeam.AP += 2;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			aliveChar.Overload = 0;
		}
		List<Skill> list = new List<Skill>();
		list.AddRange(MySkill.Master.MyTeam.Skills);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == SkillD)
			{
				list.RemoveAt(i);
				break;
			}
		}
		if (list.Count <= 4)
		{
			MySkill.Master.MyTeam.Draw(2);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		num++;
		if (num >= 12)
		{
			num = 0;
			if (BattleSystem.instance.AllyTeam.Skills.FindAll((Skill s) => s != MySkill).Count <= 4)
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

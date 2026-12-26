using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

public class Extended_Hein_0 : Skill_Extended
{
	public override bool TargetHit(BattleChar Target)
	{
		if (Target.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false).Count != 0)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
		list.Remove(Targets[0]);
		if (list.Count >= 1)
		{
			list = list.OrderBy((BattleChar x) => x.HP).ToList();
			Targets.Add(list[0]);
		}
		Off();
		if (Targets.Count == 1)
		{
			On();
		}
	}

	public override void FixedUpdate()
	{
		if (BChar.BattleInfo.EnemyList.Count == 1)
		{
			SkillParticleOn();
			On();
		}
		else
		{
			SkillParticleOff();
			Off();
		}
	}

	public void On()
	{
		SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 0.5f);
	}

	public void Off()
	{
		SkillBasePlus.Target_BaseDMG = 0;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.5f)).ToString());
	}
}

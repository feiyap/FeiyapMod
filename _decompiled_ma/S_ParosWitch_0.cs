using System.Collections.Generic;
using GameDataEditor;

public class S_ParosWitch_0 : Skill_Extended, IP_TargetAI
{
	private List<BattleChar> Targetse = new List<BattleChar>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets.Count == 0)
		{
			Targets.Clear();
		}
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
		BuffTag buffTag = new BuffTag();
		buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_ParosWitch_0_T);
		buffTag.User = BChar;
		TargetBuff.Add(buffTag);
		EnemyTargetAIOnly = true;
	}

	public override void FixedUpdate()
	{
		Targetse.Clear();
		foreach (BattleChar bc in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (BattleSystem.instance.AllyTeam.Skills.Find((Skill s) => s.Master == bc) != null)
			{
				Targetse.Add(bc);
			}
		}
		if (Targetse.Count <= 2 && Targetse.Count > 0)
		{
			SkillParticleOn();
			if (TargetBuff.Count == 0)
			{
				BuffTag buffTag = new BuffTag();
				buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_ParosWitch_0_T);
				buffTag.User = BChar;
				TargetBuff.Add(buffTag);
			}
		}
		else
		{
			SkillParticleOff();
			TargetBuff.Clear();
		}
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		foreach (BattleChar bc in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (BattleSystem.instance.AllyTeam.Skills.Find((Skill s) => s.Master == bc) != null)
			{
				list.Add(bc);
			}
		}
		return list;
	}
}

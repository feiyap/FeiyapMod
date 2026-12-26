using System.Collections.Generic;

public class B_Momori_7_T : B_Taunt, IP_Awake, IP_SkillUse_User
{
	public override void Init()
	{
		base.Init();
		PlusStat.Weak = true;
		PlusPerStat.Damage = 10;
	}

	public override void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].Info.Ally != BChar.Info.Ally)
		{
			Targets.Clear();
			Targets.Add(base.Usestate_L);
		}
		base.SkillUse(SkillD, Targets);
	}
}

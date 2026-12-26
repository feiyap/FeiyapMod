using System.Collections.Generic;

public class B_DarkCross : Buff, IP_SkillUse_User
{
	public override void Init()
	{
		base.Init();
		PlusStat.IgnoreTaunt = true;
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (!SkillD.FreeUse && !Targets[0].Info.Ally)
		{
			SelfDestroy();
		}
	}
}

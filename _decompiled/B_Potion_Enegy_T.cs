using System.Collections.Generic;

public class B_Potion_Enegy_T : Buff, IP_SkillUse_User
{
	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (!SkillD.FreeUse && !SkillD.PlusHit && !SkillD.BasicSkill)
		{
			BattleSystem.DelayInput(BattleSystem.instance.Wait(0.4f));
			if (Targets != null)
			{
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(SkillD, Targets[0], UseButton: false, Debuff: false, Quick: true));
			}
			else
			{
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(SkillD, null, UseButton: false, Debuff: false, Quick: true));
			}
			SelfDestroy();
		}
	}
}

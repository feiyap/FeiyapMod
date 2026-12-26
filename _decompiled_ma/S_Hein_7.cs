using System.Collections.Generic;

public class S_Hein_7 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].HP < Targets[0].Recovery)
		{
			int num = Targets[0].Recovery - Targets[0].HP;
			Targets[0].Heal(BChar, num, Cri: false);
			BChar.Damage(BChar, num / 2, Cri: false, Pain: true);
		}
	}
}

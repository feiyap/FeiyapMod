using System.Collections.Generic;
using System.Linq;

public class Extended_Hein_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(Targets[0].MyTeam.AliveChars);
		list = list.OrderBy((BattleChar x) => x.HP).ToList();
		Targets[0] = list[0];
		base.SkillUseSingle(SkillD, Targets);
	}
}

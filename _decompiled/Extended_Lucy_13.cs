using System.Collections.Generic;
using System.Linq;

public class Extended_Lucy_13 : Skill_Extended
{
	public List<Skill> TeamSkill = new List<Skill>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		TeamSkill.Clear();
		TeamSkill.AddRange(BattleSystem.instance.BattleLogs.getHandSkills((BattleLog log) => log.WhoUse.Info.Ally && !log.WhoUse.IsLucyNoC && log.isUsedinHand, (Skill skill) => !skill.FreeUse && !skill.Master.NullCheck(), BattleSystem.instance.TurnNum - 1));
		if (!TeamSkill.Any())
		{
			return;
		}
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(TeamSkill[0].Master, TeamSkill[0], Debuff: false, Quick: false, UseButton: false));
		TeamSkill.RemoveAt(0);
		foreach (Skill item in TeamSkill)
		{
			BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(TeamSkill[0].Master, item.CloneSkill(Perfect: true, null, null, NewCharinfo: true), Debuff: false, Quick: false, UseButton: false));
		}
	}
}

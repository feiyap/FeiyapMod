using System.Collections.Generic;

public class SkillExtended_MBoss2_1_0 : Skill_Extended
{
	public List<Skill> TeamSkill = new List<Skill>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		TeamSkill.Clear();
		List<Skill> handSkills = BattleSystem.instance.BattleLogs.getHandSkills((BattleLog log) => log.WhoUse.Info.Ally && !log.WhoUse.IsLucyNoC && log.isUsedinHand, (Skill skill) => !skill.FreeUse && !skill.Master.NullCheck());
		TeamSkill.AddRange(handSkills.Random(BChar.GetRandomClass().Main, 8));
		foreach (Skill item in TeamSkill)
		{
			BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(item.Master, item.CloneSkill(Perfect: true, null, null, NewCharinfo: true), Debuff: false, Quick: false, UseButton: false));
		}
	}
}

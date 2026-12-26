using System.Collections.Generic;

public class S_SilverStein_9 : Skill_Extended
{
	public int ShotNum
	{
		get
		{
			if (BattleSystem.instance != null && BattleSystem.instance.BattleLogs != null && BattleSystem.instance.TurnNum >= 1)
			{
				return BattleSystem.instance.BattleLogs.getSkills(null, (Skill skill) => !skill.FreeUse && !skill.BasicSkill, BattleSystem.instance.TurnNum).Count;
			}
			return 0;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ShotNum.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Extended_SilverStein_P_1 extended_SilverStein_P_ = new Extended_SilverStein_P_1();
		extended_SilverStein_P_.MySkill = new Skill();
		extended_SilverStein_P_.MySkill.Master = BChar;
		extended_SilverStein_P_.Num = 1;
		extended_SilverStein_P_.Num = ShotNum;
		extended_SilverStein_P_.MoreShot = ShotNum - 2;
		extended_SilverStein_P_.Target = null;
		BattleSystem.DelayInputAfter(extended_SilverStein_P_.ParticleOut_After(null, null));
	}
}

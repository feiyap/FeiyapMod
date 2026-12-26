using System.Collections.Generic;

public class S_Lucy_CasinoDLC_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		bool flag = false;
		if (PlayData.TSavedata._Gold >= 800)
		{
			flag = true;
			PlayData.TSavedata._Gold -= 800;
			PassiveBase passiveBase = BattleSystem.instance.BattleExtended.Find((PassiveBase a) => a is BE_Lucy_CasinoDLC_1);
			if (passiveBase == null)
			{
				passiveBase = new BE_Lucy_CasinoDLC_1();
				BattleSystem.instance.BattleExtended.Add(passiveBase);
			}
			(passiveBase as BE_Lucy_CasinoDLC_1).gold_num += 800;
		}
		BattleSystem.instance.AllyTeam.Draw(flag ? 3 : 2);
	}
}

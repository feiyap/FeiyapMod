using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class S_GoldenBread : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		MasterAudio.PlaySound("Food Eat 02");
		PlayData.TSavedata.PartyPlusStat.maxhp += 3;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.Info.GetData.Key == GDEItemKeys.Character_Phoenix)
			{
				(ally.Info.Passive as P_Phoenix).Eat();
			}
			else
			{
				ally.Heal(BattleSystem.instance.DummyChar, (int)Misc.PerToNum(Targets[0].Info.get_stat.maxhp, 40f), false, true);
			}
		}
	}
}

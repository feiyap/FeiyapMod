using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class S_Bread : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		MasterAudio.PlaySound("Food Eat 02");
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.GetData.Key == GDEItemKeys.Character_Phoenix)
			{
				(aliveChar.Info.Passive as P_Phoenix).Eat();
			}
			else
			{
				aliveChar.Heal(BattleSystem.instance.DummyChar, (int)Misc.PerToNum(Targets[0].Info.get_stat.maxhp, 20f), Cri: false, Force: true);
			}
		}
	}
}

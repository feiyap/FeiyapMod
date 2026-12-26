using System.Collections.Generic;
using GameDataEditor;

public class S_TheDealer_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!BattleSystem.instance.NowEndedTurn)
		{
			BChar.BuffAdd("B_CasinoGame", BChar);
			BattleSystem.instance.AllyTeam.AliveChars.Random().BuffAdd(GDEItemKeys.Buff_B_TheDealer_0, BChar);
		}
	}
}

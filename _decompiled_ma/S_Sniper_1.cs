using System.Collections.Generic;
using GameDataEditor;

public class S_Sniper_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (BattleChar item in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
		{
			if (!(item.Info.KeyData == GDEItemKeys.Enemy_SR_Sniper))
			{
				continue;
			}
			foreach (CastingSkill item2 in (item as BattleEnemy).SkillQueue)
			{
				item2.CastSpeed = 0;
			}
		}
		BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyTurn(EndButton: false));
		base.SkillUseSingle(SkillD, Targets);
	}
}

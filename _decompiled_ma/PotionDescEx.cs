using System.Collections.Generic;
using I2.Loc;

public class PotionDescEx : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		EffectView.TextOutSimple(Targets[0], string.Format(ScriptLocalization.UI_Tooltip.HardBattlePotion, (BattleSystem.instance.AllyTeam.MaxPotionNum - BattleSystem.instance.AllyTeam.UsedPotionNum - 1).ToString()));
	}
}

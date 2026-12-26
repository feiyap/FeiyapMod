using System.Collections.Generic;
using GameDataEditor;

public class Extended_SilverStein_6 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		MySkill.MySkill.Effect_Target.Buffs.Clear();
		TargetBuff.Clear();
		if (Targets[0] is BattleEnemy && (Targets[0] as BattleEnemy).Boss)
		{
			BuffTag buffTag = new BuffTag();
			buffTag.User = BChar;
			buffTag.PlusTagPer = 130;
			buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_Common_Rest);
			TargetBuff.Add(buffTag);
		}
		else
		{
			BuffTag buffTag2 = new BuffTag();
			buffTag2.User = BChar;
			buffTag2.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_SilverStein_6_T);
			TargetBuff.Add(buffTag2);
		}
	}
}

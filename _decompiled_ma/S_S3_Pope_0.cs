using System.Collections.Generic;
using GameDataEditor;

public class S_S3_Pope_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		B_S3_Pope_P_2.Attack(Targets[0]);
		BattleSystem.instance.StartCoroutine(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_PharosLeader_Skill_0).Name));
	}
}

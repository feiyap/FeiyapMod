using I2.Loc;
using UnityEngine;

public class Extended_Sizz_P : Skill_Extended
{
	public override void SkillKill(SkillParticle SP)
	{
		switch (Random.Range(0, 2))
		{
		case 0:
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_Sizz.EveKill_0));
			break;
		case 1:
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_Sizz.EveKill_1));
			break;
		}
	}
}

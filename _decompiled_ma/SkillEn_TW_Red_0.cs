using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_TW_Red_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInputAfter(buff());
	}

	public IEnumerator buff()
	{
		bool flag = false;
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_TW_Red_3_T))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_TW_Red_3_T, BChar);
		}
		yield return null;
	}
}

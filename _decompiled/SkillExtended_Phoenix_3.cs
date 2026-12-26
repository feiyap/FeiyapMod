using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_Phoenix_3 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BChar.Info.Passive is P_Phoenix)
		{
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_3_0);
		}
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		BattleSystem.DelayInputAfter(After(Targets));
	}

	public IEnumerator After(List<BattleChar> Targets)
	{
		if (!Targets[0].IsDead)
		{
			foreach (BattleEnemy i in BattleSystem.instance.EnemyList)
			{
				if (Targets.Find((BattleChar a) => a == i) == null)
				{
					i.Heal(BChar, 80f, Cri: false);
				}
			}
		}
		yield return null;
	}
}

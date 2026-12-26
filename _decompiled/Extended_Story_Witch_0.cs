using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Extended_Story_Witch_0 : Skill_Extended
{
	public Buff AddedBuff;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (BattleSystem.instance.TurnNum == 3)
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_Story_Witch_Summon));
			BattleSystem.DelayInput(AttackLian());
		}
		if (BattleSystem.instance.TurnNum != 4)
		{
			return;
		}
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_Story_Maid)
			{
				AddedBuff = enemy.BuffAdd(GDEItemKeys.Buff_B_Story_WitchBoss_Summon, enemy);
				BattleSystem.DelayInput(AttackHein());
				return;
			}
		}
		BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_Story_Witch_Summon));
		BattleSystem.DelayInput(AttackHein());
	}

	public IEnumerator AttackLian()
	{
		yield return new WaitForSecondsRealtime(1f);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_Story_Maid)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Maid_0, enemy, enemy.MyTeam);
				skill.ExtendedAdd(new Extended_100Hit());
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.AllyList[1], UseButton: false, Debuff: false, Quick: false));
			}
		}
	}

	public IEnumerator AttackHein()
	{
		yield return new WaitForSecondsRealtime(1f);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_Story_Maid)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Maid_0, enemy, enemy.MyTeam);
				skill.ExtendedAdd(new Extended_100Hit());
				skill.ExtendedAdd(new Extended_Cri100());
				if (AddedBuff != null && AddedBuff.BChar != null)
				{
					AddedBuff.SelfDestroy(Fast: true);
				}
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.AllyList[1], UseButton: false, Debuff: false, Quick: false));
				BattleSystem.DelayInput(HeinDead());
				BattleSystem.DelayInput(HeinAttack1());
				BattleSystem.DelayInput(Heinattack1Afterdialgogue());
				BattleSystem.DelayInput(HeinAttack2());
				BattleSystem.DelayInput(Heinattack2Afterdialgogue());
			}
		}
	}

	public IEnumerator HeinDead()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[8].Activate();
		yield return new WaitForSecondsRealtime(1f);
	}

	public IEnumerator HeinAttack1()
	{
		BattleEnemy target = null;
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_Story_Maid)
			{
				target = enemy;
			}
		}
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Hein_9, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.SkillBasePlus.Target_BaseDMG = 20;
		skill.ExtendedAdd(new Extended_100Hit());
		skill.ExtendedAdd(new Extended_100Cri());
		skill.ExtendedAdd(skill_Extended);
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, target, UseButton: false, Debuff: false, Quick: true));
	}

	public IEnumerator Heinattack1Afterdialgogue()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[10].Activate();
		yield return new WaitForSecondsRealtime(1f);
	}

	public IEnumerator HeinAttack2()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Hein_13, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.SkillBasePlus.Target_BaseDMG = 25;
		skill.ExtendedAdd(new Extended_100Hit());
		skill.ExtendedAdd(new Extended_100Cri());
		skill.ExtendedAdd(skill_Extended);
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.EnemyTeam.AliveChars[0], UseButton: false, Debuff: false, Quick: true));
	}

	public IEnumerator Heinattack2Afterdialgogue()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[11].Activate();
		yield return new WaitForSecondsRealtime(1f);
	}
}

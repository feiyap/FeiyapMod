using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_S4_King_P2Start : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BChar is BattleEnemy)
		{
			((BChar as BattleEnemy).Ai as Ai_King).Phase = 2;
		}
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S4_King_minion_0)
			{
				enemy.Dead();
			}
		}
		BattleSystem.DelayInput(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_S4_King_Minion1));
		BattleSystem.DelayInput(EnemyTaunt());
		List<Skill> list = new List<Skill>();
		List<BattleAlly> list2 = new List<BattleAlly>();
		list2.AddRange(BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main, 2));
		foreach (BattleAlly item in list2)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S4_King_P1_0_0, item, item.MyTeam));
		}
		if (SaveManager.Difficalty == 2 && list.Count != 0)
		{
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.King_0, back: false, ManaView: false));
		}
	}

	public IEnumerator EnemyTaunt()
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S4_King_minion_1)
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, enemy);
				break;
			}
		}
		foreach (BattleEnemy enemy2 in BattleSystem.instance.EnemyList)
		{
			if (enemy2.Info.KeyData == GDEItemKeys.Enemy_S4_King_0)
			{
				enemy2.BuffAdd(GDEItemKeys.Buff_B_S4_King_P2Start_S, enemy2);
				break;
			}
		}
		yield return null;
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.BuffAdd(GDEItemKeys.Buff_B_S4_King_minion_0_0_T, BChar);
	}
}

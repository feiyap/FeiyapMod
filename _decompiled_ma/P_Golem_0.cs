using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class P_Golem_0 : Buff, IP_PlayerTurn_1, IP_SkillUse_User, IP_SkillUse_Target, IP_EnemyAttackScene, IP_BattleStart_Ones
{
	public bool flag = true;

	private bool golemAttackFlag;

	public bool golemSkillFlag;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!BattleSystem.instance.ActWindow.On)
		{
			return;
		}
		foreach (Skill skill2 in BChar.BattleInfo.AllyTeam.Skills)
		{
			foreach (Skill_Extended allExtended in skill2.AllExtendeds)
			{
				if (allExtended is Extended_Golem_P_0)
				{
					return;
				}
			}
		}
		if (flag)
		{
			return;
		}
		BattleEnemy battleEnemy = BChar as BattleEnemy;
		for (int i = 0; i < BattleSystem.instance.EnemyCastSkills.Count; i++)
		{
			if (BattleSystem.instance.EnemyCastSkills[i].skill.MySkill.KeyID == BChar.Skills[3].MySkill.KeyID)
			{
				BattleSystem.instance.EnemyCastSkills.RemoveAt(i);
				i--;
			}
		}
		Skill skill = battleEnemy.Ai.SkillSelect(0);
		BattleSystem.instance.EnemyCastEnqueue(battleEnemy, skill, battleEnemy.Ai.TargetSelect(skill), battleEnemy.GetCastSpeed());
		flag = true;
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (hit.Info.Ally != BChar.Info.Ally)
		{
			if (SP.SkillData.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy)
			{
				hit.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 66);
			}
			else if (SP.SkillData.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy && RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 33))
			{
				hit.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 60);
			}
		}
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
	}

	public void Turn1()
	{
		List<Skill> list = new List<Skill>();
		list = BChar.BattleInfo.AllyTeam.Skills.FindAll((Skill i) => i.ExtendedFind(GDEItemKeys.SkillExtended_Golem_Ex_0) == null && i.ExtendedFind(GDEItemKeys.SkillExtended_Golem_Ex_1) == null);
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(list.Random(BChar.GetRandomClass().Main, 3));
		for (int num = 0; num < list2.Count; num++)
		{
			if (num == 1)
			{
				list2[num].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Golem_Ex_1));
				BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.instance.ExtendedSkillAddDelay(list2[num]));
				if (SaveManager.Difficalty != 2)
				{
					break;
				}
			}
			else
			{
				list2[num].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Golem_Ex_0));
				BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.instance.ExtendedSkillAddDelay(list2[num]));
			}
		}
		flag = false;
	}

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy.Golem_Start));
	}

	public IEnumerator EnemyAttackScene(Skill UseSkill, List<BattleChar> Targets)
	{
		if (!golemAttackFlag && UseSkill.MySkill.KeyID == GDEItemKeys.Skill_S_Golem_3)
		{
			golemAttackFlag = true;
			yield return BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy.Golem_1);
		}
	}
}

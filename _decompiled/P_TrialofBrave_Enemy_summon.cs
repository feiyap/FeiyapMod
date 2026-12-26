using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_TrialofBrave_Enemy_summon : Buff, IP_Dead
{
	public void Dead()
	{
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		new List<Skill>();
		List<Skill> handSkills = BattleSystem.instance.BattleLogs.getHandSkills((BattleLog log) => log.WhoUse.Info.Ally && !log.WhoUse.IsDead && !log.WhoUse.IsLucyNoC && !log.WhoUse.Dummy && log.isUsedinHand, (Skill skill) => !skill.FreeUse && skill.IsHeal, BattleSystem.instance.TurnNum);
		if (handSkills.Count != 0)
		{
			List<Skill> list = new List<Skill>();
			foreach (Skill item2 in handSkills)
			{
				Skill item = item2.CloneSkill(Perfect: false, null, null, NewCharinfo: true);
				list.Add(item);
			}
			yield return BattleSystem.I_OtherSkillSelect(list, Del1, ScriptLocalization.System_SkillSelect.DrawSkill);
		}
		else
		{
			BattleSystem.instance.StartCoroutine(AfterDeadSummon());
		}
	}

	public void Del1(SkillButton Mybutton)
	{
		Skill skill = Skill.TempSkill(Mybutton.Myskill.MySkill.KeyID, Mybutton.Myskill.Master, Mybutton.Myskill.Master.MyTeam);
		skill.isExcept = true;
		skill.ExtendedAdd(new Skill_Extended
		{
			APChange = -1
		});
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		BattleSystem.instance.StartCoroutine(AfterDeadSummon());
	}

	public IEnumerator AfterDeadSummon()
	{
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar bc) => bc.Info.KeyData == GDEItemKeys.Enemy_TrialofBrave_Enemy_summon) == null)
		{
			if (BattleSystem.instance.GetBattleValue<BV_TrialofBrave_summonTimes>() == null)
			{
				BattleSystem.instance.BattleValues.Add(new BV_TrialofBrave_summonTimes
				{
					summon_times = 0
				});
			}
			BattleSystem.instance.GetBattleValue<BV_TrialofBrave_summonTimes>().summon_times++;
			BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_TrialofBrave_Enemy_summon, new Vector3(-5.5f, 2.55f, -3.24f), CustomPos: true);
			BattleSystem.instance.EnemyTeam.UpdateEnemyList();
		}
	}
}

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_TW_Red_R1 : Skill_Extended
{
	private int AllAP;

	private BattleChar SaveTarget;

	private bool flag;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		SaveTarget = Targets[0];
		BattleSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		yield return new WaitForFixedUpdate();
		if (MySkill.ExtendedFind<S_TW_Red_R1_Plus>() != null)
		{
			yield break;
		}
		flag = true;
		AllAP = 0;
		List<Skill> list = new List<Skill>();
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills_Deck.Count; i++)
		{
			if (num >= 3)
			{
				break;
			}
			list.Add(BattleSystem.instance.AllyTeam.Skills_Deck[i]);
			num++;
		}
		if (list.Count != 0)
		{
			flag = false;
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Skillbutton, ScriptLocalization.System_SkillSelect.Next3Skillview));
			BattleSystem.DelayInputAfter(Del1(list));
		}
	}

	private void Skillbutton(SkillButton Myskill)
	{
		flag = true;
	}

	private void Del()
	{
		MasterAudio.PlaySound("LaserLoop_FireBlazing01BetterLoop");
		for (int i = 0; i < AllAP; i++)
		{
			BattleSystem.DelayInput(Ienum());
		}
		BattleSystem.DelayInput(SoundStop());
	}

	private IEnumerator Del1(List<Skill> list)
	{
		yield return new WaitUntil(() => flag);
		yield return new WaitForFixedUpdate();
		if (list == null || !list.Any())
		{
			yield break;
		}
		foreach (Skill item in list)
		{
			int num = item.AP;
			if (num <= 0)
			{
				num = 0;
			}
			AllAP += num;
		}
		yield return new WaitForFixedUpdate();
		Del();
	}

	public IEnumerator SoundStop()
	{
		MasterAudio.StopAllOfSound("LaserLoop_FireBlazing01BetterLoop");
		yield break;
	}

	public IEnumerator Ienum()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_TW_Red_R1, BChar, BChar.MyTeam);
		skill.ExtendedAdd_Battle(new S_TW_Red_R1_Plus());
		if (SaveTarget.IsDead)
		{
			BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
		}
		else
		{
			BChar.ParticleOut(MySkill, skill, SaveTarget);
		}
		yield return null;
	}
}

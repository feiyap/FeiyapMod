using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_LBossFirst_OnlyDefeat_Down : Skill_Extended, IP_ParticleOut_Before
{
	private bool IsCut;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public IEnumerator CutDelay(Skill skill)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
		{
			((GameObject)Object.Instantiate(Resources.Load("Particle/LastBoss/LastBossBlockEffect"))).transform.position = skill.MyButton.transform.position;
			BattleSystem.instance.timescale.NomalHit();
			BattleSystem.DelayInputAfter(BlockDelay(skill));
		}
		else
		{
			if (BattleSystem.instance.TurnNum != 1)
			{
				BattleSystem.DelayInput(Damage(skill.Master));
			}
			((GameObject)Object.Instantiate(Resources.Load("Particle/LastBoss/LastBossCutSkillEffect"))).transform.position = skill.MyButton.transform.position;
			skill.MyButton.SkillCutEffectOut();
			if (skill.MySkill.KeyID != GDEItemKeys.Skill_S_LBossFirst_LucySwordremove)
			{
				skill.isExcept = true;
			}
			skill.MyButton.Cuteffect = true;
			skill.MyButton.WasteForce(use: false);
		}
		yield return new WaitForFixedUpdate();
	}

	public IEnumerator BlockDelay(Skill BlockSkill)
	{
		yield return new WaitForSeconds(1f);
		BlockSkill.Except();
	}

	public IEnumerator Delay()
	{
		yield return new WaitForSeconds(2f);
	}

	public IEnumerator Damage(BattleChar Hit)
	{
		if (!Hit.IsDead)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Cut_Plushit, BChar, BChar.MyTeam);
			skill.PlusHit = true;
			skill.NoAttackTimeWait = true;
			if (!Hit.IsLucyNoC)
			{
				BChar.ParticleOut(skill, Hit);
			}
			yield return new WaitForSeconds(0.07f);
		}
	}

	public IEnumerator Effect_Main()
	{
		yield return new WaitForSeconds(1.5f);
		List<Skill> HandSkills = new List<Skill>();
		HandSkills.AddRange(BattleSystem.instance.AllyTeam.Skills);
		if (HandSkills.Count != 0)
		{
			foreach (Skill item in HandSkills)
			{
				if (item.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
				{
					break;
				}
				item.MyButton.SkillCutCapture();
			}
		}
		yield return new WaitForSeconds(0.5f);
		for (int i = 0; i < 25; i++)
		{
			if (i < HandSkills.Count)
			{
				yield return BattleSystem.instance.StartCoroutine(CutDelay(HandSkills[i]));
				continue;
			}
			if (BattleSystem.instance.TurnNum == 1)
			{
				foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
				{
					BattleSystem.DelayInput(Damage(aliveChar));
				}
				break;
			}
			BattleChar hit = BattleSystem.instance.AllyTeam.AliveChars.Random(1)[0];
			BattleSystem.DelayInput(Damage(hit));
		}
		yield return new WaitForSeconds(3f);
		if (!IsCut)
		{
			IsCut = true;
			BattleSystem.DelayInputAfter(Dialogue());
		}
	}

	public IEnumerator Dialogue()
	{
		((BChar as BattleEnemy).MyComponent as LastBoss_OnlyDefeat_Dialogue).OnlyDefeat_Turn1.Activate();
		yield return null;
	}

	public void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.StartCoroutine(Effect_Main());
	}
}

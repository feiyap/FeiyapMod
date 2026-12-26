using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_LBossFirst_Down : Skill_Extended, IP_ParticleOut_Before
{
	private Coroutine effectMainCoroutine;

	public bool isSkipped;

	private List<Skill> savedHandSkills = new List<Skill>();

	private int currentSkillIndex;

	private bool captureCompleted;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		isSkipped = false;
		savedHandSkills.Clear();
		currentSkillIndex = 0;
		captureCompleted = false;
	}

	public void SkipEffect()
	{
		if (!isSkipped)
		{
			isSkipped = true;
			BattleEvent_LBFirst.MainP.UsedPhase2Attack = true;
			if (effectMainCoroutine != null)
			{
				BattleSystem.instance.StopCoroutine(effectMainCoroutine);
				effectMainCoroutine = null;
			}
		}
	}

	public void ContinueFromSkip()
	{
		effectMainCoroutine = BattleSystem.instance.StartCoroutine(Effect_Continue());
	}

	public IEnumerator Effect_Continue()
	{
		if (!captureCompleted && savedHandSkills.Count != 0)
		{
			foreach (Skill savedHandSkill in savedHandSkills)
			{
				if (savedHandSkill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
				{
					break;
				}
				savedHandSkill.MyButton.SkillCutCapture();
			}
			yield return new WaitForSeconds(0.5f);
		}
		for (int i = currentSkillIndex; i < savedHandSkills.Count; i++)
		{
			if (savedHandSkills[i].MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
			{
				yield return BattleSystem.instance.StartCoroutine(CutDelay(savedHandSkills[i]));
				break;
			}
			yield return BattleSystem.instance.StartCoroutine(CutDelay(savedHandSkills[i]));
		}
	}

	public override string UseSubParticlepath()
	{
		if (BattleEvent_LBFirst.MainP.UsedPhase2Attack)
		{
			return MySkill.MySkill.SubParticle_Path[0];
		}
		return base.UseSubParticlepath();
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
			BattleSystem.DelayInput(Damage(skill.Master));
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
		savedHandSkills.Clear();
		savedHandSkills.AddRange(BattleSystem.instance.AllyTeam.Skills);
		currentSkillIndex = 0;
		captureCompleted = false;
		if (savedHandSkills.Count != 0)
		{
			yield return new WaitForSeconds(1.5f);
			if (!BattleEvent_LBFirst.MainP.UsedPhase2Attack)
			{
				BattleEvent_LBFirst.MainP.UsedPhase2Attack = true;
				yield return new WaitForSeconds(11f);
			}
			foreach (Skill savedHandSkill in savedHandSkills)
			{
				if (savedHandSkill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
				{
					break;
				}
				savedHandSkill.MyButton.SkillCutCapture();
			}
			captureCompleted = true;
			yield return new WaitForSeconds(0.5f);
		}
		for (int i = 0; i < savedHandSkills.Count; i++)
		{
			currentSkillIndex = i;
			if (savedHandSkills[i].MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
			{
				yield return BattleSystem.instance.StartCoroutine(CutDelay(savedHandSkills[i]));
				break;
			}
			yield return BattleSystem.instance.StartCoroutine(CutDelay(savedHandSkills[i]));
		}
	}

	public void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)
	{
		isSkipped = false;
		effectMainCoroutine = BattleSystem.instance.StartCoroutine(Effect_Main());
	}
}

using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class S_Gunmman_2 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.5f)).ToString());
	}

	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		((BChar as BattleEnemy).Ai as AI_Gunman).Phase = 3;
		BChar.BuffRemove(GDEItemKeys.Buff_B_GunmanBoss_Phase2, ForceRemove: true);
		BChar.BuffAdd(GDEItemKeys.Buff_B_SR_GunManBoss_P2, BChar);
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> list = new List<BattleChar>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (!BattleSystem.instance.AllyTeam.Skills[i].Master.IsLucyNoC)
			{
				list.Add(BattleSystem.instance.AllyTeam.Skills[i].Master);
			}
		}
		BattleSystem.DelayInput(Whisles());
		if (list.Count != 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (list.Count == 1)
				{
					BattleSystem.DelayInput(PlusAttack(list[j], LastHit: true, FirstHit: true));
				}
				else if (j == list.Count - 1)
				{
					BattleSystem.DelayInput(PlusAttack(list[j], LastHit: true, FirstHit: false));
				}
				else if (j == 0)
				{
					BattleSystem.DelayInput(PlusAttack(list[j], LastHit: false, FirstHit: true));
				}
				else
				{
					BattleSystem.DelayInput(PlusAttack(list[j], LastHit: false, FirstHit: false));
				}
			}
		}
		else
		{
			BattleSystem.DelayInput(EndWhisles());
		}
		BattleSystem.DelayInputAfter(BackgroundOff());
	}

	public IEnumerator Whisles()
	{
		MasterAudio.PlaySound("DualWhisles");
		MasterAudio.PlaySound("WesternWind");
		MasterAudio.FadeBusToVolume("BGM", 0.2f, 0.5f);
		BattleSystem.instance.BlackBackground.SetBackgroundDirect(0.5f, 1.5f);
		yield return new WaitForSecondsRealtime(1.25f);
		Object.Instantiate((BChar as BattleEnemy).MyUIObject.custom.miscObject[1], (BChar as BattleEnemy).MyUIObject.custom.miscPosition[2]);
		yield return new WaitForSecondsRealtime(2.75f);
	}

	public IEnumerator EndWhisles()
	{
		yield return new WaitForSecondsRealtime(1f);
		Camera.main.transform.GetComponent<SmoothMove>().enabled = true;
		BattleSystem.instance.battlecamera.enabled = true;
		(BChar as BattleEnemy).MotionChangeMain();
		MasterAudio.FadeBusToVolume("BGM", 1f, 1f);
	}

	public IEnumerator BackgroundOff()
	{
		BattleSystem.instance.BlackBackground.SetBackgroundDirectOff();
		yield return null;
	}

	public IEnumerator PlusAttack(BattleChar Target, bool LastHit, bool FirstHit)
	{
		if (FirstHit)
		{
			BChar.TargetLook();
			BattleSystem.instance.battlecamera.enabled = false;
			Camera.main.transform.GetComponent<SmoothMove>().enabled = false;
			Camera.main.transform.DOMove((BChar as BattleEnemy).MyUIObject.custom.miscPosition[1].position, 0.2f);
		}
		yield return new WaitForFixedUpdate();
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_2_0, BChar, BChar.MyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.PlusSkillStat.Penetration = 100f;
		skill.ExtendedAdd(skill_Extended);
		(BChar as BattleEnemy).MotionChange(0);
		Object.Instantiate((BChar as BattleEnemy).MyUIObject.custom.miscObject[0], (BChar as BattleEnemy).MyUIObject.custom.miscPosition[0]);
		if (!LastHit)
		{
			skill.NoAttackTimeWait = true;
		}
		BChar.ParticleOut(skill, Target);
		if (LastHit)
		{
			yield return EndWhisles();
		}
	}
}

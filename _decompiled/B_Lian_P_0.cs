using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_Lian_P_0 : Buff, IP_Hit, IP_TargetedAlly, IP_TurnEnd, IP_Dodge
{
	public bool DodgeBuff;

	public bool Parred;

	public bool TurnParry;

	protected bool NoApBonus;

	public override void Init()
	{
		base.Init();
		TurnParry = false;
	}

	public bool ParrySkill(Skill skill)
	{
		if ((skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy) && skill.IsDamage && skill.Master == BChar)
		{
			return true;
		}
		return false;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally == BChar.Info.Ally)
		{
			return;
		}
		foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
		{
			if (castSkill.Usestate == BChar && (castSkill.Target == SP.UseStatus || castSkill.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
			{
				MasterAudio.PlaySound("SC_Impact_04");
				Counter(SP.UseStatus, SP, castSkill);
				SelfDestroy();
				return;
			}
		}
		foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
		{
			if (item.Usestate == BChar && (item.Target == SP.UseStatus || item.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
			{
				MasterAudio.PlaySound("SC_Impact_04");
				Counter(SP.UseStatus, SP, item);
				SelfDestroy();
				break;
			}
		}
	}

	public void Counter(BattleChar target, SkillParticle SP, CastingSkill CastingSkill)
	{
		if (!NoApBonus)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Lian_P_2, BChar);
		}
		GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
		if (BChar.Info.Ally)
		{
			gameObject.transform.position = BChar.GetPos();
		}
		else
		{
			gameObject.transform.position = BChar.GetTopPos();
		}
		gameObject.GetComponent<EffectView>().TextOut(BChar.Info.Ally, ScriptLocalization.CharText_Lian.Parrying);
		if (CastingSkill.skill.MySkill.KeyID == GDEItemKeys.Skill_S_LianUnlock)
		{
			SaveManager.NowData.LianUnlockNum++;
			if (SaveManager.NowData.LianUnlockNum >= 10)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_IronHeart, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Lian, igdifficulty: true, character: true);
			}
		}
		if (target.Info.Ally)
		{
			BattleSystem.instance.ActWindow.CastingWaste(CastingSkill);
		}
		else if (!target.Info.Ally && !target.IsDead && !TurnParry)
		{
			TurnParry = true;
			if (CastingSkill.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Lian_1)
			{
				CastingSkill.skill.MySkill.Effect_Target.CRI = 100;
			}
			if (CastingSkill.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Lian_9)
			{
				(CastingSkill.skill.ExtendedFind("S_Lian_9") as S_Lian_9).Parry = true;
			}
			CastingSkill.skill.ExtendedAdd(new Lian_Ex_Counter());
			BattleSystem.DelayInput(Counter(CastingSkill));
			BattleSystem.DelayInputAfter(StrengthOff());
		}
	}

	public IEnumerator StrengthOff()
	{
		PlusStat.Strength = false;
		PlusStat.def = 0f;
		yield return null;
	}

	public IEnumerator Counter(CastingSkill CastingSkill)
	{
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyCastingSkillUse(CastingSkill, Wait: false));
		BattleSystem.instance.CastSkills.Remove(CastingSkill);
		BattleSystem.instance.SaveSkill.Remove(CastingSkill);
		PlusStat.Strength = false;
		yield return null;
	}

	public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
	{
		foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
		{
			if (!(castSkill.Usestate == BChar) || (!(castSkill.Target == Attacker) && !(castSkill.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)))
			{
				continue;
			}
			skill.ExtendedAdd(new Lian_Ex_CounterEnemy());
			BattleSystem.DelayInputAfter(WeakEnd(skill));
			bool flag = false;
			for (int i = 0; i < SaveTargets.Count; i++)
			{
				if (SaveTargets[i] == BChar)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			for (int j = 0; j < SaveTargets.Count; j++)
			{
				if (SaveTargets[j] != BChar)
				{
					SaveTargets[j] = BChar;
					return null;
				}
			}
		}
		foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
		{
			if (!(item.Usestate == BChar) || (!(item.Target == Attacker) && !(item.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)))
			{
				continue;
			}
			skill.ExtendedAdd(new Lian_Ex_CounterEnemy());
			BattleSystem.DelayInputAfter(WeakEnd(skill));
			bool flag2 = false;
			for (int k = 0; k < SaveTargets.Count; k++)
			{
				if (SaveTargets[k] == BChar)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				continue;
			}
			for (int l = 0; l < SaveTargets.Count; l++)
			{
				if (SaveTargets[l] != BChar)
				{
					SaveTargets[l] = BChar;
					return null;
				}
			}
		}
		return null;
	}

	public IEnumerator WeakEnd(Skill Tempskill)
	{
		Tempskill.ExtendedFind("Lian_Ex_CounterEnemy").SelfDestroy();
		yield return null;
	}

	public void TurnEnd()
	{
		if (!TurnParry)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Lian_P_1, BChar);
		}
		TurnParry = false;
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (!(Char == BChar) || SP.UseStatus.Info.Ally == BChar.Info.Ally)
		{
			return;
		}
		foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
		{
			if (castSkill.Usestate == BChar && (castSkill.Target == SP.UseStatus || castSkill.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
			{
				if (BChar.Info.KeyData != GDEItemKeys.Character_Lian)
				{
					SelfDestroy();
				}
				Counter(SP.UseStatus, SP, castSkill);
				return;
			}
		}
		foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
		{
			if (item.Usestate == BChar && (item.Target == SP.UseStatus || item.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
			{
				if (BChar.Info.KeyData != GDEItemKeys.Character_Lian)
				{
					SelfDestroy();
				}
				Counter(SP.UseStatus, SP, item);
				break;
			}
		}
	}
}

using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_LBossFirst_Summons_0 : Buff, IP_SkillUse_User_After, IP_SkillUse_Target, IP_BuffAdd
{
	public class BossBuff
	{
		public string Buff;

		public string Skill;

		public BossBuff(string buff, string skill)
		{
			Buff = buff;
			Skill = skill;
		}
	}

	public BattleChar MainTarget;

	public BattleChar Boss;

	public static List<BossBuff> AllBuffList = new List<BossBuff>();

	public static List<BossBuff> Phase2BuffList = new List<BossBuff>();

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", base.StackNum.ToString());
	}

	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.atk = 10 * (base.StackNum - 1);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MainTarget != null && MainTarget.IsDead)
		{
			BChar.Dead();
		}
	}

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		if (SaveManager.Difficalty == 2 && AllBuffList.Count == 0)
		{
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_Taunt, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_ManaUp, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_CC, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_CantHeal, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_CantDraw, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_AttackExchange, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_CountUp, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
			AllBuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_DotImmun, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
		}
		if (Phase2BuffList.Count == 0)
		{
			Phase2BuffList.Add(new BossBuff(GDEItemKeys.Buff_B_LBossFirst_Summons_GuardCostUP, GDEItemKeys.Skill_S_LBossFirst_SelectBuff));
		}
		Boss = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == GDEItemKeys.Enemy_LBossFirst);
		if (Boss == null)
		{
			BChar.Dead(notdeadeffect: true);
			return;
		}
		if (SaveManager.Difficalty == 2)
		{
			BattleSystem.DelayInput(SelectEffect());
		}
		BattleSystem.DelayInput(Target());
	}

	public IEnumerator SelectEffect()
	{
		B_LBossFirst_P b_LBossFirst_P = Boss.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) as B_LBossFirst_P;
		List<BossBuff> list = new List<BossBuff>();
		list.AddRange(AllBuffList);
		if (b_LBossFirst_P.CantBuff.Count >= 7)
		{
			b_LBossFirst_P.CantBuff.Clear();
			BossBuff bossBuff = list.Random(BChar.GetRandomClass().Main);
			b_LBossFirst_P.CantBuff.Add(bossBuff.Buff);
			list.Remove(bossBuff);
		}
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			BossBuff bossBuff2 = FieldBuffReturn(BattleSystem.instance.EnemyTeam.AliveChars[i], list);
			if (bossBuff2 != null)
			{
				list.Remove(bossBuff2);
			}
		}
		foreach (string i2 in b_LBossFirst_P.CantBuff)
		{
			BossBuff bossBuff3 = list.Find((BossBuff a) => a.Buff == i2);
			if (bossBuff3 != null)
			{
				list.Remove(bossBuff3);
			}
		}
		if (list.Count <= 1)
		{
			yield break;
		}
		List<string> list2 = new List<string>();
		foreach (BossBuff item in list)
		{
			list2.Add(item.Buff);
		}
		List<string> list3 = new List<string>();
		list3.AddRange(list2.Random(BChar.GetRandomClass().Main, 2));
		List<Skill> list4 = new List<Skill>();
		for (int num = 0; num < list3.Count; num++)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_SelectBuff, BattleSystem.instance.AllyTeam.LucyAlly);
			Skill_Extended extended = new Skill_Extended();
			skill.ExtendedAdd(extended).SkillBuffAdd(new GDEBuffData(list3[num]));
			list4.Add(skill);
		}
		if (b_LBossFirst_P.Phase == 2 && b_LBossFirst_P.CantBuffPhase2.Find((string a) => a == GDEItemKeys.Buff_B_LBossFirst_Summons_GuardCostUP) == null)
		{
			Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_SelectBuff, BattleSystem.instance.AllyTeam.LucyAlly);
			Skill_Extended extended2 = new Skill_Extended();
			skill2.ExtendedAdd(extended2).SkillBuffAdd(new GDEBuffData(GDEItemKeys.Buff_B_LBossFirst_Summons_GuardCostUP));
			list4.Add(skill2);
		}
		foreach (Skill item2 in list4)
		{
			item2.MySkill.Name = item2.AllExtendeds[0].TargetBuff[0].BuffData.Name;
		}
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.I_OtherSkillSelect(list4, SwordBuff_Del, ScriptLocalization.System_SkillSelect.SelectIllusionSwordBuff, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	private void SwordBuff_Del(SkillButton Mybutton)
	{
		if (BChar.IsDead)
		{
			return;
		}
		foreach (Skill_Extended i in Mybutton.Myskill.AllExtendeds)
		{
			foreach (BuffTag item in i.TargetBuff)
			{
				if (AllBuffList.Find((BossBuff a) => a.Buff == i.TargetBuff[0].BuffData.Key) == null)
				{
					Phase2BuffList.Find((BossBuff a) => a.Skill == Mybutton.Myskill.MySkill.KeyID);
					BChar.BuffAdd(item.BuffData.Key, BChar);
					(Boss.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) as B_LBossFirst_P).CantBuffPhase2.Add(item.BuffData.Key);
				}
				else
				{
					BChar.BuffAdd(item.BuffData.Key, BChar);
					(Boss.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) as B_LBossFirst_P).CantBuff.Add(item.BuffData.Key);
				}
			}
		}
	}

	public BossBuff FieldBuffReturn(BattleChar Target, List<BossBuff> BuffList)
	{
		for (int i = 0; i < BuffList.Count; i++)
		{
			if (Target.BuffFind(BuffList[i].Buff))
			{
				return BuffList[i];
			}
		}
		return null;
	}

	public IEnumerator Target()
	{
		if (BChar.IsDead)
		{
			yield break;
		}
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (!(BattleSystem.instance.AllyTeam.AliveChars[i].Info.KeyData == GDEItemKeys.Character_Phoenix) || BattleSystem.instance.AllyTeam.AliveChars[i].HP >= 0)
			{
				list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBoss_Summons_0_P, BattleSystem.instance.AllyTeam.AliveChars[i]));
			}
		}
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.SelectAttackTarget, back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		MainTarget = Mybutton.Myskill.Master;
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Chars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Chars[i] == MainTarget)
			{
				num = i;
				break;
			}
		}
		GameObject gameObject = (BChar as BattleEnemy).Monsmap.MainSprite.gameObject;
		switch (num)
		{
		case 0:
			gameObject.transform.DOLocalRotate(new Vector3(40f, 0f, -50f), 0.5f).SetEase(Ease.OutQuad);
			break;
		case 1:
			gameObject.transform.DOLocalRotate(new Vector3(40f, 0f, -25f), 0.5f).SetEase(Ease.OutQuad);
			break;
		case 2:
			gameObject.transform.DOLocalRotate(new Vector3(40f, 0f, 12f), 0.5f).SetEase(Ease.OutQuad);
			break;
		case 3:
			gameObject.transform.DOLocalRotate(new Vector3(40f, 0f, 43f), 0.5f).SetEase(Ease.OutQuad);
			break;
		}
		List<BattleChar> list = new List<BattleChar>();
		list.Add(MainTarget);
		BattleSystem.instance.EnemyCastEnqueue(BChar as BattleEnemy, BChar.Skills[0], list, 99, force: true);
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (!SkillD.FreeUse)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Summons_0, BChar);
		}
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (Boss.BuffFind(GDEItemKeys.Buff_B_LBossFirst_1_T))
		{
			hit.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_DotDebuff, Boss);
		}
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffTaker == BChar && addedbuff.BuffData.BuffTag != null && addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT && addedbuff.Tick() > 0)
		{
			BChar.Damage(BuffUser, addedbuff.Tick(), Cri: false, Pain: true);
		}
	}
}

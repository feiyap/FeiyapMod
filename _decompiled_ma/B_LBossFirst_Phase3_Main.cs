using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_LBossFirst_Phase3_Main : Buff, IP_TurnEnd
{
	public List<BattleChar> MainSummon = new List<BattleChar>();

	public bool TurnEndBuffSelected;

	public bool lastattack;

	public override void Init()
	{
		base.Init();
		PlusStat.invincibility = true;
		PlusStat.Vanish = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MainSummon.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < MainSummon.Count; i++)
		{
			if (!MainSummon[i].IsDead)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (PlusStat.Vanish && BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack) == null)
			{
				BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
				BattleEvent_LBFirst.StopBattle = true;
			}
			PlusStat.Vanish = false;
		}
		else
		{
			PlusStat.Vanish = true;
		}
	}

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		BattleSystem.DelayInput(SwordShield());
		BattleSystem.DelayInput(SwordShield());
		BattleSystem.DelayInputAfter(DestroySummon1BuffSelect());
	}

	public static IEnumerator SwordShield()
	{
		yield return new WaitForFixedUpdate();
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemy(GDEItemKeys.Enemy_LBossFirst_Summons_1, LBossFirst_Sword.SwordPosSet(GDEItemKeys.Enemy_LBossFirst_Summons_1), LBossFirst_Sword.PositionChange));
	}

	public IEnumerator DestroySummon1BuffSelect()
	{
		BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1).BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar);
		List<string> list = new List<string>();
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_AllDamage_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_Laststand_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_Stun_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_TargetDamage_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_D_WasteSkill_T);
		List<string> list2 = new List<string>();
		list2.AddRange(list.Random(BChar.GetRandomClass().Main, 2));
		List<Skill> list3 = new List<Skill>();
		for (int num = 0; num < list2.Count; num++)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Phase3_SelectBuff, BattleSystem.instance.AllyTeam.LucyAlly);
			Skill_Extended extended = new Skill_Extended();
			skill.ExtendedAdd(extended).SkillBuffAdd(new GDEBuffData(list2[num]));
			list3.Add(skill);
		}
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.I_OtherSkillSelect(list3, DestroySummon1BuffSelect_Del, ScriptLocalization.System_SkillSelect.SelectEffectThisBattle, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public IEnumerator TurnEndBuffSelect()
	{
		List<string> list = new List<string>();
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_T_WasteSkill_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_T_Shield_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_T_HealStun_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_T_DeckExept_T);
		list.Add(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_T_Counter_T);
		List<string> list2 = new List<string>();
		list2.AddRange(list.Random(BChar.GetRandomClass().Main, 2));
		List<Skill> list3 = new List<Skill>();
		for (int i = 0; i < list2.Count; i++)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Phase3_SelectBuff, BattleSystem.instance.AllyTeam.LucyAlly);
			Skill_Extended extended = new Skill_Extended();
			skill.ExtendedAdd(extended).SkillBuffAdd(new GDEBuffData(list2[i]));
			list3.Add(skill);
		}
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.I_OtherSkillSelect(list3, DestroySummon1BuffSelect_Del, ScriptLocalization.System_SkillSelect.SelectEffectThisBattle, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	private void DestroySummon1BuffSelect_Del(SkillButton Mybutton)
	{
		foreach (Skill_Extended allExtended in Mybutton.Myskill.AllExtendeds)
		{
			using List<BuffTag>.Enumerator enumerator2 = allExtended.TargetBuff.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				BuffTag current = enumerator2.Current;
				BChar.BuffAdd(current.BuffData.Key, BChar);
				break;
			}
		}
	}

	public void TurnEnd()
	{
		if (!TurnEndBuffSelected)
		{
			BattleSystem.DelayInputAfter(TurnEndBuffSelect());
			TurnEndBuffSelected = true;
		}
	}
}

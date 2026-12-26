using System.Collections;
using GameDataEditor;
using UnityEngine;

public class P_DorchiX : Buff, IP_BattleStart_UIOnBefore, IP_PlayerTurn_1, IP_HPChange
{
	public bool Phase;

	public IEnumerator Action()
	{
		while (UIManager.GetIsdialogue)
		{
			yield return new WaitForSeconds(0.1f);
		}
		CastingSkill castingSkill = new CastingSkill();
		castingSkill.Target = BattleSystem.instance.AllyList[0];
		castingSkill.Usestate = BChar;
		castingSkill.skill = Skill.TempSkill(GDEItemKeys.Skill_S_DorchiX_0, BChar, BChar.MyTeam);
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyActionScene(castingSkill, IsDelayWait: false));
		yield return new WaitForSeconds(2f);
		((BChar as BattleEnemy).MyComponent as C_DorchiX).Battle2.Activate();
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		((BChar as BattleEnemy).MyComponent as C_DorchiX).BattleStart.Activate();
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (!Phase)
		{
			if (BChar.HP <= 1)
			{
				BChar.Info.Hp = 1;
				Phase = true;
				BChar.BuffAdd(GDEItemKeys.Buff_B_DorchiX_Barrier, BChar);
				((BChar as BattleEnemy).MyComponent as C_DorchiX).Battle3.Activate();
				BattleSystem.DelayInput(DorchiX3After());
			}
		}
		else if (BChar.HP <= 0)
		{
			SelfDestroy();
			BChar.Info.Hp = 1;
			((BChar as BattleEnemy).MyComponent as C_DorchiX).Dead.Activate();
			BattleSystem.DelayInput(Deadeffect());
		}
	}

	public IEnumerator DorchiX3After()
	{
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemy(GDEItemKeys.EnemyQueue_Queue_DorchiX_Swords));
		((BChar as BattleEnemy).MyComponent as C_DorchiX).Battle4.Activate();
		yield return null;
	}

	public IEnumerator Deadeffect()
	{
		BChar.Dead();
		yield return null;
	}

	public override void Init()
	{
		base.Init();
		BChar.Info.Name = BChar.Info.Name.Replace("&a", (SaveManager.NowData.DorchiKill + 2).ToString());
		BChar.Info.Name = BChar.Info.Name.Replace("&sirdochixroman", Misc.ToRoman(SaveManager.NowData.DorchiKill + 2));
	}

	public void Turn1()
	{
		if (BattleSystem.instance.TurnNum == 2)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DorchiX_Lucy, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		if (BattleSystem.instance.TurnNum == 1)
		{
			if (BattleSystem.instance.GetBattleValue<BV_DorchiX_Lucy>() == null)
			{
				BattleSystem.instance.BattleValues.Add(new BV_DorchiX_Lucy());
			}
			((BChar as BattleEnemy).MyComponent as C_DorchiX).BattleStart1.Activate();
			BattleSystem.DelayInput(Action());
			foreach (BattleAlly ally in BattleSystem.instance.AllyList)
			{
				ally.BuffAdd(GDEItemKeys.Buff_P_DorchiX_SwordUser, BChar);
			}
		}
		if (!Phase && SaveManager.Difficalty == 2)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_DorchiX_P, BChar);
		}
		if (BattleSystem.instance.TurnNum < 2)
		{
			return;
		}
		bool flag = false;
		foreach (BattleAlly ally2 in BattleSystem.instance.AllyList)
		{
			if (ally2.BuffFind(GDEItemKeys.Buff_B_DorchiX_0_T))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_DorchiX_0_T, BChar);
		}
	}
}

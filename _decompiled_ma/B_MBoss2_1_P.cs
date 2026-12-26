using System.Collections.Generic;
using GameDataEditor;
using TMPro;
using UnityEngine;

public class B_MBoss2_1_P : Buff, IP_TurnEndButtonEnemy, IP_PlayerTurn, IP_SkillUse_User, IP_BattleStart_Ones
{
	public Animator EffectviewAni;

	public TextMeshPro TMPro;

	public int count;

	public BattleChar FirstBuff;

	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (Skill skill in BChar.BattleInfo.AllyTeam.Skills)
		{
			if (skill.MySkill.KeyID != GDEItemKeys.Skill_S_DebugSkill && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_LucySkill && skill.ExtendedFind("Extended_Mboss2_Skill_P") == null)
			{
				skill.ExtendedAdd(new Extended_Mboss2_Skill_P());
			}
		}
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			if (BattleSystem.instance.AllyTeam.LucyAlly.BuffFind(GDEItemKeys.Buff_B_MBoss2_1_2))
			{
				if (ally.MyBasicSkill.buttonData != null)
				{
					ally.MyBasicSkill.buttonData.Counting = 0;
				}
			}
			else if (ally.MyBasicSkill.buttonData != null)
			{
				ally.MyBasicSkill.buttonData.Counting = 9;
			}
		}
	}

	public void Turn()
	{
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_Mboss2_1_P2))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			BattleSystem.instance.AllyTeam.AliveChars[0].BuffAdd(GDEItemKeys.Buff_B_Mboss2_1_P2, BChar);
		}
		foreach (BattleAlly ally2 in BattleSystem.instance.AllyList)
		{
			if (ally2.BuffFind(GDEItemKeys.Buff_B_Mboss2_1_P2))
			{
				FirstBuff = ally2;
				break;
			}
		}
		BChar.BattleInfo.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_MBoss2_1_5, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_MBoss2_1_0)
			{
				return;
			}
		}
		BattleSystem.instance.EnemyQueue(GDEItemKeys.EnemyQueue_Queue_MBoss2_1_Summons);
	}

	public void TurnEndButtonEnemy()
	{
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
	}

	public void BattleStart(BattleSystem Ins)
	{
	}
}

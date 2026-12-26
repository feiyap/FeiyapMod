using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_FanaticBoss : Buff, IP_PlayerTurn, IP_TurnEnd, IP_Awake, IP_DeadAfter, IP_SkillUse_User
{
	public bool Phase2;

	public BattleEnemy Torch1Main;

	public BattleEnemy Torch2Main;

	public BattleEnemy Torch3Main;

	public BattleEnemy Torch4Main;

	public BattleAlly LastFired;

	public int BombNum = 1;

	public override void Init()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.BattleValues.Add(new BV_Fanatic());
		}
	}

	public void Turn()
	{
		if (Torch1Main == null || Torch1Main.IsDead)
		{
			Torch1Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_FanaticBoss_Summon, new Vector3(-4.5f, 4.15f, -2.64f), CustomPos: true);
		}
		else if (Torch2Main == null || Torch2Main.IsDead)
		{
			Torch2Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_FanaticBoss_Summon, new Vector3(4.5f, 4.15f, -2.64f), CustomPos: true);
		}
		else if (Torch3Main == null || Torch3Main.IsDead)
		{
			Torch3Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_FanaticBoss_Summon, new Vector3(-8.6f, 4.15f, -2.64f), CustomPos: true);
		}
		else if (Torch4Main == null || Torch4Main.IsDead)
		{
			Torch4Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_FanaticBoss_Summon, new Vector3(8.6f, 4.15f, -2.64f), CustomPos: true);
		}
		BattleSystem.instance.EnemyTeam.UpdateEnemyList();
		BombAdd();
	}

	public static void BombAdd()
	{
		try
		{
			BattleChar battleChar = BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_P_FanaticBoss));
			if (!(battleChar != null))
			{
				return;
			}
			Buff buff = battleChar.BuffReturn(GDEItemKeys.Buff_P_FanaticBoss);
			if (buff == null)
			{
				return;
			}
			int num = 0;
			for (int num2 = 0; num2 < BattleSystem.instance.AllyTeam.Skills.Count; num2++)
			{
				if (BattleSystem.instance.AllyTeam.Skills[num2].MySkill.KeyID == GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard)
				{
					num++;
				}
			}
			int num3 = (buff as P_FanaticBoss).BombNum - num;
			if (num3 <= 0)
			{
				num3 = 0;
			}
			for (int num4 = 0; num4 < num3; num4++)
			{
				s_BombAdd();
			}
		}
		catch
		{
		}
	}

	public static void s_BombAdd()
	{
		try
		{
			if (BattleSystem.instance.AllyTeam.AliveChars.Count <= BattleSystem.instance.GetBattleValue<BV_Fanatic>().BombCharNum)
			{
				BattleSystem.instance.GetBattleValue<BV_Fanatic>().BombCharNum = 0;
			}
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard, BattleSystem.instance.AllyTeam.AliveChars[BattleSystem.instance.GetBattleValue<BV_Fanatic>().BombCharNum], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.GetBattleValue<BV_Fanatic>().BombCharNum++;
			if (BattleSystem.instance.AllyTeam.AliveChars.Count <= BattleSystem.instance.GetBattleValue<BV_Fanatic>().BombCharNum)
			{
				BattleSystem.instance.GetBattleValue<BV_Fanatic>().BombCharNum = 0;
			}
		}
		catch
		{
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void TurnEnd()
	{
		BattleSystem.instance.GetBattleValue<BV_Fanatic>().DrawFlag = false;
		BattleSystem.instance.GetBattleValue<BV_Fanatic>().ManaFlag = false;
		if (Misc.NumToPer(BChar.GetStat.maxhp, BChar.HP) <= 75f && !Phase2)
		{
			BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_Fanatic.Phase2));
			Phase2 = true;
			BombNum = 2;
			if (BattleSystem.instance.FogTurn > BattleSystem.instance.TurnNum)
			{
				BattleSystem.instance.FogTurn = BattleSystem.instance.TurnNum + 1;
			}
			BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_FanaticBoss_Phase2, BChar);
		}
	}

	public void Awake()
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count; i++)
		{
			BattleSystem.instance.AllyTeam.AliveChars_Vanish[i].BuffAdd(GDEItemKeys.Buff_B_FanaticBoss_FireHide, BChar);
		}
	}

	public void DeadAfter()
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard)
			{
				list.Add(skill);
			}
		}
		foreach (Skill item in list)
		{
			item.Except();
		}
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		BombAdd();
	}
}

using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;

public class P_BombClown_0 : Buff, IP_PlayerTurn_1, IP_SkillUse_Target, IP_BossBattleLose
{
	public int BombNum = 1;

	public bool Phase;

	public bool Phase2;

	public bool On;

	public int AP1;

	public int AP2;

	public bool Ap2On;

	public override void Init()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.BattleValues.Add(new BV_S2_BombClownBombNum());
		}
	}

	public void Turn1()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			BattleSystem.DelayInput(BombStart());
		}
		BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().CrowdSound = false;
		BattleSystem.instance.AllyTeam.Skills[0].AutoDelete = 1;
		BombAdd();
	}

	public static void BombAdd()
	{
		try
		{
			BattleChar battleChar = BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_P_BombClown_0));
			if (!(battleChar != null))
			{
				return;
			}
			Buff buff = battleChar.BuffReturn(GDEItemKeys.Buff_P_BombClown_0);
			if (buff == null)
			{
				return;
			}
			int num = 0;
			for (int num2 = 0; num2 < BattleSystem.instance.AllyTeam.Skills.Count; num2++)
			{
				if (BattleSystem.instance.AllyTeam.Skills[num2].MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_B_0)
				{
					num++;
				}
			}
			int num3 = (buff as P_BombClown_0).BombNum - num;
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
			if (BattleSystem.instance.AllyTeam.AliveChars.Count <= BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().BombCharNum)
			{
				BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().BombCharNum = 0;
			}
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_B_0, BattleSystem.instance.AllyTeam.AliveChars[BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().BombCharNum], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().BombCharNum++;
			if (BattleSystem.instance.AllyTeam.AliveChars.Count <= BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().BombCharNum)
			{
				BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().BombCharNum = 0;
			}
		}
		catch
		{
		}
	}

	public override void FixedUpdate()
	{
		if (!Phase && (double)BChar.HP <= (double)BChar.GetStat.maxhp * 0.7)
		{
			Phase = true;
			BattleSystem.DelayInputAfter(PhaseBombAdd());
		}
		if (!Phase2 && (double)BChar.HP <= (double)BChar.GetStat.maxhp * 0.4)
		{
			Phase2 = true;
			BattleSystem.DelayInputAfter(PhaseBombAdd2());
		}
		if (!On)
		{
			if (BE != null)
			{
				BE.gameObject.SetActive(value: false);
			}
		}
		else if (BE != null)
		{
			if (Ap2On)
			{
				BE.GetComponentInChildren<TextMeshPro>().text = (AP1 + "," + AP2).ToString();
			}
			else
			{
				BE.GetComponentInChildren<TextMeshPro>().text = AP1.ToString();
			}
			BE.gameObject.SetActive(value: true);
		}
		base.FixedUpdate();
	}

	public IEnumerator PhaseBombAdd()
	{
		BombNum++;
		yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_BombClown.Bomb2);
		BombAdd();
	}

	public IEnumerator BombStart()
	{
		MasterAudio.PlaySound("BombClown_Start");
		yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_BombClown.Start);
	}

	public IEnumerator PhaseBombAdd2()
	{
		BombNum++;
		yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_BombClown.Bomb3);
		BombAdd();
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (hit.HP <= 0 && !BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().CrowdSound)
		{
			MasterAudio.PlaySound("BombClown_1");
			BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().CrowdSound = true;
		}
	}

	public void BossLose()
	{
		MasterAudio.PlaySound("BombClown_Allkill");
	}
}

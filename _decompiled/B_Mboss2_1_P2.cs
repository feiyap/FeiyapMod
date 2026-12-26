using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class B_Mboss2_1_P2 : Buff, IP_SkillUse_PlayerTeam_BuffOnly, IP_DeadAfter, IP_PlayerTurn_1
{
	private bool flag;

	public override void Init()
	{
		base.Init();
	}

	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Damage = 7 * base.StackNum;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		flag = true;
	}

	public void SkillUsePlayer_Buff(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.Master == BChar)
		{
			BattleSystem.DelayInput(After(SkillD, Targets));
		}
	}

	public IEnumerator After(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.IsNowCasting && flag)
		{
			int num = 0;
			for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
			{
				if (BattleSystem.instance.AllyTeam.AliveChars[i] == BChar)
				{
					num = i;
				}
			}
			num++;
			if (BattleSystem.instance.AllyTeam.AliveChars.Count <= num)
			{
				num = 0;
			}
			int num2 = base.StackNum;
			if (SaveManager.NowData.GameOptions.Difficulty == 2 && BChar != SkillD.Master)
			{
				num2--;
				if (num2 <= 0)
				{
					num2 = 1;
				}
			}
			if (BChar == SkillD.Master && BattleSystem.instance.AllyList.Count != 1)
			{
				num2++;
			}
			SelfDestroy();
			for (int j = 0; j < num2; j++)
			{
				BattleSystem.instance.AllyTeam.AliveChars[num].BuffAdd(GDEItemKeys.Buff_B_Mboss2_1_P2, BChar);
			}
		}
		yield return null;
	}

	public void DeadAfter()
	{
		for (int i = 0; i < base.StackNum; i++)
		{
			BattleSystem.instance.AllyTeam.AliveChar_GetInstance()[0].BuffAdd(GDEItemKeys.Buff_B_Mboss2_1_P2, BChar);
		}
	}

	public void Turn1()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Mboss2_1_P3, BChar);
	}
}

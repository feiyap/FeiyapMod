using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_DorchiX_0_T : Buff, IP_SkillUseHand_Team
{
	public override string NameExtended(string Name)
	{
		return base.NameExtended(Name).Replace("&a", (SaveManager.NowData.DorchiKill + 2).ToString());
	}

	public int Damage()
	{
		int num = SaveManager.NowData.DorchiKill;
		if (num >= 10)
		{
			num = 10;
		}
		return 12 + num;
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", Damage().ToString());
	}

	public IEnumerator Damagecoru()
	{
		yield return new WaitForSecondsRealtime(0.15f);
		AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Dorchi_PassiveAttack).Gameobject_Path, AddressableLoadManager.ManageType.Stage).transform.position = BChar.GetPos();
		yield return new WaitForSecondsRealtime(0.09f);
		if (!BChar.BuffFind(GDEItemKeys.Buff_B_DorchiX_Lucy_T))
		{
			BChar.Damage(base.Usestate_L, Damage(), Cri: false);
		}
		else if (BattleSystem.instance.GetBattleValue<BV_DorchiX_Lucy>() != null && BattleSystem.instance.GetBattleValue<BV_DorchiX_Lucy>().UseNum < 2)
		{
			BattleSystem.instance.GetBattleValue<BV_DorchiX_Lucy>().UseNum++;
			BattleSystem.instance.AllyTeam.Draw();
			BattleSystem.instance.AllyTeam.AP++;
		}
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master == BChar && !skill.BasicSkill)
		{
			BattleSystem.DelayInputAfter(Damagecoru());
		}
		int usedApNum = skill.UsedApNum;
		if (usedApNum == 0)
		{
			return;
		}
		SelfDestroy();
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[i] == BChar)
			{
				num = i;
			}
		}
		for (int j = 0; j < usedApNum; j++)
		{
			num++;
			if (BattleSystem.instance.AllyTeam.AliveChars.Count <= num)
			{
				num = 0;
			}
		}
		BattleSystem.instance.AllyTeam.AliveChars[num].BuffAdd(GDEItemKeys.Buff_B_DorchiX_0_T, BChar);
	}
}

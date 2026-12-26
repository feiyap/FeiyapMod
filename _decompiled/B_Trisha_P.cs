using System.Collections;
using GameDataEditor;

public class B_Trisha_P : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		PlusStat.PlusMPUse.PlusMP_OnlyHand = -99;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master == BChar)
		{
			BattleSystem.DelayInput(_SelfDestroy());
		}
	}

	public IEnumerator _SelfDestroy()
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffRemove(GDEItemKeys.Buff_B_Trisha_P_0);
		}
		yield return null;
	}
}

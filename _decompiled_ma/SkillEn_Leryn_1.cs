using GameDataEditor;

public class SkillEn_Leryn_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		BattleChar battleChar = null;
		BattleChar battleChar2 = null;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Character_Leryn)
			{
				battleChar2 = aliveChar;
				break;
			}
		}
		if (battleChar2.IsDead)
		{
			return;
		}
		foreach (BattleChar aliveChar2 in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (battleChar == null)
			{
				battleChar = aliveChar2;
			}
			else if (battleChar != null && battleChar.HP > aliveChar2.HP)
			{
				battleChar = aliveChar2;
			}
		}
		BuffAdd(battleChar, (int)Misc.PerToNum(battleChar2.GetStat.reg, 25f));
	}

	private void BuffAdd(BattleChar Target, int num)
	{
		if (!Target.BuffFind(GDEItemKeys.Buff_P_Leryn_0))
		{
			Buff buff = Target.BuffAdd(GDEItemKeys.Buff_P_Leryn_0, BChar);
			if ((buff as LerynMainBuff).Barrier >= 1)
			{
				(buff as LerynMainBuff).Barrier = 0;
			}
		}
		foreach (Buff buff2 in Target.Buffs)
		{
			if (buff2.BuffData.OriginalKey == GDEItemKeys.Buff_P_Leryn_0 || buff2.BuffData.Key == GDEItemKeys.Buff_P_Leryn_0)
			{
				(buff2 as LerynMainBuff).Barrier += num;
			}
		}
	}
}

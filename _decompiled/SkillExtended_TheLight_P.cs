using GameDataEditor;

public class SkillExtended_TheLight_P : Skill_Extended
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_TheLight_P_0_1))
			{
				flag = true;
				break;
			}
		}
		if (flag && !BChar.BuffFind(GDEItemKeys.Buff_TheLight_P_0))
		{
			flag = false;
		}
		if (!flag)
		{
			SelfDestroy();
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_TheLight_P_0_1))
			{
				BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(aliveChar, MySkill.CloneSkill(Perfect: true, aliveChar), Debuff: false, Quick: false, UseButton: false));
				aliveChar.BuffRemove(GDEItemKeys.Buff_TheLight_P_0_1);
			}
		}
	}
}

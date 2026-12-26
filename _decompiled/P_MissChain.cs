using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_MissChain : Passive_Char, IP_SkillUse_User_After
{
	public override void Init()
	{
		OnePassive = true;
		base.Init();
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if ((SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_MissChain_10 || SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_MissChain_2) && BChar.BuffFind(GDEItemKeys.Buff_B_MissChain_P))
		{
			return;
		}
		if (BChar.BuffFind(GDEItemKeys.Buff_B_MissChain_P) && BChar.BuffReturn(GDEItemKeys.Buff_B_MissChain_P).StackInfo[0].RemainTime <= 1)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_MissChain_P, BChar);
		}
		else
		{
			if (BChar.BuffFind(GDEItemKeys.Buff_B_MissChain_P))
			{
				return;
			}
			BChar.BuffAdd(GDEItemKeys.Buff_B_MissChain_P, BChar);
			if (BChar.HP > 1)
			{
				switch (Random.Range(0, 3))
				{
				case 0:
					BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_MissChain.Passive_0));
					break;
				case 1:
					BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_MissChain.Passive_1));
					break;
				case 2:
					BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_MissChain.Passive_2));
					break;
				}
			}
		}
	}
}

using GameDataEditor;

namespace EItem;

public class FlameShieldGenerator : EquipBase, IP_SkillUse_User_After
{
	public override void Init()
	{
		PlusStat.crihit = -55;
		PlusStat.hit = 5f;
		PlusStat.maxhp = 5;
		PlusStat.dod = -5f;
		PlusStat.HEALTaken = 15f;
		PlusStat.DeadImmune = 15;
		base.Init();
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (!SkillD.BasicSkill)
		{
			if (BChar.BuffFind(GDEItemKeys.Buff_B_MissChain_P) && BChar.BuffReturn(GDEItemKeys.Buff_B_MissChain_P).StackInfo[0].RemainTime <= 1)
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_MissChain_P, BChar);
			}
			else if (!BChar.BuffFind(GDEItemKeys.Buff_B_MissChain_P))
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_MissChain_P, BChar);
			}
		}
	}
}

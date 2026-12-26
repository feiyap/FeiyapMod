using System.Collections.Generic;
using GameDataEditor;

namespace EItem;

public class DolorousStroke : EquipBase, IP_SkillUse_User
{
	public override void Init()
	{
		PlusPerStat.MaxHP = 10;
		PlusStat.atk = 2f;
		PlusStat.crihit = -10;
		base.Init();
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_DolorousStroke, BChar);
	}
}

using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class PhotoCamera_SwimDLC : PassiveItemBase, IP_APChanged, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		base.Deactiveitem = false;
		base.Stack = 0;
	}

	public void APChanged(int OldValue, int NewValue, bool NewTurnRecover)
	{
		if (!base.Deactiveitem && NewValue > OldValue && !NewTurnRecover)
		{
			base.Stack += NewValue - OldValue;
			if (base.Stack >= 2)
			{
				ShinyEffect();
				base.Deactiveitem = true;
				Skill skill = Skill.TempSkill(new List<string>
				{
					GDEItemKeys.Skill_S_Lucy_30_SwimDLC,
					GDEItemKeys.Skill_S_Lucy_31_SwimDLC,
					GDEItemKeys.Skill_S_Lucy_32_SwimDLC,
					GDEItemKeys.Skill_S_Lucy_33_SwimDLC,
					GDEItemKeys.Skill_S_LucyD_17_SwimDLC,
					GDEItemKeys.Skill_S_LucyD_18_SwimDLC,
					GDEItemKeys.Skill_S_LucyD_19_SwimDLC,
					GDEItemKeys.Skill_S_LucyD_20_SwimDLC,
					GDEItemKeys.Skill_S_LucyD_21_SwimDLC
				}.Random(BattleSystem.instance.AllyTeam.LucyAlly.GetRandomClass().Main), BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
				skill.isExcept = true;
				skill.AutoDelete = 2;
				BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
			}
		}
	}
}

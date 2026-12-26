using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class Crossoflight : PassiveItemBase, IP_SkillUse_User, IP_BattleStart_Ones, IP_BattleEnd
{
	public void BattleEnd()
	{
		MyItem.IsUseStack = false;
	}

	public void BattleStart(BattleSystem Ins)
	{
		MyItem.IsUseStack = true;
		MyItem.UseStackNum = 0;
	}

	public override void Init()
	{
		base.Init();
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.Master.Info.Ally && SkillD.Master.Info.Ally == Targets[0].Info.Ally && !SkillD.FreeUse && !SkillD.PlusHit && !SkillD.ForceAction && !SkillD.BasicSkill && SkillD.IsHeal && !BattleSystem.instance.AllyTeam.LucyAlly.BuffFind(GDEItemKeys.Buff_B_Crossoflight))
		{
			ShinyEffect();
			MyItem.UseStackNum++;
		}
		if (MyItem.UseStackNum == 4)
		{
			(BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_Crossoflight, BattleSystem.instance.AllyTeam.LucyAlly) as B_Crossoflight).Main = this;
			MyItem.UseStackNum = 0;
		}
	}
}

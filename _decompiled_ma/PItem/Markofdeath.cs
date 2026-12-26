using GameDataEditor;

namespace PItem;

public class Markofdeath : PassiveItemBase, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
		BattleEndStackInit = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		base.Stack++;
		if (base.Stack == 10)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_Markofdeath, BattleSystem.instance.AllyTeam.LucyAlly);
			base.Stack = 0;
		}
	}
}

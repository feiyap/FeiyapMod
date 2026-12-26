using GameDataEditor;

namespace PItem;

public class Obsidian : PassiveItemBase, IP_SomeDealCritical, IP_PlayerTurn, IP_BattleStart_Ones
{
	public int TurnNum;

	public void BattleStart(BattleSystem Ins)
	{
		base.Deactiveitem = false;
		TurnNum = 0;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SomeDealCritical(BattleChar Taker, SkillParticle SP, int DMG, int HEAL)
	{
		if (!base.Deactiveitem && !SP.UseStatus.Dummy && SP.UseStatus is BattleAlly)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Obsidian, BattleSystem.instance.AllyTeam.LucyChar);
			base.Deactiveitem = true;
		}
	}

	public void Turn()
	{
		if (MyItem.Deactivateinbattle)
		{
			TurnNum++;
			if (TurnNum >= 2)
			{
				TurnNum = 0;
				base.Deactiveitem = false;
			}
		}
	}
}

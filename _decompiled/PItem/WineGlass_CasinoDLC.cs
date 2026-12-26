using GameDataEditor;

namespace PItem;

public class WineGlass_CasinoDLC : PassiveItemBase, IP_BattleStart_Ones, IP_BattleEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (Ins.BattleInitialSkillsData.Count >= 15)
		{
			if (Ins.AllyTeam.Skills_Deck.Count > 0)
			{
				ShinyEffect();
				Ins.AllyTeam.Skills_Deck.Random(BattleRandom.PassiveItem).ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Ex_WineGlass_CasinoDLC));
			}
		}
		else
		{
			base.Deactiveitem = true;
		}
	}

	public void BattleEnd()
	{
		base.Deactiveitem = false;
	}
}

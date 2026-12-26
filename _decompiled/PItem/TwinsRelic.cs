using GameDataEditor;

namespace PItem;

public class TwinsRelic : PassiveItemBase, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		if (BattleSystem.instance.BossBattle)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.Skills_Deck.InsertRandom(BattleRandom.PassiveItem, Skill.TempSkill(GDEItemKeys.Skill_S_TwinsRelic, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}

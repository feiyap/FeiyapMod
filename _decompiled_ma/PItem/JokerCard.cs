using GameDataEditor;

namespace PItem;

public class JokerCard : PassiveBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.instance.AllyTeam.Skills_Deck.InsertRandom(BattleRandom.PassiveItem, Skill.TempSkill(GDEItemKeys.Skill_S_JokerCard, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
	}
}

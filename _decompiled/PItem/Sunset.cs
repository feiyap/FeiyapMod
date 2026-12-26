namespace PItem;

public class Sunset : PassiveItemBase, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		if (BattleSystem.instance.BossBattle)
		{
			ShinyEffect();
			Skill item = Skill.TempSkill("S_Sunset", Ins.AllyTeam.LucyChar, Ins.AllyTeam);
			Ins.AllyTeam.Skills_Deck.Add(item);
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}

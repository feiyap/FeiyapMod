using System.Linq;
using GameDataEditor;

namespace PItem;

public class UnknownSeed : PassiveItemBase, IP_TurnEndButtonEnemy
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void TurnEndButtonEnemy()
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count != 0 && BattleSystem.instance.AllyTeam.DiscardCount >= 1)
		{
			BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1].MyButton.Waste();
			BattleSystem.instance.AllyTeam.Draw(2);
			ShinyEffect();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam.DiscardCount >= 1 && BattleSystem.instance.AllyTeam.Skills.Any() && BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1].ExtendedFind_DataName(GDEItemKeys.SkillExtended_UnknownSeed_Ex) == null)
		{
			BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_UnknownSeed_Ex));
		}
	}
}

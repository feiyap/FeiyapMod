using GameDataEditor;

namespace PItem;

public class FrozenDebt : PassiveItemBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		ShinyEffect();
		foreach (Skill item in Ins.AllyTeam.Skills_Deck)
		{
			if (item.IsDamage && item.AP == 1)
			{
				item.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_FrozenDebt_Ex));
			}
		}
	}
}

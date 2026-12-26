using GameDataEditor;

namespace EItem;

public class FrozenShuriken : EquipBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10;
		PlusStat.DeadImmune = 15;
	}

	public void BattleStart(BattleSystem Ins)
	{
		foreach (Skill item in Ins.AllyTeam.Skills_Deck)
		{
			if (item.Master == BChar && item.IsDamage && item.AP == 1)
			{
				item.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_FrozenShuriken_Ex));
			}
		}
	}
}

using GameDataEditor;

namespace EItem;

public class Dooooooom : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Damage = 20;
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Skills.Count >= 6 && BattleSystem.instance.AllyTeam.Skills[5] != null && BattleSystem.instance.AllyTeam.Skills[5].ExtendedFind_DataName(GDEItemKeys.SkillExtended_DemonHunter_Ex) == null)
		{
			BattleSystem.instance.AllyTeam.Skills[5].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_DemonHunter_Ex));
		}
	}
}

using GameDataEditor;

namespace EItem;

public class GasMask : EquipBase, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		foreach (Skill item in Ins.AllyTeam.Skills_Deck)
		{
			if (item.Master == BChar)
			{
				if (item.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || item.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || item.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || item.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
				{
					item.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_GasMast_Ex_enemyt));
				}
				if (item.MySkill.Target.Key == GDEItemKeys.s_targettype_ally || item.MySkill.Target.Key == GDEItemKeys.s_targettype_otherally || item.MySkill.Target.Key == GDEItemKeys.s_targettype_self)
				{
					item.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_GasMast_Ex_allyt));
				}
				if (item.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
				{
					item.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_GasMast_Ex_allally));
				}
			}
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.HIT_DOT = 10f;
		PlusStat.maxhp = 5;
		PlusStat.atk = 1f;
		PlusStat.reg = 1f;
	}
}

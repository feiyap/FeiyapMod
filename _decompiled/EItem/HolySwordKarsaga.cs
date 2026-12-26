using System.Collections.Generic;
using GameDataEditor;

namespace EItem;

public class HolySwordKarsaga : EquipBase, IP_TurnEnd
{
	public override void Init()
	{
		PlusStat.atk = 2f;
		PlusStat.HIT_DEBUFF = 24f;
		PlusStat.HIT_DOT = 24f;
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void TurnEnd()
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.Master == BChar && (skill.IsHeal || skill.IsDamage))
			{
				list.Add(skill);
			}
		}
		if (list.Count >= 1)
		{
			Extended_HolySwordKarsaga extended_HolySwordKarsaga = list.Random(BChar.GetRandomClass().Main).ExtendedFind<Extended_HolySwordKarsaga>();
			if (extended_HolySwordKarsaga == null)
			{
				extended_HolySwordKarsaga = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_HolySwordKarsaga_Ex) as Extended_HolySwordKarsaga;
				extended_HolySwordKarsaga.Stack = 1;
			}
			else
			{
				extended_HolySwordKarsaga.Stack++;
			}
		}
	}
}

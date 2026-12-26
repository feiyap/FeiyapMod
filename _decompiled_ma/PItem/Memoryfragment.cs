using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class Memoryfragment : PassiveItemBase, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.Master.IsLucy)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills);
		list.Remove(skill);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Master.IsLucy)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		ShinyEffect();
		if (list.Count >= 1)
		{
			list.Random(BattleRandom.PassiveItem).ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Memoryfragment_Ex));
		}
	}
}

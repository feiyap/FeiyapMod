using System.Collections.Generic;
using GameDataEditor;

namespace EItem;

public class StraightFlush : EquipBase, IP_TurnEnd, IP_BattleStart_Ones
{
	public int PerNum;

	public void BattleStart(BattleSystem Ins)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_StraightFlush, BChar);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.cri = 20f;
		PlusStat.dod = 20f;
		PlusStat.hit = 20f;
		PlusStat.DeadImmune = 20;
		PlusStat.HIT_CC = 20f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = 20f;
		PlusStat.RES_CC = 20f;
		PlusStat.RES_DEBUFF = 20f;
		PlusStat.RES_DOT = 20f;
	}

	public void TurnEnd()
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (!(skill.Master == BChar))
			{
				continue;
			}
			if (list.Count >= 5)
			{
				break;
			}
			bool flag = false;
			foreach (Skill item in list)
			{
				if (skill.MySkill.Name == item.MySkill.Name)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(skill);
			}
		}
		if (list.Count < 5)
		{
			return;
		}
		foreach (Skill item2 in list)
		{
			item2.Delete();
		}
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_StraightFlush_0, BChar, BChar.MyTeam), NotDraw: true);
	}
}

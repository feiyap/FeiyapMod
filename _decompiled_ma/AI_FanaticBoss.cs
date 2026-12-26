using System.Collections.Generic;
using GameDataEditor;

public class AI_FanaticBoss : AI
{
	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		BattleChar battleChar = new BattleChar();
		List<BattleChar> list = new List<BattleChar>();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			bool flag = false;
			if (!aliveChar.NullCheck() && aliveChar.Info != null && aliveChar.Info.Equip != null && aliveChar.Info.Equip.Count > 0)
			{
				foreach (ItemBase item in aliveChar.Info.Equip)
				{
					if (item != null && item.itemkey == GDEItemKeys.Item_Equip_Torch_FanaticBoss)
					{
						battleChar = aliveChar;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				list.Add(aliveChar);
			}
		}
		if (SelectedSkill.MySkill.KeyID == "S_FanaticBoss_1")
		{
			List<BattleChar> list2 = new List<BattleChar>();
			if (!battleChar.NullCheck())
			{
				list2.Add(battleChar);
				return list2;
			}
		}
		if (SelectedSkill.MySkill.KeyID == "S_FanaticBoss_2")
		{
			List<BattleChar> list3 = new List<BattleChar>();
			if (list != null && list.Count > 0)
			{
				list3.AddRange(list.Random(BChar.GetRandomClass().Target, 2));
				if (list3.Count > 0)
				{
					return list3;
				}
			}
		}
		if (SelectedSkill.MySkill.KeyID == "S_FanaticBoss_3")
		{
			List<BattleChar> list4 = new List<BattleChar>();
			if (list != null && list.Count > 0)
			{
				list4.AddRange(list.Random(BChar.GetRandomClass().Target, 1));
				if (list4.Count > 0)
				{
					return list4;
				}
			}
		}
		return base.TargetSelect(SelectedSkill);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		switch (ActionCount)
		{
		case 0:
			return BChar.Skills[0];
		case 1:
			if (BattleSystem.instance.TurnNum % 2 != 0)
			{
				return BChar.Skills[1];
			}
			return BChar.Skills[2];
		case 2:
			return BChar.Skills[3];
		default:
			return base.SkillSelect(ActionCount);
		}
	}
}

using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class AI_Shiranui : AI
{
	public int Phase2;

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (SelectedSkill.MySkill.KeyID == GDEItemKeys.Skill_S_Shiranui_0)
		{
			return base.TargetSelect(SelectedSkill);
		}
		Debug.Log(SelectedSkill.MySkill.KeyID);
		List<BattleChar> list = new List<BattleChar>();
		List<BattleAlly> list2 = new List<BattleAlly>();
		BattleAlly battleAlly = new BattleAlly();
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (!ally.GetStat.Vanish)
			{
				if (ally.Info.KeyData == "AllyDoll")
				{
					Debug.Log("find");
					battleAlly = ally;
				}
				else
				{
					list2.Add(ally);
				}
			}
		}
		if (SelectedSkill.MySkill.KeyID == "S_Shiranui_1" || SelectedSkill.MySkill.KeyID == "S_Shiranui_3")
		{
			BattleChar battleChar = AgrroReturn(battleAlly);
			if (battleChar != null)
			{
				list.Add(battleChar);
			}
			list.Add(battleAlly);
		}
		if (SelectedSkill.MySkill.KeyID == "S_Shiranui_2")
		{
			foreach (BattleAlly item in list2)
			{
				if (BattleSystem.IsSelect(item, SelectedSkill))
				{
					list.Add(item);
				}
			}
			list.Add(battleAlly);
		}
		return list;
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (Phase2 == 1)
		{
			if (ActionCount == 0)
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_RemoveStun, BChar);
				return BChar.Skills[0];
			}
			Phase2 = 2;
			return BChar.Skills[2];
		}
		if (BattleSystem.instance.TurnNum % 2 == 1)
		{
			switch (ActionCount)
			{
			case 0:
				return BChar.Skills[1];
			case 1:
				return BChar.Skills[3];
			}
		}
		else
		{
			switch (ActionCount)
			{
			case 0:
				return BChar.Skills[2];
			case 1:
				return BChar.Skills[3];
			}
		}
		return base.SkillSelect(ActionCount);
	}

	public IEnumerator Del(BattleChar bc)
	{
		yield return new WaitForSeconds(0.2f);
		yield return BattleSystem.instance.ForceAction(BChar.Skills[0], bc, UseButton: false, Debuff: false, Quick: true);
		yield return new WaitForSeconds(0.2f);
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (BattleSystem.instance.TurnNum == 1 && ActionCount == 0)
		{
			return 0;
		}
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Shiranui_0)
		{
			return 0;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}

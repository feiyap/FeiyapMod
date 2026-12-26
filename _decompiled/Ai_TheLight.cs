using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Ai_TheLight : AI
{
	public bool flag;

	public bool NowTurnZero;

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (SelectedSkill.MySkill.KeyID == GDEItemKeys.Skill_S_TheLight_4)
		{
			List<BattleChar> list = new List<BattleChar>();
			list.Add(BattleSystem.instance.AllyList.Find((BattleAlly a) => a.BuffFind(GDEItemKeys.Buff_TheLight_P_0)));
			if (list.Count != 0)
			{
				return list;
			}
		}
		return base.TargetSelect(SelectedSkill);
	}

	public IEnumerator HalfHP()
	{
		yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_2).Name, targetlook: true, -1);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		List<Skill> list = new List<Skill>();
		list.Add(BChar.Skills[1]);
		list.Add(BChar.Skills[2]);
		list.Add(BChar.Skills[3]);
		if (NowTurnZero)
		{
			NowTurnZero = false;
			return null;
		}
		if (Misc.NumToPer(BChar.GetStat.maxhp, BChar.HP) <= 50f && !flag)
		{
			BattleSystem.DelayInput(HalfHP());
			NowTurnZero = true;
			flag = true;
			return Skill.TempSkill(GDEItemKeys.Skill_S_TheLight_4, BChar, BChar.MyTeam);
		}
		return SkillRandomSelect(list);
	}
}

using System.Collections.Generic;
using GameDataEditor;

public class AI_TheDealer : AI
{
	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (SelectedSkill.MySkill.KeyID == GDEItemKeys.Skill_S_TheDealer_2)
		{
			BattleChar battleChar = null;
			using (List<BattleChar>.Enumerator enumerator = BattleSystem.instance.AllyTeam.AliveChars.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					BattleChar current = enumerator.Current;
					current.BuffFind(GDEItemKeys.Buff_B_TheDealer_3);
					battleChar = current;
				}
			}
			if (battleChar != null)
			{
				return new List<BattleChar> { battleChar };
			}
		}
		return base.TargetSelect(SelectedSkill);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			return ActionCount switch
			{
				0 => BChar.Skills[1], 
				1 => BChar.Skills[2], 
				_ => null, 
			};
		}
		return ActionCount switch
		{
			0 => BChar.Skills[1], 
			1 => BChar.Skills[3], 
			2 => BChar.Skills[2], 
			_ => BChar.Skills[0], 
		};
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (skill.MySkill.KeyID == "S_TheDealer_0")
		{
			return 0;
		}
		if (BattleSystem.instance.TurnNum != 1 && skill.MySkill.KeyID == BChar.Skills[1].MySkill.KeyID && OriginSpeed < 1)
		{
			return 1;
		}
		if (BattleSystem.instance.TurnNum != 1 && skill.MySkill.KeyID == BChar.Skills[2].MySkill.KeyID)
		{
			return 99;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}

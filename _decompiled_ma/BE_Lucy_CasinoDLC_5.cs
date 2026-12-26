using System.Collections;
using System.Collections.Generic;

public class BE_Lucy_CasinoDLC_5 : PassiveBase, IP_Draw, IP_TurnEnd
{
	public List<Skill> SavedSkills = new List<Skill>();

	private bool _flag = true;

	private bool flag
	{
		get
		{
			if (!_flag)
			{
				return false;
			}
			if (BattleSystem.instance != null && BattleSystem.instance.TurnNum <= 1)
			{
				return true;
			}
			return false;
		}
		set
		{
			_flag = value;
		}
	}

	public BE_Lucy_CasinoDLC_5()
	{
		_flag = true;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (flag && !NotDraw && BattleSystem.instance.BattleInitialSkillsData.Contains(Drawskill.CharinfoSkilldata) && !SavedSkills.Exists((Skill v) => v.CharinfoSkilldata.Seed == Drawskill.CharinfoSkilldata.Seed))
		{
			SavedSkills.Add(Drawskill);
		}
		yield break;
	}

	public void TurnEnd()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			flag = false;
		}
	}
}

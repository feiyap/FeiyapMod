using System.Collections;

public class S_ProgramMaster_MainP : Skill_Extended, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override bool Terms()
	{
		return false;
	}

	public IEnumerator MoveUp(Skill Temp, int Originalpos, int MoveNum)
	{
		if (MoveNum > 0 && BattleSystem.instance.AllyTeam.Skills.Remove(Temp))
		{
			yield return BattleSystem.instance.ActAfter();
			int num = Originalpos - (MoveNum + 1);
			if (num <= -1)
			{
				num = 0;
			}
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._Add(Temp, NotDraw: true, num));
		}
	}

	public IEnumerator MoveDown(Skill Temp, int Originalpos, int MoveNum)
	{
		if (MoveNum > 0 && BattleSystem.instance.AllyTeam.Skills.Remove(Temp))
		{
			yield return BattleSystem.instance.ActAfter();
			int num = Originalpos + MoveNum;
			if (num >= BattleSystem.instance.AllyTeam.Skills.Count)
			{
				num = BattleSystem.instance.AllyTeam.Skills.Count;
			}
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._Add(Temp, NotDraw: true, num));
		}
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.BasicSkill && !skill.FreeUse && skill.UsedApNum != 0 && BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a == skill) != null)
		{
			int num = 0;
			int num2 = 0;
			for (num = 0; num < BattleSystem.instance.AllyTeam.Skills.Count && BattleSystem.instance.AllyTeam.Skills[num] != skill; num++)
			{
			}
			for (num2 = 0; num2 < BattleSystem.instance.AllyTeam.Skills.Count && BattleSystem.instance.AllyTeam.Skills[num2] != MySkill; num2++)
			{
			}
			if (num2 < num)
			{
				BattleSystem.DelayInputAfter(MoveDown(MySkill, num2, skill.UsedApNum));
			}
			else if (num2 > num)
			{
				BattleSystem.DelayInputAfter(MoveUp(MySkill, num2, skill.UsedApNum));
			}
		}
	}
}

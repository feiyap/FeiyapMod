using System.Collections;
using GameDataEditor;

public class S_Lucy_15_0 : Skill_Extended
{
	public S_Lucy_15 Main;

	public override void FixedUpdate()
	{
		NotCount = false;
		base.FixedUpdate();
		try
		{
			for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count && BattleSystem.instance.AllyTeam.Skills[i] != MySkill; i++)
			{
				if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_15)
				{
					NotCount = true;
					break;
				}
			}
		}
		catch
		{
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		if (NotCount)
		{
			if (Main.MySkill.AutoDelete == 1)
			{
				BattleSystem.DelayInputAfter(Del(Main.MySkill));
			}
			else
			{
				Main.MySkill.AutoDelete--;
			}
		}
	}

	private IEnumerator Del(Skill skill)
	{
		skill.Delete();
		yield break;
	}
}

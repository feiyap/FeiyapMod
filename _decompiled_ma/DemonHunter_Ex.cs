using System.Collections;

public class DemonHunter_Ex : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -99;
		NoClone = true;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		BattleSystem.DelayInputAfter(Delete());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MySkill.UsedApNum < 0)
		{
			if (BattleSystem.instance.AllyTeam.Skills.Count >= 6 && BattleSystem.instance.AllyTeam.Skills[5] != MySkill)
			{
				SelfDestroy();
			}
			else if (BattleSystem.instance.AllyTeam.Skills.Count < 6)
			{
				SelfDestroy();
			}
		}
	}

	public IEnumerator Delete()
	{
		int num;
		for (num = 0; num < BattleSystem.instance.AllyTeam.Skills.Count; num++)
		{
			BattleSystem.instance.AllyTeam.Skills[num].Delete();
			num--;
		}
		yield return null;
	}
}

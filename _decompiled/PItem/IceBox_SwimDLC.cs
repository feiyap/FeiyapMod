namespace PItem;

public class IceBox_SwimDLC : PassiveItemBase, IP_BattleStart_Ones
{
	private int flame;

	public bool flag;

	public override void FixedUpdate()
	{
		if (!flag)
		{
			return;
		}
		flame++;
		if (flame >= 20 && flag)
		{
			base.FixedUpdate();
			flame = 0;
			if (!BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On && SkillListCheck() && BattleSystem.instance.AllyTeam.AP == 0)
			{
				flag = false;
				ShinyEffect();
				base.Deactiveitem = true;
				BattleSystem.instance.AllyTeam.AP += 5;
				BattleSystem.instance.AllyTeam.Draw(4);
			}
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		base.Deactiveitem = false;
		flag = true;
	}

	public bool SkillListCheck()
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count == 0)
		{
			return true;
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (!skill.isExcept)
			{
				return false;
			}
		}
		return true;
	}
}

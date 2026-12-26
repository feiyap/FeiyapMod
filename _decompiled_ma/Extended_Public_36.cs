using System.Collections;
using System.Collections.Generic;

public class Extended_Public_36 : Skill_Extended
{
	private int PlusAtk = 8;

	public int UseNum;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", PlusAtk.ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.GetBattleValue<BV_Public_36>() == null)
		{
			BattleSystem.instance.BattleValues.Add(new BV_Public_36());
		}
		else
		{
			SkillBasePlus.Target_BaseDMG = BattleSystem.instance.GetBattleValue<BV_Public_36>().UseNum * PlusAtk;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInput(UseNumPlus());
	}

	public IEnumerator UseNumPlus()
	{
		BattleSystem.instance.GetBattleValue<BV_Public_36>().UseNum++;
		yield return null;
	}
}

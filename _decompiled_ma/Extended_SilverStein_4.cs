using System;
using System.Collections.Generic;

public class Extended_SilverStein_4 : Skill_Extended, IP_TurnEnd
{
	public double delta
	{
		get
		{
			double num = 1.0;
			if (PlayData.TSavedata != null)
			{
				double num2 = PlayData.TSavedata.SilverStein_4_Rare;
				num = ((!(num2 > 0.0)) ? 1.0 : (1.6 - 0.22 * Math.Log(num2)));
				if (num > 1.0)
				{
					num = 1.0;
				}
				if (num < 0.15)
				{
					num = 0.15;
				}
			}
			return num;
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		SkillBasePlus.Target_BaseDMG = PlayData.TSavedata.SilverStein_4_Rare;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((double)BChar.GetStat.atk * delta)).ToString());
	}

	public void TurnEnd()
	{
		PlayData.TSavedata.SilverStein_4_Rare += (int)((double)BChar.GetStat.atk * delta);
		SkillBasePlus.Target_BaseDMG = PlayData.TSavedata.SilverStein_4_Rare;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseDMG = PlayData.TSavedata.SilverStein_4_Rare;
		PlayData.TSavedata.SilverStein_4_Rare /= 2;
	}
}

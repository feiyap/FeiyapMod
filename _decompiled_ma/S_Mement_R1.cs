using System.Collections.Generic;

public class S_Mement_R1 : Skill_Extended
{
	private int Damage
	{
		get
		{
			if (BattleSystem.instance == null)
			{
				return 0;
			}
			return 0 + BattleSystem.instance.AllyTeam.Skills.Count * (int)(BChar.GetStat.atk * 0.4f) + BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count * (int)(BChar.GetStat.atk * 0.22f);
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.4f)).ToString()).Replace("&b", ((int)(BChar.GetStat.atk * 0.22f)).ToString())
			.Replace("&c", Damage.ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillBasePlusPreview.Target_BaseDMG = Damage;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseDMG = Damage;
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills.FindAll((Skill i) => i != MySkill));
		if (list.Count > 0)
		{
			list[list.Count - 1].Delete();
		}
	}
}

using System.Collections.Generic;

namespace PItem;

public class Maskofthesun : PassiveItemBase, IP_TurnEnd, IP_BattleEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		base.Stack = 0;
	}

	public void TurnEnd()
	{
		base.Stack++;
		if (base.Stack < 2)
		{
			return;
		}
		ShinyEffect();
		base.Stack = 0;
		List<Skill> list = new List<Skill>();
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (!skill2.Master.IsLucyNoC && !skill2.MySkill.Rare)
			{
				list.Add(skill2);
			}
		}
		if (list.Count >= 1)
		{
			Skill skill = list.Random(BattleRandom.PassiveItem).CloneSkill(Perfect: true);
			BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(skill.Master, skill, Debuff: false, Quick: false, UseButton: false));
		}
	}

	public void BattleEnd()
	{
		base.Stack = 0;
	}
}

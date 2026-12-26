using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using PItem;

public class S_Sunset : Skill_Extended
{
	public Sunset item;

	public override IEnumerator DrawAction()
	{
		BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(BattleSystem.instance.AllyTeam.LucyChar, MySkill));
		yield break;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw();
		Skill skill = Skill.TempSkill("S_Sunset_0", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BattleSystem.instance.AllyTeam.LucyChar, skill, Debuff: false, Quick: true, UseButton: false));
	}

	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance != null)
		{
			Item_Passive item_Passive = PlayData.Passive.Find((Item_Passive p) => p.MyData.Key == GDEItemKeys.Item_Passive_Sunset);
			if (item_Passive != null)
			{
				item = item_Passive.ItemScript as Sunset;
			}
		}
	}
}

using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class ShiranuiDLC_Relic : PassiveItemBase, IP_PlayerTurn
{
	private List<string> list = new List<string>();

	private List<string> LIST = new List<string>
	{
		GDEItemKeys.Skill_S_Shiranui_Bonus_1_Relic,
		GDEItemKeys.Skill_S_Shiranui_Bonus_2_Relic,
		GDEItemKeys.Skill_S_Shiranui_Bonus_3_Relic
	};

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		Buff buff = BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_Shiranui_DLC_Relic, BattleSystem.instance.AllyTeam.LucyAlly);
		if (buff.StackNum == 4)
		{
			GetBonusCard();
			buff.SelfDestroy();
		}
	}

	public void GetBonusCard()
	{
		if (list == null)
		{
			list = new List<string>();
		}
		if (list.Count == 0)
		{
			list.AddRange(LIST);
		}
		string text = list.Random(BattleSystem.instance.AllyTeam.LucyAlly.GetRandomClass().Main);
		list.Remove(text);
		Skill skill = Skill.TempSkill(text, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
		skill.AutoDelete = 2;
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}
}

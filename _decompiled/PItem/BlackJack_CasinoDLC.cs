using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class BlackJack_CasinoDLC : PassiveItemBase, IP_Discard, IP_BattleEnd
{
	private int trigger_time;

	public void BattleEnd()
	{
		base.Stack = 0;
		trigger_time = 0;
		base.Deactiveitem = false;
	}

	public void Discard(bool Click, Skill skill, bool HandFullWaste)
	{
		if (trigger_time >= 2)
		{
			return;
		}
		base.Stack++;
		if (base.Stack != 6)
		{
			return;
		}
		base.Stack = 0;
		trigger_time++;
		int num = -1;
		if (trigger_time == 1 && BattleSystem.instance.AllyTeam.AliveChars.Count >= 3)
		{
			num = 2;
		}
		else if (trigger_time == 2 && BattleSystem.instance.AllyTeam.AliveChars.Count >= 4)
		{
			num = 3;
		}
		if (num > 0)
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item in PlayData.ALLRARESKILLLIST)
			{
				if (item.User == BattleSystem.instance.AllyTeam.AliveChars[num].Info.KeyData && !item.NoDrop)
				{
					list.Add(item);
				}
			}
			Skill skill2 = Skill.TempSkill(list.Random(BattleSystem.instance.AllyTeam.AliveChars[num].GetRandomClass().Main).Key, BattleSystem.instance.AllyTeam.AliveChars[num], BattleSystem.instance.AllyTeam.AliveChars[num].MyTeam);
			BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BattleSystem.instance.AllyTeam.AliveChars[num], skill2, Debuff: false, Quick: false, UseButton: false));
			ShinyEffect();
		}
		if (trigger_time >= 2)
		{
			base.Deactiveitem = true;
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}

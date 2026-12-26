using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

namespace PItem;

public class BlueRose : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 3)
		{
			ShinyEffect();
			List<Skill> list = new List<Skill>();
			List<GDESkillData> list2 = new List<GDESkillData>();
			list2.AddRange(PlayData.ALLRARESKILLLIST_ONLYUNLOCKCHARACTER.Random(BattleRandom.PassiveItem, BattleSystem.instance.AllyTeam.AliveChars.Count));
			for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
			{
				list.Add(Skill.TempSkill(list2[i].KeyID, BattleSystem.instance.AllyTeam.AliveChars[i], BattleSystem.instance.AllyTeam));
			}
			base.Deactiveitem = true;
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
		}
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}

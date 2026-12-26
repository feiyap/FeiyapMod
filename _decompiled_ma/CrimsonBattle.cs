using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class CrimsonBattle : PassiveBase, IP_Draw, IP_BattleStart_Ones, IP_BattleEndOutBattle
{
	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (Drawskill.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
		{
			yield return new WaitForSecondsRealtime(0.5f);
			Drawskill.Except();
			List<Skill> list = new List<Skill>();
			List<GDESkillData> characterSkillNoOverLap = PlayData.GetCharacterSkillNoOverLap(Drawskill.Master.Info, Rare: false);
			int num = 2;
			for (int i = 0; i < num; i++)
			{
				GDESkillData gDESkillData = characterSkillNoOverLap.Random(BattleRandom.CrimsonDraw);
				characterSkillNoOverLap.Remove(gDESkillData);
				list.Add(Skill.TempSkill(gDESkillData.Key, Drawskill.Master, Drawskill.Master.MyTeam).CloneSkill());
			}
			BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
		}
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill.CloneSkill(Perfect: true), NotDraw: true);
	}

	public void BattleStart(BattleSystem Ins)
	{
		switch (RandomManager.RandomInt(RandomClassKey.CrimsonBattle, 0, 4))
		{
		case 0:
			BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
			break;
		case 1:
			BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Dinner));
			break;
		case 2:
			BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedWing));
			break;
		case 3:
			BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHerb));
			break;
		}
	}

	public void BattleEndOutBattle()
	{
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (item.Incapacitated)
			{
				item.Incapacitated = false;
				item.Hp = 1;
			}
			item.HealHP((int)((float)item.get_stat.maxhp * 0.25f), view: true);
		}
	}
}

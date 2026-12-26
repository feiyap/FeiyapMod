using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

namespace PItem;

public class CuteComputer : PassiveItemBase, IP_PlayerTurn, IP_DrawNumChange
{
	public void DrawNumChange(int DrawNum, out int OutNum)
	{
		if (BattleSystem.instance.TurnNum == 0)
		{
			OutNum = DrawNum - 2;
		}
		else
		{
			OutNum = DrawNum;
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			ShinyEffect();
			BattleSystem.DelayDialogueInput(LucySkillAdd());
			BattleSystem.DelayDialogueInput(LucySkillAdd());
			base.Deactiveitem = true;
		}
	}

	public List<Skill> ReturnLucyDrawCard(int returnNum = 3)
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		list2.AddRange(CharStatV4.AllAvailableLucyDrawSkill);
		for (int i = 0; i < returnNum; i++)
		{
			GDESkillData gDESkillData = list2.Random(BattleSystem.instance.AllyTeam.LucyAlly.GetRandomClass().Main);
			list2.Remove(gDESkillData);
			if (!SaveManager.IsUnlock(gDESkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(gDESkillData.Key);
			}
			list.Add(Skill.TempSkill(gDESkillData.Key, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
		}
		return list;
	}

	private IEnumerator LucySkillAdd()
	{
		List<Skill> list = ReturnLucyDrawCard();
		foreach (Skill item in list)
		{
			item.isExcept = true;
			item.Master = BattleSystem.instance.AllyTeam.LucyChar;
			item.MyTeam = BattleSystem.instance.AllyTeam;
		}
		SkillButton.SkillClickDel skillClickDel = SkillAdd;
		yield return BattleSystem.I_OtherSkillSelect(list, skillClickDel, ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect);
	}

	private void SkillAdd(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}

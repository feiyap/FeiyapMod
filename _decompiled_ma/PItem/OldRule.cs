using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace PItem;

public class OldRule : PassiveItemBase, PassiveItem_EnableItem, IP_CampPartySelect
{
	private int num;

	private bool Use
	{
		get
		{
			if (MyItem.UseStackNum > 0)
			{
				return true;
			}
			return false;
		}
		set
		{
			if (value)
			{
				MyItem.UseStackNum++;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		NoBattleRelic = true;
		MyItem.IsUseStack = true;
		MyItem.HideStackNum = true;
	}

	public void EnableItem()
	{
		MyItem.HideStackNum = true;
		if (PlayData.TSavedata.Party.Count == 4 && !Use)
		{
			Use = true;
			num = 2;
			FieldSystem.DelayInput(ShowSkill());
		}
	}

	private IEnumerator ShowSkill()
	{
		while (UIManager.NowActiveUI != null)
		{
			yield return new WaitForSecondsRealtime(0.1f);
		}
		List<Skill> list = new List<Skill>();
		List<BattleAlly> battleallys = PlayData.Battleallys;
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			List<GDESkillData> list2 = new List<GDESkillData>();
			list2.AddRange(PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: false));
			foreach (GDESkillData item in list2)
			{
				list.Add(Skill.TempSkill(item.KeyID, battleallys[i], PlayData.TempBattleTeam));
			}
		}
		SelectSkillList.NewSelectSkillList(back: false, string.Format(ScriptLocalization.System_SkillSelect.OldRuleEffect, num), list, SkillAdd, ManaView: true, HideButtonView: false, IsShowMySkill: true);
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		num--;
		Mybutton.Myskill.Master.Info.SkillAdd(Mybutton.Myskill.MySkill);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
		if (num > 0)
		{
			FieldSystem.DelayInput(ShowSkill());
		}
	}

	public void CampPartySelect()
	{
		MyItem.HideStackNum = true;
		if (PlayData.TSavedata.Party.Count == 4 && !Use)
		{
			Use = true;
			num = 2;
			FieldSystem.DelayInput(ShowSkill());
		}
	}
}

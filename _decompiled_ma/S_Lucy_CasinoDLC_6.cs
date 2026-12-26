using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Lucy_CasinoDLC_6 : Skill_Extended
{
	private readonly List<string> LIST = new List<string>
	{
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_1,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_2,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_3,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_4,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_5,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_6
	};

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<string> list = new List<string>();
		list.AddRange(LIST);
		Skill item = Skill.TempSkill(list.Random(BChar.GetRandomClass().Main), MySkill.Master, MySkill.Master.MyTeam);
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(new List<Skill> { item }, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.DelayInput(Co_DelayDel(Mybutton));
	}

	private IEnumerator Co_DelayDel(SkillButton Mybutton)
	{
		bool flag = false;
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_6)
		{
			flag = true;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_1 || flag)
		{
			yield return BattleSystem.instance.AllyTeam._Draw(2);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_2 || flag)
		{
			BattleSystem.instance.AllyTeam.AP += 2;
			if (flag)
			{
				yield return new WaitForSeconds(1f);
			}
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_3 || flag)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < PlayData.TSavedata.Passive_Itembase.Count; i++)
			{
				if (PlayData.TSavedata.Passive_Itembase[i] != null)
				{
					list.Add(PlayData.TSavedata.Passive_Itembase[i].itemkey);
				}
			}
			if (!CharacterSkinData.SteamDLCCheck(2780000u))
			{
				list.AddRange(CharacterSkinData.SwimDLCItemKeyList);
			}
			if (!CharacterSkinData.SteamDLCCheck(3193720u))
			{
				list.AddRange(CharacterSkinData.CasinoDLCItemKeyList);
			}
			new List<ItemBase>();
			List<ItemBase> list2 = new List<ItemBase>();
			list2.AddRange(PlayData.GetPassive_NoOverlap(3, list, Duplicatepossible: true, combateffectonly: true, LockDrop: true));
			list2.ForEach(delegate(ItemBase v)
			{
				v.IsBattleTempItem = true;
			});
			SelectItemUI se = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
			se.Init(list2, ShowRelic);
			yield return new WaitUntil(() => se == null);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_4 || flag)
		{
			BattleSystem.DelayInputAfter(Effect());
		}
		if (!(Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_6_5 || flag))
		{
			yield break;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(BattleSystem.instance.AllyTeam.LucyChar, 10f, Cri: false);
		}
		if (flag)
		{
			yield return new WaitForSeconds(1f);
		}
	}

	private void ShowRelic(ItemBase item)
	{
		item.IsBattleTempItem = true;
		PlayData.TSavedata.Passive_Itembase.Add(item);
		BattleSystem.DelayInputAfter(After(item));
	}

	private IEnumerator After(ItemBase item)
	{
		yield return new WaitForFixedUpdate();
		Skill skill = BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata);
		if (skill == null)
		{
			skill = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata);
			if (skill != null)
			{
				BattleSystem.instance.AllyTeam.Skills_Deck.Remove(skill);
			}
		}
		else
		{
			BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(skill);
		}
		yield return new WaitForFixedUpdate();
		if (item is Item_Passive && (item as Item_Passive).ItemScript is IP_BattleStart_Ones iP_BattleStart_Ones)
		{
			iP_BattleStart_Ones.BattleStart(BattleSystem.instance);
		}
	}

	private IEnumerator Effect()
	{
		Skill temp = BattleSystem.instance.BattleLogs.getLastSkill(isHandLogs: true, OnlyThisTurn: false, (BattleLog log) => log.WhoUse.Info.Ally && log.isUsedinHand, (Skill skill2) => !skill2.FreeUse && skill2.CharinfoSkilldata != MySkill.CharinfoSkilldata);
		if (temp != null)
		{
			List<Skill> list = BattleSystem.instance.BattleLogs.getLastSkillList(8, isLogHand: false, OnlyThisTurn: false, (BattleLog log) => log.WhoUse.Info.Ally && log.isUsedinHand).FindAll((Skill i) => i.FreeUse);
			if (list.Count < 8 || list.Any((Skill i) => i.MySkill.KeyID != temp.MySkill.KeyID))
			{
				Skill skill = temp.CloneSkill(Perfect: true, temp.Master);
				skill.FreeUse = true;
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.SkillRandomUseIenum(temp.Master, skill, Debuff: false, Quick: false, UseButton: false));
			}
		}
	}
}

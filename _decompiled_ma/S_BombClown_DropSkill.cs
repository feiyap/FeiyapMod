using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_BombClown_DropSkill : Skill_Extended
{
	private int sel_AP = -1;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)BChar.GetStat.atk).ToString());
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_1, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_2, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_3plus, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	private void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_0)
		{
			sel_AP = 0;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_1)
		{
			sel_AP = 1;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_2)
		{
			sel_AP = 2;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_3plus)
		{
			sel_AP = 3;
		}
		BattleSystem.DelayInput(Del2());
	}

	private IEnumerator Del2()
	{
		yield return new WaitForFixedUpdate();
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		List<Skill> skills2 = new List<Skill>();
		for (int i = 0; i < 1 && list.Count > i; i++)
		{
			skills2.Add(list[i]);
		}
		if (skills2.Count == 0)
		{
			yield return null;
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills2, Del3, ScriptLocalization.System_SkillSelect.Next1SKillView));
	}

	private void Del3(SkillButton Mybutton)
	{
		if (sel_AP == -1)
		{
			return;
		}
		bool flag = false;
		if (sel_AP == 3)
		{
			if (Mybutton.Myskill.AP >= 3)
			{
				flag = true;
			}
		}
		else if (Mybutton.Myskill.AP == sel_AP)
		{
			flag = true;
		}
		if (flag)
		{
			BattleSystem.instance.AllyTeam.Draw();
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill, BChar, BChar.MyTeam);
			skill.PlusHit = true;
			skill.FreeUse = true;
			BattleSystem.DelayInput(Shuffle());
			BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(skill.Master, skill, Debuff: false, Quick: true, UseButton: false));
		}
	}

	public IEnumerator Shuffle()
	{
		BChar.MyTeam.ShuffleDeck();
		yield return null;
	}

	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			MasterAudio.PlaySound("BombClown_Allkill");
		}
		else
		{
			MasterAudio.PlaySound("BombClown_1");
		}
	}
}

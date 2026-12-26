using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Ilya_8_Rare : SkillExtedned_IlyaP, IP_DamageChange
{
	public int Num;

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.FreeUse = true;
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Ilya_8_0)
		{
			if (BattleSystem.instance.EnemyList.Count >= 1)
			{
				BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Ilya_4_T, BChar, hide: false, 10);
			}
			BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_Ilya_8_lucy, BChar);
		}
		if (!(Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Ilya_8_1))
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		list.AddRange(MySkill.Master.MyTeam.Skills);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].CharinfoSkilldata == MySkill.CharinfoSkilldata)
			{
				list.RemoveAt(i);
				break;
			}
		}
		if (list.Count == 1)
		{
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillButton, ScriptLocalization.System_SkillSelect.WasteSkill, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
		}
		else
		{
			if (list.Count < 2)
			{
				return;
			}
			List<Skill> list2 = new List<Skill>();
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].CharinfoSkilldata == MySkill.CharinfoSkilldata)
				{
					list.RemoveAt(j);
					break;
				}
			}
			if (list.Count >= 1)
			{
				list2.Add(list[0]);
			}
			list.Clear();
			list.AddRange(MySkill.Master.MyTeam.Skills);
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].CharinfoSkilldata == MySkill.CharinfoSkilldata)
				{
					list.RemoveAt(k);
					break;
				}
			}
			if (list.Count >= 1)
			{
				list.RemoveAt(0);
				if (list.Count >= 1)
				{
					list2.Add(list[list.Count - 1]);
				}
			}
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, SkillButton, ScriptLocalization.System_SkillSelect.WasteSkill, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
		}
	}

	public IEnumerator Waste(SkillButton Mybutton)
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == Mybutton.Myskill)
			{
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
				BattleSystem.instance.AllyTeam.Skills[i].Delete();
				break;
			}
		}
		yield return null;
	}

	public void SkillButton(SkillButton Mybutton)
	{
		BattleSystem.DelayInput(Waste(Mybutton));
	}

	public override void IlyaWaste()
	{
		base.IlyaWaste();
		BattleSystem.DelayInput(Draw());
	}

	public IEnumerator Draw()
	{
		if (!MySkill.isExcept)
		{
			if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata) == null)
			{
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._ForceDrawList(MySkill.CharinfoSkilldata, null, Force: true));
			}
		}
		else if (BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata) != null)
		{
			BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata));
		}
		else if (BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata) != null)
		{
			BattleSystem.instance.AllyTeam.Skills_Deck.Remove(BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata));
		}
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Ilya_8_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Ilya_8_1, MySkill.Master, MySkill.Master.MyTeam));
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
		yield return null;
	}

	public override void Init()
	{
		base.Init();
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.35f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		if (Char is BattleEnemy && Char.Info.EnemyCate != GDEItemKeys.EnemyCategory_ECategory_TrialEnemy && MySkill.AP >= 3)
		{
			if ((Char as BattleEnemy).Boss)
			{
				if (40f >= Misc.NumToPer(Char.GetStat.maxhp, Char.HP))
				{
					EffectView.TextOutSimple(Char, ScriptLocalization.CharText_Ilya.Kill);
				}
			}
			else if (90f >= Misc.NumToPer(Char.GetStat.maxhp, Char.HP))
			{
				EffectView.TextOutSimple(Char, ScriptLocalization.CharText_Ilya.Kill);
			}
		}
		base.Special_PointerEnter(Char);
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
	}

	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (View)
		{
			return Damage;
		}
		if (Target is BattleEnemy && Target.Info.EnemyCate != GDEItemKeys.EnemyCategory_ECategory_TrialEnemy && MySkill.UsedApNum >= 3 && !MySkill.FreeUse && !MySkill.PlusHit)
		{
			if ((Target as BattleEnemy).Boss)
			{
				if (40f >= Misc.NumToPer(Target.GetStat.maxhp, Target.HP))
				{
					Target.HPToZero();
					if (BChar.Info.KeyData == GDEItemKeys.Character_Ilya)
					{
						BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), BChar.Info.GetData.Text_Character[0]));
					}
					return 0;
				}
			}
			else if (90f >= Misc.NumToPer(Target.GetStat.maxhp, Target.HP))
			{
				Target.HPToZero();
				if (BChar.Info.KeyData == GDEItemKeys.Character_Ilya)
				{
					BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), BChar.Info.GetData.Text_Character[0]));
				}
				return 0;
			}
		}
		return Damage;
	}
}

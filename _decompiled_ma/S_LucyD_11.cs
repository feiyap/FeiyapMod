using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_LucyD_11 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyD_11_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyD_11_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_11_0)
		{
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
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(BattleSystem.instance.AllyTeam.Skills_Deck, Del2, ScriptLocalization.System_SkillSelect.DrawSkill));
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_11_1)
		{
			BattleSystem.instance.AllyTeam.Draw(2);
		}
	}

	public void Del2(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.Draw(Mybutton.Myskill);
		BattleSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(BattleSystem.instance.AllyTeam.Skills_Deck, Del3, ScriptLocalization.System_SkillSelect.DrawSkill));
		yield return null;
	}

	public void Del3(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.Draw(Mybutton.Myskill);
		BattleSystem.DelayInput(Delay2());
	}

	public IEnumerator Delay2()
	{
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count != 0)
		{
			List<Skill> list = new List<Skill>();
			list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck.Random(BChar.GetRandomClass().Main, 2));
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del4, ScriptLocalization.System_SkillSelect.Roll));
		}
		yield return null;
	}

	public void Del4(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
	}
}

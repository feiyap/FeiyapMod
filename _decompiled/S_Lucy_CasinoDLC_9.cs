using System.Collections.Generic;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;

public class S_Lucy_CasinoDLC_9 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.User == Targets[0].Info.KeyData)
			{
				list2.Add(item);
			}
		}
		foreach (GDESkillData item2 in list2)
		{
			if (item2 != null && !item2.KeyID.IsNullOrEmpty())
			{
				Skill skill = Skill.TempSkill(item2.KeyID, Targets[0], BattleSystem.instance.AllyTeam).CloneSkill();
				skill.isExcept = true;
				list.Add(skill);
			}
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
		List<GDESkillData> list3 = new List<GDESkillData>();
		foreach (GDESkillData item3 in PlayData.ALLSKILLLIST)
		{
			if (item3 != null && item3.User == "LucyDraw" && item3.LucyPartyDraw == Targets[0].Info.KeyData && !item3.NoDrop && item3.KeyID != SkillD.MySkill.KeyID)
			{
				list3.Add(item3);
			}
		}
		if (list3.Count > 0)
		{
			Skill skill2 = Skill.TempSkill(list3.Random(BChar.GetRandomClass().Main).KeyID, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
			BattleSystem.instance.AllyTeam.Add(skill2, NotDraw: true);
		}
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}

using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Trisha_9 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData i in PlayData.ALLRARESKILLLIST)
		{
			if (BChar.MyTeam.AliveChars.Find((BattleChar a) => a != BChar && a.Info.KeyData == i.User) != null && i.Category.Key != GDEItemKeys.SkillCategory_LucySkill && i.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && !i.NoDrop && !i.Lock)
			{
				list.Add(i);
			}
		}
		List<Skill> list2 = new List<Skill>();
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			List<GDESkillData> list3 = new List<GDESkillData>();
			foreach (GDESkillData item2 in list)
			{
				if (item2.User == aliveChar.Info.KeyData)
				{
					list3.Add(item2);
				}
			}
			if (list3.Count != 0)
			{
				Skill item = Skill.TempSkill(list3.Random(BChar.GetRandomClass().Main).KeyID, BChar, BChar.MyTeam);
				list2.Add(item);
			}
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}

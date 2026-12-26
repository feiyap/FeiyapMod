using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class B_S3_Pope_0_T : Buff, IP_Awake, IP_DebuffResist
{
	public void Awake()
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.User == BChar.Info.KeyData && !item.Disposable && item.Effect_Target.DMG_Per >= 1 && item.UseAp >= 1)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			list.Add(new GDESkillData(GDEItemKeys.Skill_S_DefultSkill_0));
		}
		Skill skill = Skill.TempSkill(list.Random(BChar.GetRandomClass().Main).Key, BChar, BChar.MyTeam);
		skill.FreeUse = true;
		skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Pope_Ex_0));
		BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: true, Quick: false));
	}

	public void Resist()
	{
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		for (int i = 0; i < BattleSystem.instance.CastSkills.Count; i++)
		{
			if (BattleSystem.instance.CastSkills[i].skill.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0_2") != null)
			{
				BattleSystem.instance.ActWindow.CastingWaste(BattleSystem.instance.CastSkills[i]);
				BattleSystem.instance.CastSkills.RemoveAt(i);
			}
		}
		yield break;
	}
}

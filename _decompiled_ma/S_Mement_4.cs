using System.Collections.Generic;
using GameDataEditor;

public class S_Mement_4 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		new List<Skill>();
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData i in PlayData.ALLSKILLLIST)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == i.User) != null && !i.Disposable && i.Effect_Target.DMG_Per >= 1)
			{
				list.Add(i);
			}
		}
		Skill skill = Skill.TempSkill(list.Random(BChar.GetRandomClass().Main).KeyID, BChar, BChar.MyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		skill.isExcept = true;
		skill._AP = 1;
		Skill_Extended skill_Extended = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Mement_4_Ex);
		skill.ExtendedAdd_Battle(skill_Extended);
		BuffTag buffTag = new BuffTag();
		buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_Mement_P_S);
		buffTag.User = BChar;
		skill_Extended.SelfBuff.Add(buffTag);
	}
}

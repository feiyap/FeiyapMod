using System.Collections.Generic;
using GameDataEditor;

public class S_Lian_8 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		new List<Skill>();
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if ((item.User == Targets[0].Info.KeyData || item.Category.Key == GDEItemKeys.SkillCategory_PublicSkill) && !item.Disposable && (item.Effect_Target.DMG_Base >= 1 || item.Effect_Target.DMG_Per >= 1))
			{
				list.Add(item);
				if (item.User == Targets[0].Info.KeyData)
				{
					list.Add(item);
				}
			}
		}
		Skill skill = Skill.TempSkill(list.Random(BChar.GetRandomClass().Main).KeyID, BChar, BChar.MyTeam);
		skill.isExcept = true;
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		List<Buff> buffs = Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true);
		if (buffs.Count != 0)
		{
			buffs = BattleTeam.Shuffle(buffs);
			Buff buff = buffs.Random(BChar.GetRandomClass().Main);
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.TargetBuff = new List<BuffTag>();
			BuffTag buffTag = new BuffTag();
			buffTag.User = BChar;
			buffTag.PlusTagPer = 300;
			buffTag.BuffData = buff.BuffData;
			skill.ExtendedAdd(skill_Extended);
			for (int i = 0; i < buff.StackNum; i++)
			{
				skill_Extended.TargetBuff.Add(buffTag.Clone());
			}
			buff.SelfDestroy();
		}
	}
}

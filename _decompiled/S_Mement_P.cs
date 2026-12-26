using System.Collections.Generic;
using GameDataEditor;

public class S_Mement_P : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		MySkill.isExcept = false;
		MySkill.Disposable = false;
		foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
		{
			allExtended.Disposable = false;
		}
		if (MySkill.AP == 1 && !MySkill.FreeUse)
		{
			if (SelfBuff.Count == 0)
			{
				BuffTag buffTag = new BuffTag();
				buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_Mement_P_S);
				buffTag.User = BChar;
				SelfBuff.Add(buffTag);
			}
		}
		else if (SelfBuff.Count == 1)
		{
			SelfBuff.RemoveAt(0);
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		FixedUpdate();
		base.SkillUseSingle(SkillD, Targets);
		MySkill.isExcept = false;
		MySkill.Disposable = false;
		foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
		{
			allExtended.Disposable = false;
		}
	}
}

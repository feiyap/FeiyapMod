using System.Collections.Generic;
using GameDataEditor;

public class S_Torch_Bonus : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public override void Init()
	{
		base.Init();
		if (SaveManager.Difficalty != 2)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
		}
	}
}

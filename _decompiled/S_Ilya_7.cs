using System.Collections.Generic;
using GameDataEditor;

public class S_Ilya_7 : SkillExtedned_IlyaP
{
	public override void IlyaWaste()
	{
		base.IlyaWaste();
		BChar.BuffAdd(GDEItemKeys.Buff_B_Ilya_7_T, BChar);
	}

	public override void SkillTargetSingle(List<Skill> Targets)
	{
		Targets[0].Delete();
		base.SkillTargetSingle(Targets);
	}
}

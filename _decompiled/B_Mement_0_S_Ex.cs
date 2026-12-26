using System.Collections.Generic;
using GameDataEditor;

public class B_Mement_0_S_Ex : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		BuffTag buffTag = new BuffTag();
		buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_Mement_0_T);
		buffTag.User = BChar;
		TargetBuff = new List<BuffTag>();
		TargetBuff.Add(buffTag);
	}
}

using System.Collections.Generic;
using GameDataEditor;

public class Extended_GasMask_allyTarget : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		BuffTag buffTag = new BuffTag();
		buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_Joey_T_1);
		buffTag.User = BChar;
		TargetBuff = new List<BuffTag>();
		TargetBuff.Add(buffTag);
	}
}

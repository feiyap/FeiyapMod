using GameDataEditor;

public class S_FanaticBoss_Summon_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		if (SaveManager.Difficalty == 2)
		{
			TargetBuff.Clear();
			BuffTag buffTag = new BuffTag();
			buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_FanaticBoss_3_T);
			buffTag.User = BChar;
			TargetBuff.Add(buffTag);
			BuffTag buffTag2 = new BuffTag();
			buffTag2.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_FanaticBoss_3_T_1);
			buffTag2.User = BChar;
			TargetBuff.Add(buffTag2);
		}
	}
}

using GameDataEditor;

public class B_Ballon_P : B_BoomBallon_P
{
	public override void BallonInit()
	{
		EnableKey = GDEItemKeys.Skill_S_Ballon_1;
		UseBuff = GDEItemKeys.Buff_B_Ballon_P_0;
	}
}

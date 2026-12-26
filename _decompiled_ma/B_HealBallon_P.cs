using GameDataEditor;

public class B_HealBallon_P : B_BoomBallon_P
{
	public override void BallonInit()
	{
		EnableKey = GDEItemKeys.Skill_S_HealBallon_1;
		UseBuff = GDEItemKeys.Buff_B_HealBallon_P_0;
	}
}

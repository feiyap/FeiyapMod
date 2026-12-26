using GameDataEditor;

public class B_RemoveStun : Buff, IP_Awake
{
	public void Awake()
	{
		BChar.BuffRemove(GDEItemKeys.Buff_B_Common_Rest, ForceRemove: true);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = 500f;
	}
}

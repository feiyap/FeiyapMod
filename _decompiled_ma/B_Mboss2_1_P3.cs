using GameDataEditor;

public class B_Mboss2_1_P3 : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		base.PlusDamageTick = 0;
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Mboss2_1_P2))
		{
			base.PlusDamageTick = 10;
		}
	}
}

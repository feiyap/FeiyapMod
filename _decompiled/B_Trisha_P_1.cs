using GameDataEditor;

public class B_Trisha_P_1 : Buff
{
	public override void Init()
	{
		base.Init();
		if (base.StackNum < 5)
		{
			return;
		}
		SelfDestroy();
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.BuffAdd(GDEItemKeys.Buff_B_Trisha_P_0, BChar);
		}
	}

	public override void FixedUpdate()
	{
		if (BChar.Info.Passive is P_Trisha && (BChar.Info.Passive as P_Trisha).IsShadow)
		{
			SelfDestroy();
		}
	}
}

using GameDataEditor;

public class B_LBossFirst_Summons_CC : Buff
{
	private BattleChar Target;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Target == null && BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Summons_0))
		{
			Target = (BChar.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_Summons_0) as B_LBossFirst_Summons_0).MainTarget;
		}
		if (Target != null && !Target.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Summons_CC_Taget))
		{
			Target.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Summons_CC_Taget, BChar);
		}
	}
}

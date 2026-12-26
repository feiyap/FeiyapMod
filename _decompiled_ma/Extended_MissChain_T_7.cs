using GameDataEditor;

public class Extended_MissChain_T_7 : MissChainPBase
{
	public override void FireOn()
	{
		SkillBuffAdd(GDEItemKeys.Buff_B_MissChain_S_7, target: false);
		SkillBuffAdd(GDEItemKeys.Buff_B_MissChain_S_7, target: false);
	}

	public override void FireOff()
	{
		SelfBuff.Clear();
	}
}

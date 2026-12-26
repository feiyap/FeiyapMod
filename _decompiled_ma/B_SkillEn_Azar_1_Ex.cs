using GameDataEditor;

public class B_SkillEn_Azar_1_Ex : BuffSkillExHand
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		APChange = 0;
		if (MySkill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Azar_Ex_0) != null)
		{
			APChange = -1;
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		if (MySkill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Azar_Ex_0) != null)
		{
			MainBuff.SelfDestroy();
		}
	}
}

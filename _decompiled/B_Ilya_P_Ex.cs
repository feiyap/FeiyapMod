using GameDataEditor;

public class B_Ilya_P_Ex : BuffSkillExHand
{
	public override void Init()
	{
		base.Init();
		if (!MyChar.IsLucy && MyChar.KeyData != GDEItemKeys.Character_Ilya)
		{
			APChange = -1;
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		if (APChange != 0)
		{
			MainBuff.SelfDestroy();
		}
		base.SkillUseHand(Target);
	}
}

using GameDataEditor;

public class B_S1_Carpenterdoll_P : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = 25 * (base.StackNum - 1);
	}

	public void SKillUseHand_Team(Skill skill)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_S1_Carpenterdoll_P, BChar);
	}
}

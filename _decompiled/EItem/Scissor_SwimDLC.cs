using GameDataEditor;

namespace EItem;

public class Scissor_SwimDLC : EquipBase, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = 1f;
		PlusStat.reg = 1f;
		PlusStat.dod = 5f;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_SizzDLCEquip, BChar);
	}
}

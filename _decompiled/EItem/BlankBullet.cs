using GameDataEditor;

namespace EItem;

public class BlankBullet : EquipBase, IP_BattleStart_Ones, IP_SkillUseHand_Team
{
	public bool IsUse;

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 18;
		PlusPerStat.Heal = 18;
		PlusStat.RES_CC = 15f;
		PlusStat.RES_DOT = 15f;
		PlusStat.HIT_DOT = 15f;
	}

	public void BattleStart(BattleSystem Ins)
	{
		IsUse = false;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master == BChar && !IsUse && skill.UsedApNum >= 1)
		{
			for (int i = 0; i < skill.UsedApNum; i++)
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_BlankBullet, BChar);
			}
			if (BChar.BuffFind(GDEItemKeys.Buff_B_BlankBullet) && BChar.BuffReturn(GDEItemKeys.Buff_B_BlankBullet).StackNum >= 8)
			{
				IsUse = true;
			}
		}
	}
}

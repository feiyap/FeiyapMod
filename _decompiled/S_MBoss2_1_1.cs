using System.Collections.Generic;
using GameDataEditor;

public class S_MBoss2_1_1 : Skill_Extended, IP_TargetAI
{
	public override void Init()
	{
		base.Init();
		PlusSkillStat.cri = 0f;
		PlusSkillStat.HIT_CC = 0f;
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		B_MBoss2_1_P b_MBoss2_1_P = BChar.BuffReturn(GDEItemKeys.Buff_B_MBoss2_1_P) as B_MBoss2_1_P;
		if (b_MBoss2_1_P.FirstBuff != null)
		{
			list.Add(b_MBoss2_1_P.FirstBuff);
			return list;
		}
		return null;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		PlusSkillStat.cri = 0f;
		PlusSkillStat.HIT_CC = 0f;
		if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Mboss2_1_P2))
		{
			PlusSkillStat.cri = 110f;
			if (SaveManager.Difficalty == 2)
			{
				PlusSkillStat.HIT_CC = 300f;
			}
		}
	}
}

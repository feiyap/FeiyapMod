using GameDataEditor;

public class B_LBossFirst_Summons_CountUp_Ex : BuffSkillExHand
{
	public override void Init()
	{
		base.Init();
		if (!(MySkill.MySkill.KeyID == GDEItemKeys.Skill_S_LbossFirst_NextPhase_Lucy) && !(MySkill.MySkill.KeyID == GDEItemKeys.Skill_S_LbossFirst_NextPhase_LucyP2) && !(MySkill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack))
		{
			Counting = 1;
		}
	}
}

using GameDataEditor;

public class AI_LBossFirst_OnlyDefeat : AI
{
	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_OnlyDefeat_CutDown)
		{
			return 1;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}

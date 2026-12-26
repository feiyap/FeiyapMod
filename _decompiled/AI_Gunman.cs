using GameDataEditor;

public class AI_Gunman : AI
{
	public int Phase = 1;

	public override Skill SkillSelect(int ActionCount)
	{
		if (Phase == 2)
		{
			if (ActionCount == 0)
			{
				if (SaveManager.NowData.storydata.Gunman == 0)
				{
					(BChar.MyComponent as C_Gunman).Dialogues[1].Activate();
					SaveManager.NowData.storydata.Gunman++;
				}
				BChar.BuffAdd(GDEItemKeys.Buff_B_RemoveStun, BChar);
				return Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_2, BChar, BChar.MyTeam);
			}
			return null;
		}
		if (ActionCount == 0)
		{
			return BChar.Skills[1];
		}
		return BChar.Skills[0];
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Gunman_2)
		{
			return 1;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}

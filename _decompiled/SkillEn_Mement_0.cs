using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_Mement_0 : Skill_Extended, IP_SkillUse_PlayerTeam_SkillExOnly
{
	public int Stack;

	public override void Init()
	{
		base.Init();
		Stack = 0;
		APChange = 0;
		OnePassive = true;
	}

	public void SkillUsePlayer_SkillEx(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_Mement_P)
		{
			Stack++;
			if (Stack >= 3)
			{
				APChange--;
				Stack = 0;
			}
			BuffIconStackNum = Stack;
		}
	}
}

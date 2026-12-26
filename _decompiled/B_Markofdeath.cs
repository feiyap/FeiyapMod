using System.Collections;
using GameDataEditor;

public class B_Markofdeath : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_B_Markofdeath_Ex) as BuffSkillExHand;
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.IsDamage || AddedSkill.IsHeal)
		{
			return true;
		}
		return false;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		BattleSystem.DelayInput(Delete());
	}

	public IEnumerator Delete()
	{
		SelfDestroy();
		yield return null;
	}
}

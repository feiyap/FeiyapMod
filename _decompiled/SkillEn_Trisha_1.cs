using GameDataEditor;

public class SkillEn_Trisha_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP <= 1)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Trisha_P_0))
		{
			BattleSystem.DelayInput(BattleSystem.instance.Wait(0.4f));
			Skill skill = MySkill.CloneSkill(Perfect: true, BChar);
			skill.ExtendedDelete(base.Name);
			if (Target != null)
			{
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, Target, UseButton: false, Debuff: false, Quick: true));
			}
			else
			{
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, null, UseButton: false, Debuff: false, Quick: true));
			}
		}
	}
}

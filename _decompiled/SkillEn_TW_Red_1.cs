using GameDataEditor;

public class SkillEn_TW_Red_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.Master.Info.KeyData == GDEItemKeys.Character_TW_Blue)
		{
			return false;
		}
		return base.CanSkillEnforce(MainSkill);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a == MySkill) != null && !MySkill.IsNowCasting)
		{
			APChange = 3;
		}
		else
		{
			APChange = 0;
		}
	}

	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance != null)
		{
			FixedUpdate();
		}
	}
}

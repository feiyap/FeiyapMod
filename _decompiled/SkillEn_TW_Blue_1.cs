using System.Linq;
using GameDataEditor;

public class SkillEn_TW_Blue_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.Master.Info.KeyData == GDEItemKeys.Character_TW_Red)
		{
			return false;
		}
		return base.CanSkillEnforce(MainSkill);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if ((BattleSystem.instance.AllyTeam.Skills_Deck.Any((Skill a) => a == MySkill) || BattleSystem.instance.AllyTeam.Skills_UsedDeck.Any((Skill a) => a == MySkill)) && !MySkill.IsNowCasting)
		{
			APChange = 2;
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

using GameDataEditor;

public class Trisha_8_Ex : Skill_Extended
{
	public int DeckNum = 2;

	public int UsedDeckToDeckNumOrigin;

	public bool MainInit;

	public BattleChar User;

	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", ((int)(User.GetStat.atk * 0.4f)).ToString()).Replace("&b", DeckNum.ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		DeckNum = UsedDeckToDeckNumOrigin + 3 - BattleSystem.instance.AllyTeam.UsedDeckToDeckNum;
		BuffIconStackNum = DeckNum;
		if (User == null || User.IsDead)
		{
			SelfDestroy();
		}
	}

	public override void TurnUpdate()
	{
		base.TurnUpdate();
		SelfDestroy();
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void HandInit()
	{
		base.HandInit();
		if (BChar.MyTeam.Skills.Find((Skill a) => a != MySkill && a.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Trisha_8_Ex) != null) != null)
		{
			SelfDestroy();
		}
		if (!MainInit)
		{
			MainInit = true;
			UsedDeckToDeckNumOrigin = BattleSystem.instance.AllyTeam.UsedDeckToDeckNum;
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		if (User != null && BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Trisha_8_0, User, User.MyTeam);
			skill.FreeUse = true;
			User.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
			BattleSystem.instance.AllyTeam.Draw(DrawInput);
			SelfDestroy();
		}
	}

	public void DrawInput(Skill skill)
	{
		if (DeckNum > 0)
		{
			Trisha_8_Ex trisha_8_Ex = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Trisha_8_Ex) as Trisha_8_Ex;
			trisha_8_Ex.User = User;
			trisha_8_Ex.UsedDeckToDeckNumOrigin = UsedDeckToDeckNumOrigin;
			trisha_8_Ex.MainInit = MainInit;
			skill.ExtendedAdd(trisha_8_Ex);
		}
	}
}

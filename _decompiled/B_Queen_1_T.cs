using GameDataEditor;

public class B_Queen_1_T : Buff, IP_Dead, IP_DebuffResist
{
	public override void BuffStat()
	{
		if (View)
		{
			PlusStat.def = -(int)(BChar.GetStat.reg * 0.85f);
		}
		else if (base.Usestate_F != null)
		{
			PlusStat.def = -(int)(base.Usestate_F.GetStat.reg * 0.85f);
		}
		PlusStat.crihit = 5;
	}

	public void Dead()
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Queen_1, base.Usestate_F, base.Usestate_F.MyTeam), NotDraw: true);
	}

	public override void DestroyByTurn()
	{
		BattleSystem.instance.AllyTeam.Skills_Deck.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Queen_1, base.Usestate_F, base.Usestate_F.MyTeam));
		base.DestroyByTurn();
	}

	public void Resist()
	{
		if (!BChar.IsDead)
		{
			BattleSystem.instance.AllyTeam.Skills_UsedDeck.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Queen_1, base.Usestate_F, base.Usestate_F.MyTeam));
		}
	}
}

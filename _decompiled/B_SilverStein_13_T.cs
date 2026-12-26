using GameDataEditor;

public class B_SilverStein_13_T : Buff, IP_DamageChange_Hit_sumoperation, IP_DeadAfter
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((float)(int)base.Usestate_L.GetStat.atk * 0.2f).ToString());
	}

	public void DamageChange_Hit_sumoperation(Skill SkillD, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (SkillD.PlusHit || SkillD.ExtendedFind("Lian_Ex_Counter") != null)
		{
			PlusDamage = (int)(base.Usestate_L.GetStat.atk * 0.2f);
		}
	}

	public void DeadAfter()
	{
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			if (item.MySkill.KeyID == GDEItemKeys.Skill_S_SilverStein_13)
			{
				BattleSystem.instance.AllyTeam.ForceDrawF(item);
				return;
			}
		}
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item2.MySkill.KeyID == GDEItemKeys.Skill_S_SilverStein_13)
			{
				BattleSystem.instance.AllyTeam.ForceDrawF(item2);
				break;
			}
		}
	}
}

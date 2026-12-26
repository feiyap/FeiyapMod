using GameDataEditor;

public class B_TheLight_P_0 : Buff, IP_Dead, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		BuffData.Tick = new GDESkillEffectData(GDEItemKeys.SkillEffect_SE_TheLight_P_1_TBT);
		if (SaveManager.Difficalty == 2)
		{
			BuffData.Tick.DMG_Base = 10;
		}
		else
		{
			BuffData.Tick.DMG_Base = 0;
		}
	}

	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.CantHeal = true;
	}

	public void Dead()
	{
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally != BChar && ally.BuffFind(GDEItemKeys.Buff_TheLight_P_0))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_TheLight_P_0, BChar);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		bool flag = false;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_TheLight_P_0_1))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.Master == BChar && skill.MySkill.KeyID != GDEItemKeys.Skill_S_S_TheLight_P_1 && skill.ExtendedFind("SkillExtended_TheLight_P") == null)
			{
				skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_TheLight_Ex_P));
			}
		}
	}

	public void Turn1()
	{
		if (BChar.MyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == GDEItemKeys.Skill_S_S_TheLight_P_1) == null)
		{
			BChar.MyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S_TheLight_P_1, BChar, BChar.MyTeam), NotDraw: true);
		}
	}
}

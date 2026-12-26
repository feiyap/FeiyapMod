using System.Collections;
using GameDataEditor;

public class P_LucyC : Passive_Char, IP_WaitButton, IP_BattleEnd, IP_Draw
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void UseWaitButton()
	{
		if (!(BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_B_LucyC_5_S)) == null))
		{
			return;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Overload = 0;
		}
	}

	public void BattleEnd()
	{
		if (BChar.Info.Incapacitated)
		{
			BChar.Info.Incapacitated = false;
			BChar.Info.Hp = 0;
			BChar.Info.HealHP((int)((float)BChar.Info.get_stat.maxhp * 0.2f), view: true);
		}
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_B_LucyC_5_S)) == null && !NotDraw && !Drawskill.Master.IsLucy)
		{
			LucyC_P_Ex lucyC_P_Ex = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_LucyC_P_Ex) as LucyC_P_Ex;
			lucyC_P_Ex.User = BChar;
			Drawskill.ExtendedAdd(lucyC_P_Ex);
		}
		yield return null;
	}
}

using System.Collections;

public class B_Leryn_6 : Buff, IP_Draw
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_L.GetStat.reg * 0.6f)).ToString());
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count <= 5)
		{
			BChar.Damage(BChar, (int)(base.Usestate_L.GetStat.reg * 0.6f), Cri: false);
		}
		yield return null;
	}
}

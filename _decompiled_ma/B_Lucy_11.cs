using System.Collections;

public class B_Lucy_11 : Buff, IP_Draw
{
	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!NotDraw && !Drawskill.Master.IsDead && BattleSystem.instance.AllyTeam.AP < BattleSystem.instance.AllyTeam.MAXAP)
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
		yield return null;
	}
}

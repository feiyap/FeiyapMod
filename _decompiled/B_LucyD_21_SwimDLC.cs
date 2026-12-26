using System.Collections;
using UnityEngine;

public class B_LucyD_21_SwimDLC : Buff, IP_PlayerTurn, IP_Awake, IP_Draw
{
	public void Awake()
	{
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			skill.ExtendedAdd(new Ex_LucyD_21());
		}
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		yield return new WaitForFixedUpdate();
		Drawskill.ExtendedAdd(new Ex_LucyD_21());
	}

	public override void Init()
	{
		base.Init();
		NoShowTimeNum_Tooltip = true;
		OnePassive = true;
	}

	public void Turn()
	{
		BattleSystem.instance.AllyTeam.AP += 2;
		SelfDestroy();
	}
}

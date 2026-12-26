using System.Collections;

namespace PItem;

public class Meteorite : PassiveItemBase, IP_Draw, IP_TurnEnd, IP_BattleStart_UIOnBefore
{
	public bool Turnb;

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		Turnb = false;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!NotDraw && !Turnb)
		{
			if (Drawskill.AP >= 3)
			{
				Drawskill._AP = 0;
				BattleSystem.instance.AllyTeam.Draw();
				ShinyEffect();
			}
			Turnb = true;
		}
		yield return null;
	}

	public void TurnEnd()
	{
		Turnb = false;
	}
}

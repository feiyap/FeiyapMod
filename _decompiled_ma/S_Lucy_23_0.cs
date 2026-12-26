using System.Collections;
using UnityEngine;

public class S_Lucy_23_0 : Skill_Extended
{
	public override IEnumerator DrawAction()
	{
		yield return new WaitForFixedUpdate();
		if (MySkill.AP > 0)
		{
			APChange = -MySkill.AP;
		}
		BattleExtended = false;
		yield return new WaitForFixedUpdate();
	}
}

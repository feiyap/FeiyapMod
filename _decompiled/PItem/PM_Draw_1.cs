using System.Collections;

namespace PItem;

public class PM_Draw_1 : PassiveItemBase, IP_Draw
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		base.Stack = 0;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!NotDraw)
		{
			base.Stack++;
			if (base.Stack >= 4)
			{
				BattleSystem.instance.AllyTeam.Draw();
				base.Stack = 0;
				ShinyEffect();
			}
		}
		yield return null;
	}
}

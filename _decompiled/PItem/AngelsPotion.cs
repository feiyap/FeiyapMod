using System.Collections;
using System.Collections.Generic;

namespace PItem;

public class AngelsPotion : PassiveItemBase, IP_Draw, IP_BattleEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!NotDraw)
		{
			MyItem.UseStackNum++;
		}
		if (MyItem.UseStackNum >= 13)
		{
			foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
			{
				List<Buff> buffs = aliveChar.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true);
				if (buffs != null && buffs.Count > 0)
				{
					buffs.Random(BattleRandom.PassiveItem).SelfDestroy();
				}
			}
			ShinyEffect();
			MyItem.UseStackNum = 0;
		}
		yield return null;
	}

	public void BattleEnd()
	{
		MyItem.UseStackNum = 0;
	}
}

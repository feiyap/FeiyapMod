using System.Collections.Generic;
using GameDataEditor;

public class B_ShadowPriest_1_T : Buff, IP_Dead
{
	public void Dead()
	{
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BChar.MyTeam.AliveChars);
		list.Remove(BChar);
		if (list.Count != 0)
		{
			for (int i = 0; i < base.StackNum; i++)
			{
				list.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_1_T, base.Usestate_L, hide: false, 500, debuffnonuser: false, StackInfo[i].RemainTime);
			}
		}
	}
}

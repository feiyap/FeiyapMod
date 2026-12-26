using System.Collections.Generic;
using GameDataEditor;

public class B_ShadowPriest_11_T : Buff, IP_Dead
{
	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = 10f;
		PlusStat.RES_DOT = -15f;
		PlusStat.dod = -5f;
		PlusStat.cri = -5f;
	}

	public void Dead()
	{
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BChar.MyTeam.AliveChars);
		list.Remove(BChar);
		if (list.Count != 0)
		{
			BattleChar battleChar = list.Random(BChar.GetRandomClass().Main);
			for (int i = 0; i < base.StackNum; i++)
			{
				battleChar.BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_11_T, base.Usestate_L, hide: false, 500, debuffnonuser: false, StackInfo[i].RemainTime);
			}
		}
	}
}

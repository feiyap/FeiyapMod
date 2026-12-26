using GameDataEditor;

public class LucyC_P_Ex2 : LucyC_P_Ex
{
	public override void HandInit()
	{
		if (!Inited)
		{
			Inited = true;
			foreach (BattleChar item in BattleSystem.instance.GetGlobalChar())
			{
				if (item.BuffFind(GDEItemKeys.Buff_B_LucyC_7_T))
				{
					item.Damage(User, (int)(User.GetStat.atk * 0.4f), Cri: false, Pain: true);
				}
			}
		}
		base.HandInit();
	}
}

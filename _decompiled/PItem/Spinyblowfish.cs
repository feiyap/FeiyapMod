using System.Collections.Generic;

namespace PItem;

public class Spinyblowfish : PassiveItemBase, IP_DamageCriCheck
{
	public void DamageCriCheck(BattleChar Hit, BattleChar User, int Dmg, ref bool Cri, bool Pain, bool NOEFFECT = false)
	{
		if (!Pain || User.MyTeam != BattleSystem.instance.AllyTeam || Hit.Info.Ally)
		{
			return;
		}
		float num = 0f;
		if (User.Dummy)
		{
			List<Buff> buffs = Hit.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false);
			if (buffs != null && buffs.Count != 0)
			{
				foreach (Buff item in buffs)
				{
					if (num < item.Usestate_L.GetStat.cri)
					{
						num = item.Usestate_L.GetStat.cri;
					}
				}
			}
			else
			{
				foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
				{
					if (num < @char.GetStat.cri)
					{
						num = @char.GetStat.cri;
					}
				}
			}
		}
		else
		{
			num = User.GetStat.cri;
		}
		if (RandomManager.RandomPer(User.GetRandomClass().DamageCri, 100, (int)(num + (float)Hit.GetStat.crihit)))
		{
			ShinyEffect();
			Cri = true;
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}

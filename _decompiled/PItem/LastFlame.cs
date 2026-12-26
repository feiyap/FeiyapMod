using GameDataEditor;
using UnityEngine;

namespace PItem;

public class LastFlame : PassiveItemBase, IP_DamageTake
{
	public override void Init()
	{
		base.Init();
		PlusStat.DeadImmune = 33;
		MyItem.IsUseStack = true;
		MyItem.UseStackNum = 1;
		NoActiveBattleend = true;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_LastFlame) != null && PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_LastFlame).UseStackNum > 0 && Target.BuffFind(GDEItemKeys.Buff_B_Neardeath))
		{
			PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_LastFlame).UseStackNum = 0;
			ShinyEffect();
			Target.Heal(Target, Mathf.Abs(Target.HP) + Dmg + 10, Cri: false, Force: true);
			base.Deactiveitem = true;
		}
	}
}

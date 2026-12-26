using System.Collections.Generic;
using GameDataEditor;

public class Extended_transformatin : Extended_PotionIdentify
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].Info.Ally)
		{
			for (int i = 0; i < Targets[0].Info.Equip.Count; i++)
			{
				if (Targets[0].Info.Equip[i] != null)
				{
					ItemBase item = ItemBase.GetItem(PlayData.GetEquipRandom(Misc.RandomDropToClass(new GDERandomDropData(GDEItemKeys.RandomDrop_RD_CombineEquip))));
					if (Targets[0].Info.Equip.Find((ItemBase a) => a != null && a.itemkey == item.itemkey) == null)
					{
						Targets[0].Info.Equip[i] = ItemBase.GetItem(PlayData.GetEquipRandom(Targets[0].Info.Equip[i].ItemClassNum));
					}
				}
			}
		}
		else
		{
			Targets[0].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 250);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}

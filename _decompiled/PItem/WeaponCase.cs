using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class WeaponCase : PassiveItemBase, IP_BattleStart_Ones, IP_BattleEnd, IP_SomeOneDead
{
	private List<string> except = new List<string> { GDEItemKeys.Item_Equip_Sunmoonstarcurse };

	private Dictionary<Character, Item_Equip> list = new Dictionary<Character, Item_Equip>();

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		NoBattleRelic = true;
	}

	public void BattleEnd()
	{
		foreach (Character key in list.Keys)
		{
			key.Equip.Remove(list[key]);
		}
		list.Clear();
	}

	public void BattleStart(BattleSystem Ins)
	{
		ShinyEffect();
		list.Clear();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count; i++)
		{
			BattleChar battleChar = BattleSystem.instance.AllyTeam.AliveChars_Vanish[i];
			Item_Equip item_Equip = (Item_Equip)ItemBase.GetItem(PlayData.GetEquipRandom(RandomManager.RandomInt(BattleRandom.PassiveItem, 0, 2), Duplicatepossible: false, except));
			item_Equip.ItemScript.PlusPerStat = PerStat.Statmultiplication(item_Equip.ItemScript.PlusPerStat, 0.5f);
			item_Equip.ItemScript.PlusStat = Stat.Statmultiplication(item_Equip.ItemScript.PlusStat, 0.5f);
			item_Equip.ItemScript.PlusStat.spd = 0;
			item_Equip.IsBattleTempItem = true;
			list.Add(battleChar.Info, item_Equip);
			battleChar.Info.Equip.Add(item_Equip);
		}
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		if (DeadChar.Info.Ally && list.ContainsKey(DeadChar.Info))
		{
			DeadChar.Info.Equip.Remove(list[DeadChar.Info]);
			list.Remove(DeadChar.Info);
		}
	}
}

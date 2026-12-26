using System.Collections.Generic;
using UnityEngine;

public class REE_CursedBox : MonoBehaviour, ITEM_USE
{
	public InventoryManager MainInven;

	public bool flag;

	public void ItemUse(ItemObject select)
	{
		if (!flag)
		{
			flag = true;
			InventoryManager.Reward(select.Item);
		}
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
	}

	private void Start()
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3)));
		list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3)));
		list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3)));
		MainInven.CreateInven(list);
	}

	private void Update()
	{
	}
}

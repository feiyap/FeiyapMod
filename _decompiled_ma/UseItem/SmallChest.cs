using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace UseItem;

public class SmallChest : UseitemBase
{
	private List<string> skill_id = new List<string> { "S_SmallChest_Effect_2", "S_SmallChest_Effect_3", "S_SmallChest_Effect_4", "S_SmallChest_Effect_5" };

	public override bool Use()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			MasterAudio.PlaySound("DoorOpen");
			UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
			{
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom()
			});
			FieldSystem.instance.EffectDelays.Enqueue(Del());
			return true;
		}
		EffectView.SimpleTextout(FieldSystem.instance.TopWindow.transform, ScriptLocalization.UI_RandomEventUI.NeedKey);
		return false;
	}

	private IEnumerator Del()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		while (UIManager.NowActiveUI != null)
		{
			yield return new WaitForSecondsRealtime(0.2f);
		}
		BattleChar input = new BattleChar();
		List<Skill> list = new List<Skill>();
		foreach (string item in skill_id)
		{
			list.Add(Skill.TempSkill(item, input));
		}
		SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_SkillSelect.EffectSelect, list, ItemAdd, ManaView: false, HideButtonView: false);
	}

	public void ItemAdd(SkillButton Mybutton)
	{
		FieldSystem.instance.EffectDelays.Enqueue(Del1(Mybutton.Myskill.MySkill.KeyID));
	}

	private IEnumerator Del1(string keyid)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		while (UIManager.NowActiveUI != null)
		{
			yield return new WaitForSecondsRealtime(0.2f);
		}
		if (keyid == skill_id[0])
		{
			UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
			{
				ItemBase.GetItem(PlayData.GetEquipRandom(3)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3))
			});
		}
		if (keyid == skill_id[1])
		{
			InventoryManager.Reward(ItemBase.GetItem(PlayData.GetEquipRandom(4)));
		}
		if (keyid == skill_id[2])
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
		}
		if (keyid == skill_id[3])
		{
			if (PlayData.TSavedata.IdentifyItems.Find((string x) => x == GDEItemKeys.Item_Scroll_Scroll_Enchant) == null)
			{
				PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Enchant);
			}
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Scroll_Scroll_Enchant, 4));
		}
	}
}

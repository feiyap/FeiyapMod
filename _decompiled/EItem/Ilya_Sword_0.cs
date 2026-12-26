using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class Ilya_Sword_0 : EquipBase, IP_EquipItem, IP_DragEquip
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = 1f;
		PlusStat.cri = 33f;
	}

	public IEnumerator ItemEquip(Item_Equip equip)
	{
		yield return new WaitForFixedUpdate();
		if (MyChar != null)
		{
			if (MyChar.Equip.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Equip_Ilya_Sword_1) != null)
			{
				PlusStat.cri = 80f;
			}
			else
			{
				PlusStat.cri = 33f;
			}
		}
	}

	public IEnumerator DragEquip(Item_Equip equip)
	{
		yield return new WaitForFixedUpdate();
		if (MyChar != null)
		{
			if (MyChar.Equip.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Equip_Ilya_Sword_1) != null)
			{
				PlusStat.cri = 80f;
			}
			else
			{
				PlusStat.cri = 33f;
			}
		}
	}
}

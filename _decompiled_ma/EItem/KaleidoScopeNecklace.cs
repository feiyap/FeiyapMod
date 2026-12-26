using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class KaleidoScopeNecklace : EquipBase, IP_EquipItem, IP_DragEquip
{
	public IEnumerator DragEquip(Item_Equip equip)
	{
		yield return new WaitForFixedUpdate();
		if (MyChar != null && equip == MyItem)
		{
			PlusStat.dod = 0f;
			PlusStat.cri = 0f;
			PlusStat.maxhp = 0;
			PlusStat.HEALTaken = 0f;
			PlusStat.reg = 0f;
			PlusStat.HIT_DOT = 0f;
			PlusStat.HIT_CC = 0f;
			PlusStat.HIT_DEBUFF = 0f;
		}
	}

	public override void Init()
	{
		base.Init();
	}

	public IEnumerator ItemEquip(Item_Equip equip)
	{
		yield return null;
		if (MyChar != null && equip == MyItem)
		{
			float num = 0f;
			float num2 = 0f;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			float num6 = 0f;
			float num7 = 0f;
			float num8 = 0f;
			if (Misc.IsFemale(MyChar.KeyData))
			{
				num += 12f;
				num2 += -4f;
			}
			else if (MyChar.KeyData == GDEItemKeys.Character_Phoenix)
			{
				num = 12f;
				num2 = 8f;
			}
			else
			{
				num += -6f;
				num2 += 8f;
			}
			if (MyChar.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
			{
				num2 += 11f;
			}
			else if (MyChar.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
			{
				num3 += 6;
				num4 += 15;
			}
			else if (MyChar.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
			{
				num5 += 2;
				num6 += 10f;
				num7 += 10f;
				num8 += 10f;
			}
			PlusStat.dod = num;
			PlusStat.cri = num2;
			PlusStat.maxhp = num3;
			PlusStat.HEALTaken = num4;
			PlusStat.reg = num5;
			PlusStat.HIT_DOT = num6;
			PlusStat.HIT_CC = num7;
			PlusStat.HIT_DEBUFF = num8;
		}
	}
}

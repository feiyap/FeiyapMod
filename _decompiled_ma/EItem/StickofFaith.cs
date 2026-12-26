using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class StickofFaith : EquipBase, IP_EquipItem, IP_DragEquip, IP_BattleStart_Ones
{
	private bool flag;

	public override void Init()
	{
		if (!flag)
		{
			flag = true;
			Checked();
			PlusStat.maxhp = 2;
		}
	}

	public IEnumerator ItemEquip(Item_Equip equip)
	{
		yield return new WaitForFixedUpdate();
		Checked();
	}

	public IEnumerator DragEquip(Item_Equip equip)
	{
		yield return new WaitForFixedUpdate();
		Checked();
	}

	private void Checked()
	{
		if (MyChar != null && MyChar.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			PlusStat.atk = 6f;
			PlusStat.reg = -3f;
		}
		else
		{
			PlusStat.reg = 6f;
			PlusStat.atk = -3f;
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		Checked();
	}
}

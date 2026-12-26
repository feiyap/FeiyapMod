using GameDataEditor;
using UnityEngine;

public class B_CursedMob_1 : B_CursedMob
{
	private bool flag;

	public override void FixedUpdate()
	{
		if (!flag)
		{
			(BChar as BattleEnemy).CharObject.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
		}
	}

	public override void Init()
	{
		PlusPerStat.MaxHP += 60;
		base.Init();
		BChar.Info.Name = "<color=red>" + new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_CursedMob_1).Name + " " + BChar.Info.Name + "</color>";
	}

	public override void Uncurse()
	{
		base.Uncurse();
		(BChar as BattleEnemy).CharObject.transform.localScale = new Vector3(1f, 1f, 1f);
		flag = true;
	}
}

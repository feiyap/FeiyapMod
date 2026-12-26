using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_TorchEffect : Buff
{
	private int num = -20;

	public BattleChar Main;

	private string temp;

	private bool healflag;

	public override void Init()
	{
		base.Init();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_TorchShield, BChar);
		}
	}

	public override void BuffStat()
	{
		PlusStat.DMGTaken = -20f;
		base.BuffStat();
	}

	public void CodeUpdate()
	{
		if (Main.NullCheck() || BChar.NullCheck())
		{
			SelfDestroy();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Main.NullCheck() || BChar.NullCheck())
		{
			SelfDestroy();
		}
	}

	public override string DescExtended()
	{
		if (!Main.NullCheck())
		{
			temp = Main.Info.Name;
		}
		return base.DescExtended().Replace("&a", temp).Replace("&b", num.ToString());
	}

	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealedChar == BChar && HealNum >= 3 && !healflag)
		{
			healflag = true;
			BattleSystem.DelayInput(HealSpred((int)((float)HealNum * 0.33f)));
			BattleSystem.DelayInput(HealDone());
		}
	}

	public IEnumerator HealSpred(int healnum)
	{
		foreach (BattleChar item in BattleSystem.instance.AllyTeam.AliveChar_GetInstance())
		{
			if (item != BChar)
			{
				item.Heal(BChar, healnum, Cri: false);
				yield return new WaitForSecondsRealtime(0.1f);
			}
		}
	}

	public IEnumerator HealDone()
	{
		healflag = false;
		yield return null;
	}
}

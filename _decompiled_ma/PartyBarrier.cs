using System.Collections.Generic;
using System.Linq;

public class PartyBarrier
{
	private int _BarrierHP;

	private int _SaveBarrierHP;

	public List<BattleChar> Target = new List<BattleChar>();

	public int SaveDamage;

	public bool Ally;

	public BattleChar HowAttackBarrierLastEnemy;

	public int BarrierHP
	{
		get
		{
			int num = _BarrierHP;
			if (BattleSystem.instance != null)
			{
				foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
				{
					foreach (Buff buff in aliveChar.Buffs)
					{
						num += buff.PartyBarrierHP;
					}
				}
				if (num > 0)
				{
					BattleSystem.instance.PartyBarrierText.text = num.ToString();
					BattleSystem.instance.PartyBarrierAni.SetBool("Trigger", value: true);
				}
				else
				{
					BattleSystem.instance.PartyBarrierText.text = "";
					BattleSystem.instance.PartyBarrierAni.SetBool("Trigger", value: false);
				}
			}
			_SaveBarrierHP = num;
			return num;
		}
		set
		{
			_BarrierHP = value;
			if (_BarrierHP < 0)
			{
				_BarrierHP = 0;
			}
			BarrierTextUpadte();
		}
	}

	public int GetBarrierHPOnly()
	{
		return _SaveBarrierHP;
	}

	public void BarrierTextUpadte()
	{
		int barrierHP = BarrierHP;
		if (barrierHP > 0)
		{
			BattleSystem.instance.PartyBarrierText.text = barrierHP.ToString();
			BattleSystem.instance.PartyBarrierAni.SetBool("Trigger", value: true);
		}
		else
		{
			BattleSystem.instance.PartyBarrierText.text = "";
			BattleSystem.instance.PartyBarrierAni.SetBool("Trigger", value: false);
		}
	}

	public void TakeDamage(int Damage)
	{
		if (!Ally || Damage <= 0)
		{
			return;
		}
		foreach (IP_PartybarrierDamage item in BattleSystem.instance.IReturn<IP_PartybarrierDamage>())
		{
			item?.PartybarrierDamage(Damage);
		}
		int num = Damage;
		List<Buff> list = new List<Buff>();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			foreach (Buff buff in aliveChar.Buffs)
			{
				if (buff.PartyBarrierHP >= 1)
				{
					list.Add(buff);
				}
			}
		}
		if (list.Count >= 2)
		{
			list = list.OrderBy((Buff a) => a.LifeTime).ToList();
		}
		foreach (Buff item2 in list)
		{
			item2.PartyBarrierHP -= num;
			num = 0;
			if (item2.PartyBarrierHP < 0)
			{
				num = -item2.PartyBarrierHP;
				item2.PartyBarrierHP = 0;
			}
		}
		_BarrierHP -= num;
		if (_BarrierHP < 0)
		{
			int num2 = -_BarrierHP;
			_BarrierHP = 0;
			foreach (BattleChar item3 in Target)
			{
				item3.OnlyDamage(num2 / Target.Count, Weak: false, IgnoreHealPro: false, BattleSystem.instance.EnemyTeam.DummyChar);
			}
		}
		Target.Clear();
		SaveDamage = 0;
		BarrierTextUpadte();
	}
}

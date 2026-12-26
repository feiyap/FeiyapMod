using System.Xml.Serialization;

public class P_Tw_Blue : Passive_Char, IP_Dead, IP_ItemUse, IP_DamageTakeFinalOnlyHP
{
	[XmlIgnore]
	public P_Tw_Red red;

	public bool deadcheck;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Dead()
	{
		if (red != null && !deadcheck)
		{
			deadcheck = true;
			red.deadcheck = true;
			if (!red.BChar.BuffFind("B_ProgramMaster2_NotDead"))
			{
				red.BChar.Dead();
			}
		}
	}

	public override void FixedUpdate()
	{
		deadcheck = false;
		base.FixedUpdate();
		if (red != null)
		{
			return;
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (item != MyChar && item.Passive is P_Tw_Red)
			{
				red = item.Passive as P_Tw_Red;
			}
		}
	}

	public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
	{
		if (BChar.HP <= 0 && Dmg >= 1 && !resist && red != null && red.BChar.HP >= 1)
		{
			resist = true;
			int num = Dmg / 2;
			if (num == 0)
			{
				num = 1;
			}
			red.BChar.Damage(User, num, Cri: false, Pain: true);
		}
	}

	public void ItemUse(UseitemBase itembase)
	{
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (PlayData.TSavedata.Party[i].Passive is P_Tw_Red)
			{
				itembase.Effect(PlayData.TSavedata.Party[i]);
			}
		}
	}
}

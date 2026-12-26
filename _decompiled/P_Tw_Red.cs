using System.Xml.Serialization;

public class P_Tw_Red : Passive_Char, IP_Dead, IP_ItemUse, IP_DamageTakeFinalOnlyHP
{
	[XmlIgnore]
	public P_Tw_Blue blue;

	public bool deadcheck;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void FixedUpdate()
	{
		deadcheck = false;
		base.FixedUpdate();
		if (blue != null)
		{
			return;
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (item != MyChar && item.Passive is P_Tw_Blue)
			{
				blue = item.Passive as P_Tw_Blue;
			}
		}
	}

	public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
	{
		if (BChar.HP <= 0 && Dmg >= 1 && !resist && blue != null && blue.BChar.HP >= 1)
		{
			resist = true;
			int num = Dmg / 2;
			if (num == 0)
			{
				num = 1;
			}
			blue.BChar.Damage(User, num, Cri: false, Pain: true);
		}
	}

	public void Dead()
	{
		if (blue != null && !deadcheck)
		{
			deadcheck = true;
			blue.deadcheck = true;
			if (!blue.BChar.BuffFind("B_ProgramMaster2_NotDead"))
			{
				blue.BChar.Dead();
			}
		}
	}

	public void ItemUse(UseitemBase itembase)
	{
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (PlayData.TSavedata.Party[i].Passive is P_Tw_Blue)
			{
				itembase.Effect(PlayData.TSavedata.Party[i]);
			}
		}
	}
}

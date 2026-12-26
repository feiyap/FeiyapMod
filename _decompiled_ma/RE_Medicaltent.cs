using GameDataEditor;

public class RE_Medicaltent : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		FieldAllyTargetOn(FieldTargetClickDel);
	}

	public void FieldTargetClickDel(AllyWindow Ally)
	{
		if (!Ally.Info.Incapacitated)
		{
			return;
		}
		if (Ally.Info.KeyData == GDEItemKeys.Character_TW_Blue || Ally.Info.KeyData == GDEItemKeys.Character_TW_Red)
		{
			PlayData.TSavedata.Party[0].Incapacitated = false;
			if (PlayData.TSavedata.Party[0].Hp <= 0)
			{
				PlayData.TSavedata.Party[0].Hp = 0;
			}
			PlayData.TSavedata.Party[0].HealHP(3, view: true);
			PlayData.TSavedata.Party[1].Incapacitated = false;
			if (PlayData.TSavedata.Party[1].Hp <= 0)
			{
				PlayData.TSavedata.Party[1].Hp = 0;
			}
			PlayData.TSavedata.Party[1].HealHP(3, view: true);
		}
		else
		{
			Ally.Info.Incapacitated = false;
			if (Ally.Info.Hp <= 0)
			{
				Ally.Info.Hp = 0;
			}
			Ally.Info.HealHP(3, view: true);
		}
		EventDisable(MainData.OrderStrings[0]);
	}

	public override void UseButton2()
	{
		base.UseButton2();
		FieldAllyTargetOn(FieldTargetClickDel2);
	}

	public void FieldTargetClickDel2(AllyWindow Ally)
	{
		if (!Ally.Info.Incapacitated)
		{
			Ally.Info.HealHP(Ally.Info.get_stat.maxhp, view: true);
			EventDisable(MainData.OrderStrings[0]);
		}
	}

	public override void UseButton3()
	{
		foreach (Character item in PlayData.TSavedata.Party)
		{
			item.HealHP(item.get_stat.maxhp / 2, view: true);
			EventDisable(MainData.OrderStrings[0]);
		}
	}
}

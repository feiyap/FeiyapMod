using GameDataEditor;

public class RE_BloodKey : RandomEventBaseScript
{
	public int NowHP;

	public int NeedHP;

	public bool isenable;

	public int eachHp;

	public override void UseButton1()
	{
		base.UseButton1();
		FieldAllyTargetOn(FieldTargetClickDel);
	}

	public override void EventOpen()
	{
		base.EventOpen();
		if (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3)
		{
			ButtonTextChange(0, MainData.OrderStrings[1], MainData.UseButtonTooltip[1]);
		}
	}

	public override string DescExtended(string OriginalDesc)
	{
		return base.DescExtended(OriginalDesc).Replace("&a", (NeedHP - NowHP).ToString());
	}

	public void FieldTargetClickDel(AllyWindow Ally)
	{
		if (Ally.Info.Hp > eachHp)
		{
			Ally.Info.Damage(eachHp);
			NowHP += eachHp;
		}
		if (NeedHP <= NowHP)
		{
			NowHP = 0;
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
			if (isenable)
			{
				ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
				EventDisable();
			}
			isenable = true;
		}
	}

	public override void EventInit()
	{
		base.EventInit();
		NeedHP = 24;
		eachHp = 12;
		if (PlayData.TSavedata.StageNum == 0 || PlayData.TSavedata.StageNum == 1)
		{
			NeedHP = 24;
			eachHp = 12;
		}
		if (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3)
		{
			NeedHP = 30;
			eachHp = 15;
		}
	}
}

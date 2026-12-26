using GameDataEditor;

public class RE_TrialofBrave : RandomEventBaseScript
{
	public string tier3item;

	public string tier2item;

	public string tier1item;

	public override void EventInit()
	{
		base.EventInit();
		tier1item = PlayData.GetHighTierReward();
		if (PlayData.TSavedata.StageNum == 1)
		{
			if (RandomManager.RandomPer(MainData.Key, 100, 50))
			{
				tier2item = GDEItemKeys.Item_Consume_ArtifactPouch;
			}
			else
			{
				tier2item = GDEItemKeys.Item_Consume_SkillBookInfinity;
			}
		}
		else
		{
			switch (RandomManager.RandomInt(MainData.Key, 0, 3))
			{
			case 0:
				tier2item = GDEItemKeys.Item_Misc_Item_Key;
				break;
			case 1:
			case 2:
				tier2item = PlayData.GetEquipRandom(2);
				break;
			}
		}
		switch (RandomManager.RandomInt(MainData.Key, 0, 3))
		{
		case 0:
			tier3item = GDEItemKeys.Item_Consume_SkillBookCharacter;
			break;
		case 1:
			tier3item = InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0].itemkey;
			break;
		case 2:
			tier3item = PlayData.GetEquipRandom(0);
			break;
		}
	}

	public override void EventOpen()
	{
		MyInven.InventoryItems[0] = null;
		MyInven.InventoryItems[1] = null;
		MyInven.InventoryItems[2] = null;
		MyInven.AddNewItem(ItemBase.GetItem(tier3item));
		MyInven.AddNewItem(ItemBase.GetItem(tier2item));
		MyInven.AddNewItem(ItemBase.GetItem(tier1item));
	}

	public override void UseButton1()
	{
		base.UseButton1();
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Trial_Brave), StageSystem.instance.StageData.BattleMap.Key, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
		if (PlayData.TSavedata.GetCustomValue<PlayDataCV_TrialofBrave>() == null)
		{
			PlayData.TSavedata.AddCustomValue(new PlayDataCV_TrialofBrave());
		}
		PlayDataCV_TrialofBrave customValue = PlayData.TSavedata.GetCustomValue<PlayDataCV_TrialofBrave>();
		customValue.TrialofBravetier1reward = tier1item;
		customValue.TrialofBravetier2reward = tier2item;
		customValue.TrialofBravetier3reward = tier3item;
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}
}

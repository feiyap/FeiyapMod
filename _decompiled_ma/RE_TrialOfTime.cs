using GameDataEditor;

public class RE_TrialOfTime : RandomEventBaseScript
{
	public string tier3item;

	public string tier2item;

	public string tier1item;

	public override bool SpacialApp()
	{
		if (SaveManager.NowData.GameOptions.CasualMode || SaveManager.Difficalty == 0)
		{
			return false;
		}
		return true;
	}

	public override void EventInit()
	{
		base.EventInit();
		PlayData.TSavedata.Timer = 180f;
		PlayData.TSavedata.TrialofTimeDifficulty = -1;
		tier1item = PlayData.GetHighTierReward();
		if (RandomManager.RandomPer(MainData.Key, 100, 50))
		{
			tier2item = GDEItemKeys.Item_Consume_ArtifactPouch;
		}
		else
		{
			tier2item = GDEItemKeys.Item_Consume_SkillBookInfinity;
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
		MyInven.AddNewItem(ItemBase.GetItem(tier2item));
		MyInven.AddNewItem(ItemBase.GetItem(tier1item));
	}

	public override void UseButton1()
	{
		PlayData.TSavedata.TrialofTimeDifficulty = 0;
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		PlayData.TSavedata.TrialofTimetier3reward = tier3item;
		PlayData.TSavedata.TrialofTimetier2reward = tier2item;
		PlayData.TSavedata.TrialofTimetier1reward = tier1item;
		EventDisable();
	}

	public override void UseButton2()
	{
		PlayData.TSavedata.TrialofTimeDifficulty = 1;
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		PlayData.TSavedata.TrialofTimetier3reward = tier3item;
		PlayData.TSavedata.TrialofTimetier2reward = tier2item;
		PlayData.TSavedata.TrialofTimetier1reward = tier1item;
		EventDisable();
	}
}

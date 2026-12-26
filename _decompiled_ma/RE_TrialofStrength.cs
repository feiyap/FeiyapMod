using GameDataEditor;
using I2.Loc;

public class RE_TrialofStrength : RandomEventBaseScript
{
	public string tier3item;

	public string tier2item;

	public string tier1item;

	public override void EventInit()
	{
		base.EventInit();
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
		MyInven.InventoryItems[2] = null;
		MyInven.AddNewItem(ItemBase.GetItem(tier3item));
		MyInven.AddNewItem(ItemBase.GetItem(tier2item));
		MyInven.AddNewItem(ItemBase.GetItem(tier1item));
	}

	public override string DescExtended(string OriginalDesc)
	{
		return base.DescExtended(OriginalDesc).Replace("&a", "200").Replace("&b", "230");
	}

	public override void UseButton1()
	{
		if (PlayData.Gold >= 500)
		{
			PlayData.Gold -= 500;
			base.UseButton1();
			if (PlayData.TSavedata.StageNum >= 3)
			{
				FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_TrialofStrength2), StageSystem.instance.StageData.BattleMap.Key, NomalBattle: false, Curse: false, "", "", NoGameover: true);
			}
			else
			{
				FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_TrialofStrength), StageSystem.instance.StageData.BattleMap.Key, NomalBattle: false, Curse: false, "", "", NoGameover: true);
			}
			if (PlayData.TSavedata.GetCustomValue<PlayDataCV_TrialofStrength>() == null)
			{
				PlayData.TSavedata.AddCustomValue(new PlayDataCV_TrialofStrength());
			}
			PlayDataCV_TrialofStrength customValue = PlayData.TSavedata.GetCustomValue<PlayDataCV_TrialofStrength>();
			customValue.TrialofStrangthtier3reward = tier3item;
			customValue.TrialofStrangthtier2reward = tier2item;
			customValue.TrialofStrangthtier1reward = tier1item;
			ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
			EventDisable();
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
		}
	}
}

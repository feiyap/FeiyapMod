using GameDataEditor;
using I2.Loc;

namespace WisdomTrial
{
    /// <summary>
    /// 智慧试炼。奖励档位与原版力量试炼相同，达成条件改为击杀猪的数量。
    /// </summary>
    public class RE_WisdomTrial : RandomEventBaseScript
    {
        public string tier1Item;

        public string tier2Item;

        public string tier3Item;

        public override void EventInit()
        {
            base.EventInit();
            this.tier3Item = PlayData.GetHighTierReward();
            if (RandomManager.RandomPer(this.MainData.Key, 100, 50))
            {
                this.tier2Item = GDEItemKeys.Item_Consume_ArtifactPouch;
            }
            else
            {
                this.tier2Item = GDEItemKeys.Item_Consume_SkillBookInfinity;
            }

            switch (RandomManager.RandomInt(this.MainData.Key, 0, 3))
            {
                case 0:
                    this.tier1Item = GDEItemKeys.Item_Consume_SkillBookCharacter;
                    break;
                case 1:
                    this.tier1Item = InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0].itemkey;
                    break;
                default:
                    this.tier1Item = PlayData.GetEquipRandom(0);
                    break;
            }
        }

        public override void EventOpen()
        {
            base.EventOpen();
            this.MyInven.InventoryItems[0] = null;
            this.MyInven.InventoryItems[1] = null;
            this.MyInven.InventoryItems[2] = null;
            this.MyInven.AddNewItem(ItemBase.GetItem(this.tier1Item));
            this.MyInven.AddNewItem(ItemBase.GetItem(this.tier2Item));
            this.MyInven.AddNewItem(ItemBase.GetItem(this.tier3Item));
        }

        public override void UseButton1()
        {
            if (PlayData.Gold < 500)
            {
                EffectView.SimpleTextout(this.MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
                return;
            }

            PlayData.Gold -= 500;
            base.UseButton1();
            if (PlayData.TSavedata.GetCustomValue<PlayDataCV_WisdomTrial>() == null)
            {
                PlayData.TSavedata.AddCustomValue(new PlayDataCV_WisdomTrial());
            }

            PlayDataCV_WisdomTrial save = PlayData.TSavedata.GetCustomValue<PlayDataCV_WisdomTrial>();
            save.Tier1 = this.tier1Item;
            save.Tier2 = this.tier2Item;
            save.Tier3 = this.tier3Item;
            save.Kills = 0;
            FieldSystem.instance.BattleStart(
                new GDEEnemyQueueData(ModItemKeys.EnemyQueue_Queue_WisdomTrial),
                StageSystem.instance.StageData.BattleMap.Key,
                false,
                false,
                "Noreward",
                "",
                true);
            this.ChangeDesc(this.MyUI.MainEventData.OrderStrings[0], true);
            this.EventDisable();
        }
    }

    /// <summary>
    /// 把本场试炼已经roll出的三档奖励带到战斗结算。
    /// </summary>
    public class PlayDataCV_WisdomTrial : CustomValue
    {
        public string Tier1;

        public string Tier2;

        public string Tier3;

        public int Kills;
    }
}

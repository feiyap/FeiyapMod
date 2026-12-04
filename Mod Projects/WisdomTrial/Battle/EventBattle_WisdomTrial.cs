using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

namespace WisdomTrial
{
    /// <summary>
    /// 智慧试炼战斗：记录开战时的生命，按击杀数发奖，并让浑圆接管出牌。
    /// </summary>
    public class EventBattle_WisdomTrial : PassiveBase, IP_BattleStart_UIOnBefore, IP_PlayerTurn, IP_PlayerTurn_1, IP_TurnEnd, IP_SomeOneDead, IP_BattleEnd, IP_OnlyDefeat
    {
        private readonly List<bool> partyDown = new List<bool>();

        private readonly List<int> partyHp = new List<int>();

        private readonly List<BattleChar> counted = new List<BattleChar>();

        private bool autoStarted;

        private bool defeated;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            Ins.NoTutorial = true;
            if (BattleSystem.instance != null && BattleSystem.instance.Reward != null)
            {
                BattleSystem.instance.Reward.Clear();
            }

            this.partyDown.Clear();
            this.partyHp.Clear();
            foreach (Character member in PlayData.TSavedata.Party)
            {
                this.partyDown.Add(member.Incapacitated);
                this.partyHp.Add(member.Hp);
            }

            this.defeated = false;
            WisdomTrialRuntime.ResetTurn();
            WisdomTrial_Pig.ClearCountdowns();
            FieldSystem.instance.BattleAfterDelegate = this.AfterBattle;
        }

        public void Turn()
        {
            this.autoStarted = false;
            WisdomTrialRuntime.BeginTurn();
            if (BattleSystem.instance != null)
            {
                BattleSystem.instance.CantTurnEnd = true;
            }
        }

        public void TurnEnd()
        {
            WisdomTrialRuntime.LockPlay();
        }

        public void Turn1()
        {
            if (this.autoStarted || BattleSystem.instance == null)
            {
                return;
            }

            this.autoStarted = true;
            BattleSystem.instance.StartCoroutine(WisdomTrialRuntime.AutoPlayWhenReady());
        }

        public void SomeOneDead(BattleChar DeadChar)
        {
            if (DeadChar == null || DeadChar.Info == null || DeadChar.Info.Ally)
            {
                return;
            }

            if (DeadChar.Info.KeyData != ModItemKeys.Enemy_WisdomTrial_Pig)
            {
                return;
            }

            if (this.counted.Contains(DeadChar))
            {
                return;
            }

            this.counted.Add(DeadChar);
            PlayDataCV_WisdomTrial save = PlayData.TSavedata.GetCustomValue<PlayDataCV_WisdomTrial>();
            if (save != null)
            {
                save.Kills++;
            }
        }

        public IEnumerator OnlyDefeat()
        {
            this.defeated = true;
            yield break;
        }

        public void BattleEnd()
        {
            WisdomTrial_Pig.ClearCountdowns();
            WisdomTrialRuntime.EndBattle();
            if (BattleSystem.instance != null)
            {
                BattleSystem.instance.CantTurnEnd = false;
            }
        }

        /// <summary>
        /// 回到地图后恢复开战时的生命，并按击杀数给出已经roll好的一档奖励。
        /// </summary>
        private void AfterBattle()
        {
            for (int i = 0; i < PlayData.TSavedata.Party.Count && i < this.partyHp.Count; i++)
            {
                PlayData.TSavedata.Party[i].Incapacitated = this.partyDown[i];
                PlayData.TSavedata.Party[i].Hp = this.partyHp[i];
            }

            PlayDataCV_WisdomTrial save = PlayData.TSavedata.GetCustomValue<PlayDataCV_WisdomTrial>();
            if (save == null)
            {
                return;
            }

            string reward = null;
            if (save.Kills >= 3)
            {
                reward = save.Tier3;
            }
            else if (save.Kills >= 2)
            {
                reward = save.Tier2;
            }
            else if (save.Kills >= 1)
            {
                reward = save.Tier1;
            }

            int kills = save.Kills;
            bool lost = this.defeated;
            PlayData.TSavedata.CustomValues.Remove(save);
            if (!string.IsNullOrEmpty(reward))
            {
                InventoryManager.Reward(ItemBase.GetItem(reward));
            }

            if (lost && kills <= 0)
            {
                ZhuLucy.Become();
            }
            else if (!lost)
            {
                ZhuLucy.Unlock();
            }
        }
    }
}

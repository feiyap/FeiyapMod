using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WisdomTrial
{
    /// <summary>
    /// 智慧试炼战斗：记录开战时的生命，限时 5 回合，按击杀数发奖，并让猪！接管出牌。
    /// </summary>
    public class EventBattle_WisdomTrial : PassiveBase, IP_BattleStart_UIOnBefore, IP_BattleStart_Ones, IP_PlayerTurn, IP_PlayerTurn_1, IP_TurnEnd, IP_SomeOneDead, IP_BattleEnd, IP_OnlyDefeat
    {
        public const int MaxTurns = 5;

        private readonly List<bool> partyDown = new List<bool>();

        private readonly List<int> partyHp = new List<int>();

        private readonly List<BattleChar> counted = new List<BattleChar>();

        private bool autoStarted;

        private bool trialEnding;

        private GameObject turnBanner;

        private TextMeshProUGUI turnBannerText;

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

            this.trialEnding = false;
            WisdomTrialRuntime.ResetTurn();
            WisdomTrial_Pig.ClearCountdowns();
            this.CreateTurnBanner(Ins);
            this.UpdateTurnBanner(MaxTurns);
            FieldSystem.instance.BattleAfterDelegate = this.AfterBattle;
        }

        public void BattleStart(BattleSystem Ins)
        {
            BattleSystem.DelayInput(WisdomTrialPigActor.PlayIntroCoroutine());
        }

        public void Turn()
        {
            this.autoStarted = false;
            WisdomTrialRuntime.BeginTurn();
            if (BattleSystem.instance != null)
            {
                BattleSystem.instance.CantTurnEnd = true;
                int leftTurns = Mathf.Max(0, MaxTurns - BattleSystem.instance.TurnNum + 1);
                this.UpdateTurnBanner(leftTurns);
            }
        }

        public void TurnEnd()
        {
            WisdomTrialRuntime.LockPlay();
            if (!this.trialEnding && BattleSystem.instance != null && !BattleSystem.instance.BattleEndBool && BattleSystem.instance.TurnNum >= MaxTurns)
            {
                this.trialEnding = true;
                BattleSystem.DelayInput(this.TrialEnd());
            }
        }

        public void Turn1()
        {
            if (this.autoStarted || this.trialEnding || BattleSystem.instance == null)
            {
                return;
            }

            this.autoStarted = true;
            BattleSystem.instance.StartCoroutine(WisdomTrialRuntime.AutoPlayWhenReady());
        }

        /// <summary>
        /// 第 5 回合结束后强制停止战斗：先让猪！告别离开，再进入战斗结束流程。
        /// </summary>
        private IEnumerator TrialEnd()
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool)
            {
                yield break;
            }

            battle.CantTurnEnd = true;
            if (battle.ActWindow != null)
            {
                battle.ActWindow.On = false;
            }

            this.UpdateTurnBanner(0);
            yield return WisdomTrialPigActor.PlayOutroAndLeaveCoroutine();
            yield return new WaitForSecondsRealtime(0.15f);

            battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool)
            {
                yield break;
            }

            battle.StartCoroutine(battle.StepStartEndBattle(BattleSystem.BattleEndType.ClearBattle));

            // 保持 DelayWait 直到 ClearBattle 将 BattleEndBool 置为 true，防止 MyTurn 提前开启第 6 回合。
            float waitEnd = 0f;
            while (BattleSystem.instance != null && !BattleSystem.instance.BattleEndBool && waitEnd < 2f)
            {
                waitEnd += Time.unscaledDeltaTime;
                yield return null;
            }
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
            yield return WisdomTrialPigActor.PlayOutroAndLeaveCoroutine();
        }

        public void BattleEnd()
        {
            WisdomTrial_Pig.ClearCountdowns();
            WisdomTrialRuntime.LockPlay();
            WisdomTrialPigActor.EnsureOutroOnBattleEnd();
            this.DestroyTurnBanner();
            if (BattleSystem.instance != null)
            {
                BattleSystem.instance.CantTurnEnd = false;
            }
        }

        /// <summary>
        /// 回到地图后恢复开战时的生命，并按击杀数给出已经roll好的一档奖励。
        /// 一只猪都没打倒（无论团灭还是 5 回合到时结束）都会变成猪露西。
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
            PlayData.TSavedata.CustomValues.Remove(save);
            if (!string.IsNullOrEmpty(reward))
            {
                InventoryManager.Reward(ItemBase.GetItem(reward));
            }

            if (kills <= 0)
            {
                ZhuLucy.Become();
            }
        }

        private void CreateTurnBanner(BattleSystem battle)
        {
            this.DestroyTurnBanner();
            if (battle == null || battle.TrialAlign == null)
            {
                return;
            }

            this.turnBanner = new GameObject("WisdomTrial_TurnBanner", typeof(RectTransform), typeof(Image));
            RectTransform rect = this.turnBanner.GetComponent<RectTransform>();
            rect.SetParent(battle.TrialAlign.transform, false);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(280f, 44f);
            rect.anchoredPosition = Vector2.zero;

            Image bg = this.turnBanner.GetComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.72f);
            bg.raycastTarget = false;

            GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.SetParent(rect, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10f, 4f);
            textRect.offsetMax = new Vector2(-10f, -4f);

            this.turnBannerText = textObj.GetComponent<TextMeshProUGUI>();
            WisdomTrialPigActor.ApplyGameFont(this.turnBannerText);
            this.turnBannerText.fontSize = 22f;
            this.turnBannerText.alignment = TextAlignmentOptions.Center;
            this.turnBannerText.color = new Color(0.98f, 0.92f, 0.76f, 1f);
            this.turnBannerText.raycastTarget = false;
        }

        private void UpdateTurnBanner(int leftTurns)
        {
            if (this.turnBannerText == null)
            {
                return;
            }

            if (leftTurns <= 0)
            {
                this.turnBannerText.text = WisdomTrialLoc.Get(WisdomTrialLoc.KeyTurnEnd);
                this.turnBannerText.color = new Color(0.95f, 0.3f, 0.22f, 1f);
                return;
            }

            this.turnBannerText.text = WisdomTrialLoc.Format(WisdomTrialLoc.KeyTurnLeft, leftTurns);
            if (leftTurns <= 1)
            {
                this.turnBannerText.color = new Color(0.95f, 0.28f, 0.2f, 1f);
            }
            else if (leftTurns == 2)
            {
                this.turnBannerText.color = new Color(0.98f, 0.62f, 0.25f, 1f);
            }
            else
            {
                this.turnBannerText.color = new Color(0.98f, 0.92f, 0.76f, 1f);
            }
        }

        private void DestroyTurnBanner()
        {
            if (this.turnBanner != null)
            {
                Object.Destroy(this.turnBanner);
                this.turnBanner = null;
            }

            this.turnBannerText = null;
        }
    }
}

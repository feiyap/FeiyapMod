using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GameDataEditor;
using HarmonyLib;
using UnityEngine;

namespace WisdomTrial
{
    /// <summary>
    /// 试炼进行中：每次抽牌改为展示牌库顶最多4张并选1张；出牌阶段从上到下自动打出。
    /// </summary>
    public static class WisdomTrialRuntime
    {
        public static bool AllowClick;

        public static bool BlockWaste;

        /// <summary>
        /// 猪！接管结束后为 true，玩家可以再出牌、使用固定能力。
        /// </summary>
        public static bool PlayerMayPlay;

        /// <summary>
        /// 卡牌效果打开了选择界面。这段时间自动出牌停住，选择权留给玩家。
        /// </summary>
        public static bool PlayerChoosing;

        internal static bool CallingOriginalDraw;

        /// <summary>
        /// 本回合因“哼唧！”触发的猪！出牌接管（仅接管出牌，不改变抽牌）。
        /// </summary>
        public static bool PigTakeoverActive;

        private static bool autoPlayRunning;

        private static bool pigTakeoverQueued;

        private static readonly List<Skill> skipped = new List<Skill>();

        private static bool lastReady;

        private static MethodInfo drawAction;

        public static bool IsAutoPlayActive
        {
            get
            {
                return IsTrial || PigTakeoverActive;
            }
        }

        public static bool IsTrial
        {
            get
            {
                BattleSystem battle = BattleSystem.instance;
                if (battle == null || battle.BattleExtended == null)
                {
                    return false;
                }

                for (int i = 0; i < battle.BattleExtended.Count; i++)
                {
                    if (battle.BattleExtended[i] is EventBattle_WisdomTrial)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public static void ResetTurn()
        {
            AllowClick = false;
            BlockWaste = false;
            PlayerMayPlay = false;
            PlayerChoosing = false;
            PigTakeoverActive = false;
            autoPlayRunning = false;
            pigTakeoverQueued = false;
            lastReady = false;
            skipped.Clear();
            WisdomTrialPigActor.ResetForNewBattle();
        }

        public static void BeginTurn()
        {
            AllowClick = false;
            BlockWaste = true;
            PlayerMayPlay = false;
            PlayerChoosing = false;
            lastReady = false;
            skipped.Clear();
        }

        public static void LockPlay()
        {
            PlayerMayPlay = false;
            PlayerChoosing = false;
            AllowClick = false;
            PigTakeoverActive = false;
        }

        public static void EndBattle()
        {
            AllowClick = false;
            BlockWaste = false;
            PlayerMayPlay = false;
            PlayerChoosing = false;
            PigTakeoverActive = false;
            autoPlayRunning = false;
            pigTakeoverQueued = false;
            lastReady = false;
            skipped.Clear();
            WisdomTrialPigActor.CleanupImmediate();
        }

        /// <summary>
        /// 排入 EffectDelaysAfter：等当前所有抽牌与连环自动施放技能（如“战旗”）彻底结算后再锁定操作并启动猪！代打。
        /// </summary>
        public static void QueuePigTakeover()
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool)
            {
                return;
            }

            if (autoPlayRunning)
            {
                PigTakeoverActive = true;
                return;
            }

            if (pigTakeoverQueued)
            {
                return;
            }

            pigTakeoverQueued = true;
            BattleSystem.DelayInputAfter(BeginPigTakeoverWhenQueueDrained());
        }

        public static void CancelQueuedTakeover()
        {
            pigTakeoverQueued = false;
        }

        private static IEnumerator BeginPigTakeoverWhenQueueDrained()
        {
            if (!pigTakeoverQueued)
            {
                yield break;
            }

            pigTakeoverQueued = false;
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool)
            {
                yield break;
            }

            TriggerPigTakeover();
            yield break;
        }

        /// <summary>
        /// 由“哼唧！”/“哼唧！+”触发：本回合由猪！接管出牌阶段，打完可打手牌后交还控制权。
        /// </summary>
        public static void TriggerPigTakeover()
        {
            pigTakeoverQueued = false;
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool)
            {
                return;
            }

            if (autoPlayRunning)
            {
                PigTakeoverActive = true;
                return;
            }

            BeginTurn();
            PigTakeoverActive = true;
            battle.CantTurnEnd = true;
            battle.StartCoroutine(AutoPlayWhenReady());
        }

        public static IEnumerator AutoPlayWhenReady()
        {
            if (autoPlayRunning)
            {
                yield break;
            }

            autoPlayRunning = true;
            IEnumerator routine = AutoPlayHand();
            while (true)
            {
                object current = null;
                bool hasNext;
                try
                {
                    hasNext = routine.MoveNext();
                    if (hasNext)
                    {
                        current = routine.Current;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[WisdomTrial] AutoPlayWhenReady 异常，交还回合控制权: " + ex);
                    autoPlayRunning = false;
                    ReleaseTurn();
                    yield break;
                }

                if (!hasNext)
                {
                    break;
                }

                yield return current;
            }

            autoPlayRunning = false;
            if (!IsTrial && WisdomTrialPigActor.IsPresent && !WisdomTrialPigActor.IsLeavingOrLeft)
            {
                yield return Pump(WisdomTrialPigActor.PlayOutroAndLeaveCoroutine());
            }

            ReleaseTurn();
        }

        private static void ReleaseTurn()
        {
            PlayerChoosing = false;
            AllowClick = false;
            BlockWaste = false;
            PigTakeoverActive = false;
            pigTakeoverQueued = false;
            PlayerMayPlay = true;
            BattleSystem battle = BattleSystem.instance;
            if (battle == null)
            {
                return;
            }

            battle.CantTurnEnd = false;
            if (battle.TargetSelecting && !SelectionOpen())
            {
                try
                {
                    battle.TargetSelectCancel();
                }
                catch (Exception)
                {
                }
            }
        }

        /// <summary>
        /// 从手牌列表开头往后找第一张能打的牌，由猪跳起抓起并朝敌人丢出后结算，循环直到一手都打不出。
        /// 选牌界面打开时停下来，等玩家选完再继续。
        /// </summary>
        private static IEnumerator AutoPlayHand()
        {
            yield return Pump(WaitUntilReady());
            BattleSystem initialBattle = BattleSystem.instance;
            if (initialBattle == null || initialBattle.BattleEndBool || !IsAutoPlayActive || !lastReady)
            {
                yield break;
            }

            // 抽到“哼唧！”时（以及兜底情况），猪从屏幕左边平移进场并弹出开场对话。
            if (!WisdomTrialPigActor.IsPresent)
            {
                yield return Pump(WisdomTrialPigActor.PlayIntroCoroutine());
            }

            int safety = 0;
            while (safety < 30)
            {
                yield return Pump(WaitUntilReady());
                BattleSystem battle = BattleSystem.instance;
                if (battle == null || battle.BattleEndBool || !IsAutoPlayActive || !lastReady)
                {
                    yield break;
                }

                Skill next = NextPlayable(battle);
                if (next == null)
                {
                    yield break;
                }

                safety++;
                BattleChar plannedChar = PreselectCharTarget(next);
                yield return Pump(WisdomTrialPigActor.PlayGrabAndThrowCoroutine(next, plannedChar));

                battle = BattleSystem.instance;
                if (battle == null || battle.BattleEndBool || !IsAutoPlayActive)
                {
                    yield break;
                }

                if (battle.AllyTeam != null && battle.AllyTeam.Skills.Contains(next) && CanPlay(next))
                {
                    yield return Pump(PlayOne(next, plannedChar));
                    ClearUnfinishedTarget(next);
                }

                yield return Pump(WaitUntilReady());
                battle = BattleSystem.instance;
                if (battle == null || battle.BattleEndBool || !IsAutoPlayActive || !lastReady)
                {
                    yield break;
                }

                if (battle.AllyTeam.Skills.Contains(next) && !skipped.Contains(next))
                {
                    skipped.Add(next);
                }
            }
        }

        /// <summary>
        /// 手动推进子协程。这样子流程抛错时不会把整段接管协程掐掉，出牌权还能交还。
        /// </summary>
        private static IEnumerator Pump(IEnumerator routine)
        {
            if (routine == null)
            {
                yield break;
            }

            while (true)
            {
                object current = null;
                bool hasNext;
                try
                {
                    hasNext = routine.MoveNext();
                    if (hasNext)
                    {
                        current = routine.Current;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[WisdomTrial] Pump 子协程异常: " + ex);
                    yield break;
                }

                if (!hasNext)
                {
                    yield break;
                }

                yield return current;
            }
        }

        private static Skill NextPlayable(BattleSystem battle)
        {
            BattleTeam team = battle.AllyTeam;
            for (int i = 0; i < team.Skills.Count; i++)
            {
                Skill skill = team.Skills[i];
                if (!skipped.Contains(skill) && CanPlay(skill))
                {
                    return skill;
                }
            }

            return null;
        }

        private static BattleChar PreselectCharTarget(Skill skill)
        {
            if (skill == null)
            {
                return null;
            }

            string key = skill.TargetTypeKey;
            if (key == GDEItemKeys.s_targettype_Misc
                || key == GDEItemKeys.s_targettype_choiceskill
                || key == GDEItemKeys.s_targettype_skill
                || key == GDEItemKeys.s_targettype_allskill)
            {
                return null;
            }

            try
            {
                return FindCharTarget(skill);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static IEnumerator PlayOne(Skill skill, BattleChar plannedTarget = null)
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || skill == null || skill.MyButton == null || SelectionOpen())
            {
                yield break;
            }

            if (battle.TargetSelecting)
            {
                battle.TargetSelectCancel();
            }

            bool choiceSkill = skill.TargetTypeKey == GDEItemKeys.s_targettype_choiceskill;
            AllowClick = true;
            try
            {
                skill.MyButton.Click();
            }
            catch (Exception)
            {
                AllowClick = false;
                yield break;
            }

            AllowClick = false;
            yield return null;

            if (choiceSkill)
            {
                yield return AutoPickOwnChoice(skill);
            }

            if (SelectionOpen())
            {
                yield break;
            }

            battle = BattleSystem.instance;
            if (battle == null || !battle.TargetSelecting || battle.SelectedSkill == null)
            {
                yield break;
            }

            try
            {
                AssignRandomTarget(battle, plannedTarget);
            }
            catch (Exception)
            {
                ClearUnfinishedTarget(skill);
            }
        }

        /// <summary>
        /// 只自动点「这张牌自己的选择目标」。抽牌、弃牌这类效果打开的选择界面不点。
        /// </summary>
        private static IEnumerator AutoPickOwnChoice(Skill skill)
        {
            float openWait = 0f;
            while (!SelectionOpen() && openWait < 2f && BattleSystem.instance != null && BattleSystem.instance.TargetSelecting)
            {
                openWait += Time.unscaledDeltaTime;
                yield return null;
            }

            SelectSkillList window = UnityEngine.Object.FindObjectOfType<SelectSkillList>();
            if (window == null)
            {
                yield break;
            }

            SkillButton choice = null;
            try
            {
                SkillButton[] buttons = window.GetComponentsInChildren<SkillButton>(false);
                List<SkillButton> choices = new List<SkillButton>();
                for (int i = 0; i < buttons.Length; i++)
                {
                    if (buttons[i] != null && buttons[i].Myskill != null && buttons[i].ClickDelegate != null)
                    {
                        choices.Add(buttons[i]);
                    }
                }

                choice = Pick(choices, skill);
            }
            catch (Exception)
            {
                choice = null;
            }

            if (choice == null)
            {
                yield break;
            }

            try
            {
                choice.Click();
            }
            catch (Exception)
            {
            }

            yield return null;
        }

        private static void AssignRandomTarget(BattleSystem battle, BattleChar plannedTarget = null)
        {
            Skill selected = battle.SelectedSkill;
            string targetKey = selected.TargetTypeKey;
            if (targetKey == GDEItemKeys.s_targettype_skill || targetKey == GDEItemKeys.s_targettype_allskill)
            {
                Skill card = FindCardTarget(selected);
                if (card == null)
                {
                    battle.TargetSelectCancel();
                }
                else
                {
                    battle.SkillTargetAdd(card);
                }

                return;
            }

            BattleChar target = null;
            if (plannedTarget != null && !plannedTarget.IsDead && BattleSystem.IsSelect(plannedTarget, selected))
            {
                target = plannedTarget;
            }
            else
            {
                target = FindCharTarget(selected);
            }

            if (target == null)
            {
                battle.TargetSelectCancel();
            }
            else
            {
                battle.SkillTargetAdd(target);
            }
        }

        /// <summary>
        /// 牌还在手里、目标选择却没结束时，取消选择，避免卡在箭头上。
        /// </summary>
        private static void ClearUnfinishedTarget(Skill skill)
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || !battle.TargetSelecting || SelectionOpen())
            {
                return;
            }

            if (skill != null && battle.AllyTeam != null && !battle.AllyTeam.Skills.Contains(skill))
            {
                return;
            }

            try
            {
                battle.TargetSelectCancel();
            }
            catch (Exception)
            {
            }
        }

        private static bool SelectionOpen()
        {
            return UnityEngine.Object.FindObjectOfType<SelectSkillList>() != null;
        }

        private static bool IsIdle(BattleSystem battle)
        {
            return battle != null
                && !battle.BattleEndBool
                && !battle.DelayWait
                && !battle.ListWait
                && !battle.TargetSelecting
                && !battle.EnemyCheck
                && battle.ActWindow.On
                && battle.Particles.Count == 0
                && !SelectionOpen();
        }

        /// <summary>
        /// 先等玩家把选择界面关完，再等行动窗口恢复。忙完才算 lastReady。
        /// </summary>
        private static IEnumerator WaitUntilReady()
        {
            lastReady = false;
            float busyTime = 0f;
            bool loggedSlowWait = false;
            bool triedRecoverActWindow = false;
            while (true)
            {
                BattleSystem battle = BattleSystem.instance;
                if (battle == null || battle.BattleEndBool || !IsAutoPlayActive)
                {
                    PlayerChoosing = false;
                    yield break;
                }

                if (SelectionOpen())
                {
                    PlayerChoosing = true;
                    busyTime = 0f;
                    loggedSlowWait = false;
                    triedRecoverActWindow = false;
                    yield return null;
                    continue;
                }

                PlayerChoosing = false;
                if (battle.TargetSelecting && battle.SelectedSkill != null)
                {
                    try
                    {
                        AssignRandomTarget(battle);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[WisdomTrial] WaitUntilReady 自动选目标异常: " + ex);
                    }

                    BattleSystem after = BattleSystem.instance;
                    if (after != null && after.TargetSelecting)
                    {
                        try
                        {
                            after.TargetSelectCancel();
                        }
                        catch (Exception)
                        {
                        }
                    }

                    yield return null;
                    continue;
                }

                if (IsIdle(battle))
                {
                    lastReady = true;
                    yield break;
                }

                busyTime += Time.unscaledDeltaTime;
                if (!loggedSlowWait && busyTime > 8f)
                {
                    loggedSlowWait = true;
                    Debug.LogWarning("[WisdomTrial] WaitUntilReady 等待超过 8s: " + FormatBattleState(battle));
                }

                if (!triedRecoverActWindow
                    && busyTime > 12f
                    && !battle.DelayWait
                    && !battle.ListWait
                    && !battle.TargetSelecting
                    && !battle.EnemyCheck
                    && battle.Particles.Count == 0
                    && battle.ActWindow != null
                    && !battle.ActWindow.On
                    && !battle.ActWindow.Cast)
                {
                    triedRecoverActWindow = true;
                    Debug.LogWarning("[WisdomTrial] 检测到 ActWindow.On 异常保持为 false，尝试恢复行动窗口: " + FormatBattleState(battle));
                    battle.ActWindow.On = true;
                    yield return null;
                    continue;
                }

                if (busyTime > 20f)
                {
                    Debug.LogWarning("[WisdomTrial] WaitUntilReady 超时(20s)，放弃接管并交还控制权: " + FormatBattleState(battle));
                    if (battle.TargetSelecting)
                    {
                        try
                        {
                            battle.TargetSelectCancel();
                        }
                        catch (Exception)
                        {
                        }
                    }

                    lastReady = IsIdle(BattleSystem.instance);
                    yield break;
                }

                yield return null;
            }
        }

        private static string FormatBattleState(BattleSystem battle)
        {
            if (battle == null)
            {
                return "battle=null";
            }

            int effCount = battle.EffectDelays != null ? battle.EffectDelays.Count : -1;
            int effAfterCount = battle.EffectDelaysAfter != null ? battle.EffectDelaysAfter.Count : -1;
            int dlgCount = battle.DialogueDelays != null ? battle.DialogueDelays.Count : -1;
            int waitListCount = battle.BattleWaitList != null ? battle.BattleWaitList.Count : -1;
            int particlesCount = battle.Particles != null ? battle.Particles.Count : -1;
            bool actOn = battle.ActWindow != null && battle.ActWindow.On;
            bool actCast = battle.ActWindow != null && battle.ActWindow.Cast;
            return "DelayWait=" + battle.DelayWait
                + ", ListWait=" + battle.ListWait
                + ", EnemyCheck=" + battle.EnemyCheck
                + ", TargetSelecting=" + battle.TargetSelecting
                + ", ActWindow.On=" + actOn
                + ", ActWindow.Cast=" + actCast
                + ", Particles=" + particlesCount
                + ", EffectDelays=" + effCount
                + ", EffectDelaysAfter=" + effAfterCount
                + ", DialogueDelays=" + dlgCount
                + ", BattleWaitList=" + waitListCount
                + ", IsDialogue=" + UIManager.GetIsdialogue
                + ", SelectionOpen=" + SelectionOpen();
        }

        private static bool CanPlay(Skill skill)
        {
            try
            {
                if (skill == null || skill.MyButton == null || skill.Master == null || skill.Master.MyTeam == null)
                {
                    return false;
                }

                // isExcept 是「放逐」：打出后不进弃牌堆，牌本身可以打。
                // 阵亡角色的手牌会另外被清掉，这里只看是否已死亡。
                if (skill.Master.IsDead || skill.NotAvailable || skill.MyButton.IsNowCasting)
                {
                    return false;
                }

                if (!skill.MyButton.interactable)
                {
                    return false;
                }

                return HasTarget(skill);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool HasTarget(Skill skill)
        {
            string key = skill.TargetTypeKey;
            if (key == GDEItemKeys.s_targettype_Misc)
            {
                return true;
            }

            if (key == GDEItemKeys.s_targettype_choiceskill)
            {
                return skill.ChoiceSkillList != null && skill.ChoiceSkillList.Count > 0;
            }

            if (key == GDEItemKeys.s_targettype_skill || key == GDEItemKeys.s_targettype_allskill)
            {
                return FindCardTarget(skill) != null;
            }

            if (key == GDEItemKeys.s_targettype_all_enemy || key == GDEItemKeys.s_targettype_all_ally || key == GDEItemKeys.s_targettype_all || key == GDEItemKeys.s_targettype_random_enemy)
            {
                return FindCharTarget(skill) != null;
            }

            return FindCharTarget(skill) != null;
        }

        private static BattleChar FindCharTarget(Skill skill)
        {
            List<BattleChar> candidates = new List<BattleChar>();
            BattleSystem battle = BattleSystem.instance;
            if (battle.EnemyList != null)
            {
                for (int i = 0; i < battle.EnemyList.Count; i++)
                {
                    if (BattleSystem.IsSelect(battle.EnemyList[i], skill))
                    {
                        candidates.Add(battle.EnemyList[i]);
                    }
                }
            }

            if (battle.AllyList != null)
            {
                for (int i = 0; i < battle.AllyList.Count; i++)
                {
                    if (BattleSystem.IsSelect(battle.AllyList[i], skill))
                    {
                        candidates.Add(battle.AllyList[i]);
                    }
                }
            }

            return Pick(candidates, skill);
        }

        private static Skill FindCardTarget(Skill skill)
        {
            List<Skill> candidates = new List<Skill>();
            List<Skill> hand = BattleSystem.instance.AllyTeam.Skills;
            for (int i = 0; i < hand.Count; i++)
            {
                if (!BattleSystem.instance.SkillTargetReturn(skill, hand[i]))
                {
                    candidates.Add(hand[i]);
                }
            }

            return Pick(candidates, skill);
        }

        /// <summary>
        /// 从合法目标里随机取一个。随机序列跟出手者绑定，和战斗内其他随机同一套。
        /// </summary>
        private static T Pick<T>(List<T> candidates, Skill skill) where T : class
        {
            if (candidates == null || candidates.Count == 0)
            {
                return null;
            }

            if (candidates.Count == 1)
            {
                return candidates[0];
            }

            try
            {
                RandomClass randomClass = RandomClass.CreateRandomClass(skill.Master.GetRandomClass().Target);
                return candidates.Random(randomClass);
            }
            catch (Exception)
            {
                return candidates[UnityEngine.Random.Range(0, candidates.Count)];
            }
        }

        internal static IEnumerator DrawChanged(BattleTeam team, int num, BattleTeam.DrawInput input)
        {
            if (team.CantDraw || !IsTrial || team != BattleSystem.instance.AllyTeam)
            {
                yield return InvokeOriginalDraw(team, num, input);
                yield break;
            }

            for (int i = 0; i < num; i++)
            {
                yield return BattleSystem.instance.StartCoroutine(team.DrawCheck());
                if (team.Skills_Deck.Count > 1)
                {
                    yield return ChooseOne(team);
                }

                yield return InvokeDrawAction(team, input);
                yield return new WaitForSecondsRealtime(0.05f);
            }
        }

        /// <summary>
        /// 展示牌库最上面最多4张，把选中的一张放到牌库顶，交给原本的抽牌把它入手。
        /// </summary>
        private static IEnumerator ChooseOne(BattleTeam team)
        {
            int count = team.Skills_Deck.Count;
            int show = count < 4 ? count : 4;
            List<Skill> shown = new List<Skill>();
            for (int i = 0; i < show; i++)
            {
                shown.Add(team.Skills_Deck[i]);
            }

            Skill picked = null;
            SelectSkillList.NewSelectSkillList(
                false,
                WisdomTrialLoc.Get(WisdomTrialLoc.KeyChooseDraw),
                shown,
                delegate(SkillButton button)
                {
                    picked = button.Myskill;
                },
                true,
                false,
                false,
                true);

            float waited = 0f;
            while (picked == null && waited < 120f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }

            if (picked != null && team.Skills_Deck.Contains(picked))
            {
                team.Skills_Deck.Remove(picked);
                team.Skills_Deck.Insert(0, picked);
            }

            float closing = 0f;
            while (UnityEngine.Object.FindObjectOfType<SelectSkillList>() != null && closing < 2f)
            {
                closing += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private static IEnumerator InvokeOriginalDraw(BattleTeam team, int num, BattleTeam.DrawInput input)
        {
            MethodInfo method = AccessTools.Method(typeof(BattleTeam), "_Draw", new Type[] { typeof(int), typeof(BattleTeam.DrawInput) });
            CallingOriginalDraw = true;
            IEnumerator routine = (IEnumerator)method.Invoke(team, new object[] { num, input });
            CallingOriginalDraw = false;
            if (routine == null)
            {
                yield break;
            }

            while (routine.MoveNext())
            {
                yield return routine.Current;
            }
        }

        private static IEnumerator InvokeDrawAction(BattleTeam team, BattleTeam.DrawInput input)
        {
            if (drawAction == null)
            {
                drawAction = AccessTools.Method(typeof(BattleTeam), "_DrawAction", new Type[] { typeof(BattleTeam.DrawInput) });
            }

            IEnumerator routine = (IEnumerator)drawAction.Invoke(team, new object[] { input });
            if (routine == null)
            {
                yield break;
            }

            while (routine.MoveNext())
            {
                yield return routine.Current;
            }
        }
    }

    [HarmonyPatch(typeof(BattleTeam), "_Draw", typeof(int), typeof(BattleTeam.DrawInput))]
    public static class WisdomTrialDrawPatch
    {
        public static bool Prefix(BattleTeam __instance, int Num, BattleTeam.DrawInput input, ref IEnumerator __result)
        {
            if (!WisdomTrialRuntime.IsTrial || __instance != BattleSystem.instance.AllyTeam || WisdomTrialRuntime.CallingOriginalDraw)
            {
                return true;
            }

            __result = WisdomTrialRuntime.DrawChanged(__instance, Num, input);
            return false;
        }
    }

    [HarmonyPatch(typeof(SkillButton), "Click")]
    public static class WisdomTrialClickPatch
    {
        public static bool Prefix(SkillButton __instance)
        {
            if (!WisdomTrialRuntime.IsAutoPlayActive || WisdomTrialRuntime.AllowClick || WisdomTrialRuntime.PlayerMayPlay || WisdomTrialRuntime.PlayerChoosing)
            {
                return true;
            }

            if (__instance.ClickDelegate != null && __instance.ClickDelegate.GetInvocationList().Length > 0)
            {
                return true;
            }

            if (__instance.GetComponentInParent<SelectSkillList>() != null)
            {
                return true;
            }

            return false;
        }
    }

    // 仅拦截玩家手动交换/弃牌（ClickWaste），不拦截系统或技能效果调用的 Waste()，避免 Skill.Delete() 失效甚至死循环。
    [HarmonyPatch(typeof(SkillButton), "ClickWaste")]
    public static class WisdomTrialWastePatch
    {
        public static bool Prefix()
        {
            if (!WisdomTrialRuntime.IsAutoPlayActive)
            {
                return true;
            }

            return !WisdomTrialRuntime.BlockWaste;
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "BattleInit")]
    public static class WisdomTrialPigBattleInitPatch
    {
        public static void Prefix()
        {
            WisdomTrialRuntime.ResetTurn();
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "TurnEnd")]
    public static class WisdomTrialPigTurnEndPatch
    {
        public static void Postfix()
        {
            if (!WisdomTrialRuntime.IsTrial)
            {
                WisdomTrialRuntime.PigTakeoverActive = false;
                WisdomTrialRuntime.CancelQueuedTakeover();
            }
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "ForceTurnEnd")]
    public static class WisdomTrialPigForceTurnEndPatch
    {
        public static void Prefix()
        {
            if (!WisdomTrialRuntime.IsTrial)
            {
                WisdomTrialRuntime.PigTakeoverActive = false;
                WisdomTrialRuntime.CancelQueuedTakeover();
            }
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "StepStartEndBattle")]
    public static class WisdomTrialStepEndBattlePatch
    {
        public static void Prefix()
        {
            if (WisdomTrialPigActor.IsPresent && !WisdomTrialPigActor.IsLeavingOrLeft)
            {
                WisdomTrialPigActor.EnsureOutroOnBattleEnd();
            }
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "BattleEnd")]
    public static class WisdomTrialPigBattleEndPatch
    {
        public static void Prefix()
        {
            WisdomTrialRuntime.EndBattle();
        }
    }
}

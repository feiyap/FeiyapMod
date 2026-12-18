using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using ChronoArkMod;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WisdomTrial
{
    /// <summary>
    /// 猪！代打时的猪 emoji 舞台演出控制器：
    /// 负责从左侧平移入场、弹出气泡对话、跳起抓取手牌最上方技能并朝敌人丢出，以及告别向右离场。
    /// </summary>
    public static class WisdomTrialPigActor
    {
        private const string PigImageFallback = @"H:\CAMod\智慧试炼\WisdomTrial_PigMainImage.png";

        // 猪在画布中的默认尺寸与停留位置（相对画面中央）。
        private static readonly Vector2 PigSize = new Vector2(180f, 158f);

        private static readonly Vector2 CenterPos = new Vector2(0f, -10f);

        private static Sprite pigSprite;

        private static GameObject stageRoot;

        private static RectTransform stageRect;

        private static RectTransform pigRect;

        private static Image pigImage;

        private static GameObject thrownCardObj;

        private static GameObject battleStopGuard;

        private static bool isPresent;

        private static bool isBusy;

        private static bool outroStarted;

        private static bool outroCompleted;

        private static Coroutine idleBounceRoutine;

        private static float idlePhase;

        public static bool IsPresent
        {
            get
            {
                return isPresent && stageRoot != null && pigRect != null;
            }
        }

        public static bool IsLeavingOrLeft
        {
            get
            {
                return outroStarted || outroCompleted || !IsPresent;
            }
        }

        /// <summary>
        /// 清理所有舞台对象与状态（战斗彻底退出或异常重置时调用）。
        /// </summary>
        public static void CleanupImmediate()
        {
            StopIdleBounce();
            ReleaseBattleStopGuard();
            DestroyThrownCard();
            if (stageRoot != null)
            {
                UnityEngine.Object.Destroy(stageRoot);
            }

            stageRoot = null;
            stageRect = null;
            pigRect = null;
            pigImage = null;
            isPresent = false;
            isBusy = false;
            outroStarted = false;
            outroCompleted = false;
        }

        /// <summary>
        /// 重置战斗开始前的状态标记。
        /// </summary>
        public static void ResetForNewBattle()
        {
            CleanupImmediate();
        }

        /// <summary>
        /// 猪 emoji 从屏幕左边平移至画面中央，并弹出开场对话。
        /// 若猪已在场上，则直接返回。
        /// </summary>
        public static IEnumerator PlayIntroCoroutine()
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool)
            {
                yield break;
            }

            if (IsPresent && !outroStarted)
            {
                yield break;
            }

            if (!EnsureStage(battle))
            {
                yield break;
            }

            isPresent = true;
            isBusy = true;
            outroStarted = false;
            outroCompleted = false;
            StopIdleBounce();

            try
            {
                float halfWidth = GetCanvasHalfWidth();
                Vector2 startPos = new Vector2(-halfWidth - PigSize.x * 0.8f, CenterPos.y);
                pigRect.anchoredPosition = startPos;
                // 原图朝左，向右入场时水平翻转朝右。
                SetFacingRight(true);
                pigRect.localRotation = Quaternion.identity;

                float duration = AdjustDuration(0.62f);
                float elapsed = 0f;
                while (elapsed < duration)
                {
                    if (pigRect == null || BattleSystem.instance == null)
                    {
                        yield break;
                    }

                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);
                    float ease = 1f - Mathf.Pow(1f - t, 3f);
                    float x = Mathf.Lerp(startPos.x, CenterPos.x, ease);
                    float hop = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f)) * 22f * (1f - t * 0.35f);
                    pigRect.anchoredPosition = new Vector2(x, CenterPos.y + hop);
                    yield return null;
                }

                if (pigRect != null)
                {
                    pigRect.anchoredPosition = CenterPos;
                }

                yield return ShowDialogueCoroutine(WisdomTrialLoc.Get(WisdomTrialLoc.KeyPigIntro));
            }
            finally
            {
                isBusy = false;
                if (IsPresent && !outroStarted)
                {
                    StartIdleBounce();
                }
            }
        }

        /// <summary>
        /// 猪跳起前往玩家最上方的目标技能，抓起技能替身并朝着敌人方向抛物线丢出。
        /// </summary>
        public static IEnumerator PlayGrabAndThrowCoroutine(Skill skill, BattleChar plannedTarget)
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool || skill == null)
            {
                yield break;
            }

            if (!IsPresent)
            {
                if (!EnsureStage(battle))
                {
                    yield break;
                }

                isPresent = true;
                pigRect.anchoredPosition = CenterPos;
                SetFacingRight(true);
            }

            isBusy = true;
            StopIdleBounce();

            SkillButton sourceButton = skill.MyButton;
            CanvasGroup sourceGroup = null;
            float originalAlpha = 1f;
            bool dimmedSource = false;

            try
            {
                Vector2 skillPos = ResolveSkillLocalPos(sourceButton);
                Vector2 grabStandPos = new Vector2(skillPos.x + 115f, skillPos.y + 10f);
                Vector2 originPos = pigRect.anchoredPosition;

                // 1. 朝手牌方向（左侧）跳起并落到最上方技能旁。
                SetFacingRight(grabStandPos.x >= originPos.x);
                float jumpToCardDuration = AdjustDuration(0.22f);
                yield return JumpArcCoroutine(originPos, grabStandPos, 85f, jumpToCardDuration, 10f);

                if (pigRect == null || BattleSystem.instance == null || BattleSystem.instance.BattleEndBool)
                {
                    yield break;
                }

                // 2. 抓起技能：生成该技能卡片的视觉替身并暂时淡化原手牌按钮。
                DestroyThrownCard();
                thrownCardObj = CreateSkillProxy(skill, sourceButton);
                if (thrownCardObj != null)
                {
                    RectTransform cardRect = thrownCardObj.GetComponent<RectTransform>();
                    cardRect.anchoredPosition = skillPos;
                }

                if (sourceButton != null && sourceButton.imagefade != null)
                {
                    sourceGroup = sourceButton.imagefade;
                    originalAlpha = sourceGroup.alpha;
                    sourceGroup.alpha = 0.15f;
                    dimmedSource = true;
                }

                // 3. 叼着技能跳回画面中央并转向敌人蓄力。
                Vector2 holdPos = CenterPos + new Vector2(-18f, 12f);
                SetFacingRight(true);
                float carryBackDuration = AdjustDuration(0.20f);
                float elapsed = 0f;
                while (elapsed < carryBackDuration)
                {
                    if (pigRect == null || BattleSystem.instance == null)
                    {
                        yield break;
                    }

                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / carryBackDuration);
                    float ease = SmoothStep(t);
                    Vector2 pos = Vector2.Lerp(grabStandPos, holdPos, ease);
                    pos.y += Mathf.Sin(t * Mathf.PI) * 60f;
                    pigRect.anchoredPosition = pos;
                    pigRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 14f, t));

                    if (thrownCardObj != null)
                    {
                        RectTransform cardRect = thrownCardObj.GetComponent<RectTransform>();
                        cardRect.anchoredPosition = pos + new Vector2(58f, 46f);
                        cardRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 18f, t));
                    }

                    yield return null;
                }

                // 4. 甩头前倾，把技能卡片朝着敌人方向抛物线丢出。
                Vector2 throwStart = thrownCardObj != null
                    ? thrownCardObj.GetComponent<RectTransform>().anchoredPosition
                    : (holdPos + new Vector2(58f, 46f));
                Vector2 enemyPos = ResolveEnemyThrowTargetPos(battle, plannedTarget);

                float throwDuration = AdjustDuration(0.24f);
                elapsed = 0f;
                while (elapsed < throwDuration)
                {
                    if (pigRect == null || BattleSystem.instance == null)
                    {
                        yield break;
                    }

                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / throwDuration);

                    // 猪做一个前冲甩头再回正的动作。
                    float pigT = Mathf.Clamp01(t * 1.8f);
                    float pigPunch = Mathf.Sin(pigT * Mathf.PI);
                    pigRect.anchoredPosition = Vector2.Lerp(holdPos, CenterPos, pigT) + new Vector2(pigPunch * 34f, pigPunch * 8f);
                    pigRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(14f, -18f, pigPunch) * (1f - pigT * 0.5f));

                    if (thrownCardObj != null)
                    {
                        RectTransform cardRect = thrownCardObj.GetComponent<RectTransform>();
                        Vector2 cardPos = Vector2.Lerp(throwStart, enemyPos, t);
                        cardPos.y += Mathf.Sin(t * Mathf.PI) * 125f;
                        cardRect.anchoredPosition = cardPos;
                        cardRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(18f, -340f, t));
                        float scale = Mathf.Lerp(0.92f, 0.58f, t * t);
                        cardRect.localScale = new Vector3(scale, scale, 1f);
                    }

                    yield return null;
                }

                if (pigRect != null)
                {
                    pigRect.anchoredPosition = CenterPos;
                    pigRect.localRotation = Quaternion.identity;
                }

                DestroyThrownCard();
            }
            finally
            {
                DestroyThrownCard();
                if (dimmedSource && sourceGroup != null)
                {
                    sourceGroup.alpha = originalAlpha;
                }

                if (pigRect != null)
                {
                    pigRect.anchoredPosition = CenterPos;
                    pigRect.localRotation = Quaternion.identity;
                }

                isBusy = false;
                if (IsPresent && !outroStarted)
                {
                    StartIdleBounce();
                }
            }
        }

        /// <summary>
        /// 猪弹出告别对话，随后向右平移直至离开屏幕并清理舞台。
        /// </summary>
        public static IEnumerator PlayOutroAndLeaveCoroutine()
        {
            if (outroCompleted || !IsPresent)
            {
                outroCompleted = true;
                CleanupImmediate();
                yield break;
            }

            if (outroStarted)
            {
                // 已有离场协程在跑，等待其结束即可，避免重复播放。
                float wait = 0f;
                while (!outroCompleted && wait < 10f)
                {
                    wait += Time.unscaledDeltaTime;
                    yield return null;
                }

                yield break;
            }

            outroStarted = true;
            isBusy = true;
            StopIdleBounce();
            DestroyThrownCard();

            try
            {
                if (pigRect != null)
                {
                    // 先平滑回到画面中央并面向右侧。
                    SetFacingRight(true);
                    pigRect.localRotation = Quaternion.identity;
                    Vector2 cur = pigRect.anchoredPosition;
                    if (Vector2.Distance(cur, CenterPos) > 6f)
                    {
                        float backDuration = AdjustDuration(0.18f);
                        float tBack = 0f;
                        while (tBack < backDuration && pigRect != null)
                        {
                            tBack += Time.unscaledDeltaTime;
                            pigRect.anchoredPosition = Vector2.Lerp(cur, CenterPos, SmoothStep(Mathf.Clamp01(tBack / backDuration)));
                            yield return null;
                        }
                    }

                    if (pigRect != null)
                    {
                        pigRect.anchoredPosition = CenterPos;
                    }
                }

                yield return ShowDialogueCoroutine(ResolveOutroLine());

                if (pigRect != null)
                {
                    float halfWidth = GetCanvasHalfWidth();
                    Vector2 startPos = pigRect.anchoredPosition;
                    Vector2 endPos = new Vector2(halfWidth + PigSize.x * 0.9f, CenterPos.y);
                    SetFacingRight(true);

                    float duration = AdjustDuration(0.65f);
                    float elapsed = 0f;
                    while (elapsed < duration && pigRect != null)
                    {
                        elapsed += Time.unscaledDeltaTime;
                        float t = Mathf.Clamp01(elapsed / duration);
                        float ease = t * t;
                        float x = Mathf.Lerp(startPos.x, endPos.x, ease);
                        float hop = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f)) * 22f;
                        pigRect.anchoredPosition = new Vector2(x, CenterPos.y + hop);
                        yield return null;
                    }
                }
            }
            finally
            {
                outroCompleted = true;
                CleanupImmediate();
            }
        }

        /// <summary>
        /// 战斗进入结束阶段时调用：若猪仍在场且尚未开始离场，则挂上 BattleStop 占位保护并异步播放离场演出，
        /// 确保原版 ClearBattle / Co_CanDefeatBattleEnd 等猪告别离场后再销毁 UI 或黑屏切场。
        /// </summary>
        public static void EnsureOutroOnBattleEnd()
        {
            if (!IsPresent || outroStarted || outroCompleted)
            {
                return;
            }

            BattleSystem battle = BattleSystem.instance;
            if (battle == null)
            {
                CleanupImmediate();
                return;
            }

            AcquireBattleStopGuard();
            battle.StartCoroutine(PlayOutroAndReleaseGuardCoroutine());
        }

        private static IEnumerator PlayOutroAndReleaseGuardCoroutine()
        {
            try
            {
                yield return PlayOutroAndLeaveCoroutine();
            }
            finally
            {
                ReleaseBattleStopGuard();
            }
        }

        private static void AcquireBattleStopGuard()
        {
            if (battleStopGuard != null)
            {
                return;
            }

            battleStopGuard = new GameObject("WisdomTrial_PigBattleStop");
            try
            {
                battleStopGuard.tag = "BattleStop";
            }
            catch (Exception)
            {
            }

            if (BattleSystem.instance != null && BattleSystem.instance.BattleWaitList != null
                && !BattleSystem.instance.BattleWaitList.Contains(battleStopGuard))
            {
                BattleSystem.instance.BattleWaitList.Add(battleStopGuard);
            }
        }

        private static void ReleaseBattleStopGuard()
        {
            if (battleStopGuard == null)
            {
                return;
            }

            if (BattleSystem.instance != null && BattleSystem.instance.BattleWaitList != null)
            {
                BattleSystem.instance.BattleWaitList.Remove(battleStopGuard);
            }

            UnityEngine.Object.Destroy(battleStopGuard);
            battleStopGuard = null;
        }

        private static bool EnsureStage(BattleSystem battle)
        {
            if (stageRoot != null && stageRect != null && pigRect != null)
            {
                stageRoot.transform.SetAsLastSibling();
                return true;
            }

            if (battle == null || battle.MainUICanvas == null)
            {
                return false;
            }

            Sprite sprite = LoadPigSprite();
            if (sprite == null)
            {
                return false;
            }

            stageRoot = new GameObject("WisdomTrial_PigStage", typeof(RectTransform));
            stageRect = stageRoot.GetComponent<RectTransform>();
            stageRect.SetParent(battle.MainUICanvas.transform, false);
            stageRect.anchorMin = Vector2.zero;
            stageRect.anchorMax = Vector2.one;
            stageRect.offsetMin = Vector2.zero;
            stageRect.offsetMax = Vector2.zero;
            stageRect.localScale = Vector3.one;
            stageRect.localRotation = Quaternion.identity;
            stageRoot.transform.SetAsLastSibling();

            GameObject pigObj = new GameObject("WisdomTrial_PigEmoji", typeof(RectTransform), typeof(Image));
            pigRect = pigObj.GetComponent<RectTransform>();
            pigRect.SetParent(stageRect, false);
            pigRect.anchorMin = new Vector2(0.5f, 0.5f);
            pigRect.anchorMax = new Vector2(0.5f, 0.5f);
            pigRect.pivot = new Vector2(0.5f, 0.5f);
            pigRect.sizeDelta = PigSize;
            pigRect.anchoredPosition = CenterPos;

            pigImage = pigObj.GetComponent<Image>();
            pigImage.sprite = sprite;
            pigImage.preserveAspect = true;
            pigImage.raycastTarget = false;
            pigImage.color = Color.white;

            return true;
        }

        private static string ResolveOutroLine()
        {
            if (WisdomTrialRuntime.IsTrial && PlayData.TSavedata != null)
            {
                PlayDataCV_WisdomTrial save = PlayData.TSavedata.GetCustomValue<PlayDataCV_WisdomTrial>();
                if (save == null || save.Kills <= 0)
                {
                    return WisdomTrialLoc.Get(WisdomTrialLoc.KeyPigOutroZeroKill);
                }
            }

            return WisdomTrialLoc.Get(WisdomTrialLoc.KeyPigOutro);
        }

        private static IEnumerator ShowDialogueCoroutine(string text)
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || stageRect == null || pigRect == null)
            {
                yield break;
            }

            BattleText bubble = null;
            if (UIManager.inst != null && UIManager.inst.BattleTalkTextUI != null)
            {
                try
                {
                    GameObject go = Misc.UIInst(UIManager.inst.BattleTalkTextUI, stageRect);
                    if (go != null)
                    {
                        bubble = go.GetComponent<BattleText>();
                    }
                }
                catch (Exception)
                {
                    bubble = null;
                }
            }

            if (bubble != null && bubble.Ptext != null)
            {
                if (battle.BattleWaitList != null)
                {
                    battle.BattleWaitList.Remove(bubble.gameObject);
                }

                RectTransform btRect = bubble.GetComponent<RectTransform>();
                bubble.transform.localScale = new Vector3(0.95f, 0.95f, 1f);
                bubble.transform.localRotation = Quaternion.identity;
                if (btRect != null)
                {
                    btRect.anchorMin = new Vector2(0.5f, 0.5f);
                    btRect.anchorMax = new Vector2(0.5f, 0.5f);
                    btRect.anchoredPosition = pigRect.anchoredPosition + new Vector2(0f, 130f);
                }

                bubble.Ptext.TextInput(text);

                // 等待原版气泡打字并停留（玩家可点击气泡或按 Space/E 立即跳过）。
                yield return battle.StartCoroutine(bubble.BattleTextOut());
                yield return new WaitForSecondsRealtime(0.24f);

                if (bubble != null)
                {
                    UnityEngine.Object.Destroy(bubble.gameObject);
                }

                yield break;
            }

            // 兜底：若原版 BattleTalkTextUI 不可用，使用轻量自绘对话框。
            yield return ShowFallbackDialogueCoroutine(text);
        }

        private static IEnumerator ShowFallbackDialogueCoroutine(string text)
        {
            if (stageRect == null || pigRect == null)
            {
                yield break;
            }

            GameObject box = new GameObject("WisdomTrial_PigBubble", typeof(RectTransform), typeof(Image));
            RectTransform boxRect = box.GetComponent<RectTransform>();
            boxRect.SetParent(stageRect, false);
            boxRect.anchorMin = new Vector2(0.5f, 0.5f);
            boxRect.anchorMax = new Vector2(0.5f, 0.5f);
            boxRect.sizeDelta = new Vector2(360f, 76f);
            boxRect.anchoredPosition = pigRect.anchoredPosition + new Vector2(0f, 135f);

            Image bg = box.GetComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);
            bg.raycastTarget = false;

            GameObject txtObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            RectTransform txtRect = txtObj.GetComponent<RectTransform>();
            txtRect.SetParent(boxRect, false);
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(14f, 8f);
            txtRect.offsetMax = new Vector2(-14f, -8f);

            TextMeshProUGUI tmp = txtObj.GetComponent<TextMeshProUGUI>();
            ApplyGameFont(tmp);
            tmp.text = text;
            tmp.fontSize = 24f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.raycastTarget = false;

            float wait = 1.6f;
            while (wait > 0f)
            {
                wait -= Time.unscaledDeltaTime;
                if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E))
                {
                    break;
                }

                yield return null;
            }

            UnityEngine.Object.Destroy(box);
        }

        private static IEnumerator JumpArcCoroutine(Vector2 from, Vector2 to, float height, float duration, float tiltDeg)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (pigRect == null || BattleSystem.instance == null)
                {
                    yield break;
                }

                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float ease = SmoothStep(t);
                Vector2 pos = Vector2.Lerp(from, to, ease);
                pos.y += Mathf.Sin(t * Mathf.PI) * height;
                pigRect.anchoredPosition = pos;
                pigRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * Mathf.PI) * tiltDeg);
                yield return null;
            }

            if (pigRect != null)
            {
                pigRect.anchoredPosition = to;
                pigRect.localRotation = Quaternion.identity;
            }
        }

        private static void StartIdleBounce()
        {
            StopIdleBounce();
            BattleSystem battle = BattleSystem.instance;
            if (battle != null && IsPresent)
            {
                idleBounceRoutine = battle.StartCoroutine(IdleBounceLoop());
            }
        }

        private static void StopIdleBounce()
        {
            if (idleBounceRoutine != null && BattleSystem.instance != null)
            {
                try
                {
                    BattleSystem.instance.StopCoroutine(idleBounceRoutine);
                }
                catch (Exception)
                {
                }
            }

            idleBounceRoutine = null;
        }

        private static IEnumerator IdleBounceLoop()
        {
            while (IsPresent && !isBusy && !outroStarted)
            {
                idlePhase += Time.unscaledDeltaTime * 3.2f;
                float bob = Mathf.Sin(idlePhase) * 6f;
                pigRect.anchoredPosition = new Vector2(CenterPos.x, CenterPos.y + bob);
                yield return null;
            }

            idleBounceRoutine = null;
        }

        private static GameObject CreateSkillProxy(Skill skill, SkillButton source)
        {
            if (stageRect == null)
            {
                return null;
            }

            Vector2 size = new Vector2(230f, 64f);
            if (source != null)
            {
                RectTransform srcRect = source.GetComponent<RectTransform>();
                if (srcRect != null && srcRect.rect.width > 40f && srcRect.rect.height > 20f)
                {
                    size = new Vector2(
                        Mathf.Clamp(srcRect.rect.width, 160f, 290f),
                        Mathf.Clamp(srcRect.rect.height, 48f, 92f));
                }
            }

            GameObject root = new GameObject("WisdomTrial_ThrownSkill", typeof(RectTransform), typeof(Image));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.SetParent(stageRect, false);
            rootRect.anchorMin = new Vector2(0.5f, 0.5f);
            rootRect.anchorMax = new Vector2(0.5f, 0.5f);
            rootRect.sizeDelta = size;
            rootRect.localScale = new Vector3(0.92f, 0.92f, 1f);

            Image frame = root.GetComponent<Image>();
            frame.raycastTarget = false;
            if (source != null && source.Window != null && source.Window.sprite != null)
            {
                frame.sprite = source.Window.sprite;
                frame.color = source.Window.color;
                frame.type = source.Window.type;
            }
            else
            {
                frame.color = new Color(0.14f, 0.16f, 0.24f, 0.94f);
            }

            // 技能图标
            Sprite iconSprite = source != null && source.SkillImage != null ? source.SkillImage.sprite : null;
            if (iconSprite != null)
            {
                GameObject iconObj = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                RectTransform iconRect = iconObj.GetComponent<RectTransform>();
                iconRect.SetParent(rootRect, false);
                iconRect.anchorMin = new Vector2(0f, 0.5f);
                iconRect.anchorMax = new Vector2(0f, 0.5f);
                iconRect.pivot = new Vector2(0f, 0.5f);
                float iconDim = Mathf.Max(38f, size.y - 10f);
                iconRect.sizeDelta = new Vector2(iconDim, iconDim);
                iconRect.anchoredPosition = new Vector2(8f, 0f);

                Image iconImg = iconObj.GetComponent<Image>();
                iconImg.sprite = iconSprite;
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;
            }

            // 技能名称
            string label = source != null && source.Name != null && !string.IsNullOrEmpty(source.Name.text)
                ? source.Name.text
                : (skill != null && skill.MySkill != null ? skill.MySkill.Name : string.Empty);
            if (!string.IsNullOrEmpty(label))
            {
                GameObject textObj = new GameObject("Name", typeof(RectTransform), typeof(TextMeshProUGUI));
                RectTransform textRect = textObj.GetComponent<RectTransform>();
                textRect.SetParent(rootRect, false);
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = new Vector2(iconSprite != null ? size.y + 8f : 12f, 4f);
                textRect.offsetMax = new Vector2(-10f, -4f);

                TextMeshProUGUI tmp = textObj.GetComponent<TextMeshProUGUI>();
                if (source != null && source.Name != null && source.Name.font != null)
                {
                    tmp.font = source.Name.font;
                    tmp.fontSharedMaterial = source.Name.fontSharedMaterial;
                }
                else
                {
                    ApplyGameFont(tmp);
                }

                tmp.text = label;
                tmp.fontSize = 20f;
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 12f;
                tmp.fontSizeMax = 22f;
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.color = Color.white;
                tmp.raycastTarget = false;
            }

            return root;
        }

        private static void DestroyThrownCard()
        {
            if (thrownCardObj != null)
            {
                UnityEngine.Object.Destroy(thrownCardObj);
                thrownCardObj = null;
            }
        }

        private static Vector2 ResolveSkillLocalPos(SkillButton button)
        {
            if (stageRect != null && button != null)
            {
                RectTransform btnRect = button.GetComponent<RectTransform>();
                if (btnRect != null)
                {
                    Vector3 worldCenter = btnRect.TransformPoint(btnRect.rect.center);
                    Vector3 local = stageRect.InverseTransformPoint(worldCenter);
                    return new Vector2(local.x, local.y);
                }
            }

            // 兜底：屏幕左上方手牌区。
            float halfW = GetCanvasHalfWidth();
            float halfH = GetCanvasHalfHeight();
            return new Vector2(-halfW * 0.62f, halfH * 0.36f);
        }

        private static Vector2 ResolveEnemyThrowTargetPos(BattleSystem battle, BattleChar plannedTarget)
        {
            // 优先飞向预选的敌方目标；若技能不以敌人为目标，仍朝场上存活敌人方向丢出。
            BattleChar target = null;
            if (plannedTarget != null && plannedTarget.Info != null && !plannedTarget.Info.Ally && !plannedTarget.IsDead)
            {
                target = plannedTarget;
            }
            else if (battle != null && battle.EnemyList != null && battle.EnemyList.Count > 0)
            {
                List<BattleEnemy> alive = new List<BattleEnemy>();
                for (int i = 0; i < battle.EnemyList.Count; i++)
                {
                    if (battle.EnemyList[i] != null && !battle.EnemyList[i].IsDead)
                    {
                        alive.Add(battle.EnemyList[i]);
                    }
                }

                if (alive.Count > 0)
                {
                    target = alive[alive.Count / 2];
                }
            }

            if (target != null && stageRect != null && Camera.main != null)
            {
                try
                {
                    Vector3 worldPos = target.GetTopPos();
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
                    if (screenPos.z > 0f)
                    {
                        Canvas canvas = battle != null ? battle.MainUICanvas : null;
                        Camera uiCam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                            ? (canvas.worldCamera != null ? canvas.worldCamera : (UIManager.inst != null ? UIManager.inst.UIcamera : null))
                            : null;
                        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stageRect, screenPos, uiCam, out Vector2 local))
                        {
                            float halfW = GetCanvasHalfWidth();
                            float halfH = GetCanvasHalfHeight();
                            local.x = Mathf.Clamp(local.x, -halfW * 0.8f, halfW * 0.85f);
                            local.y = Mathf.Clamp(local.y, -halfH * 0.6f, halfH * 0.8f);
                            return local;
                        }
                    }
                }
                catch (Exception)
                {
                }
            }

            // 兜底：敌阵所在的画面中上方偏右位置。
            return new Vector2(180f, 150f);
        }

        private static void SetFacingRight(bool right)
        {
            if (pigRect == null)
            {
                return;
            }

            // 原始素材朝左，scale.x < 0 表示翻转朝右。
            pigRect.localScale = new Vector3(right ? -1f : 1f, 1f, 1f);
        }

        private static float GetCanvasHalfWidth()
        {
            if (stageRect != null && stageRect.rect.width > 100f)
            {
                return stageRect.rect.width * 0.5f;
            }

            return 960f;
        }

        private static float GetCanvasHalfHeight()
        {
            if (stageRect != null && stageRect.rect.height > 100f)
            {
                return stageRect.rect.height * 0.5f;
            }

            return 540f;
        }

        private static float AdjustDuration(float baseSeconds)
        {
            bool fast = SaveManager.NowData != null && SaveManager.NowData.GameOptions.FastBattle;
            return fast ? baseSeconds * 0.72f : baseSeconds;
        }

        private static float SmoothStep(float t)
        {
            return t * t * (3f - 2f * t);
        }

        internal static void ApplyGameFont(TextMeshProUGUI tmp)
        {
            if (tmp == null)
            {
                return;
            }

            BattleSystem battle = BattleSystem.instance;
            if (battle != null && battle.FogTurnText != null && battle.FogTurnText.font != null)
            {
                tmp.font = battle.FogTurnText.font;
                tmp.fontSharedMaterial = battle.FogTurnText.fontSharedMaterial;
                return;
            }

            if (UIManager.inst != null && UIManager.inst.BattleTalkTextUI != null)
            {
                TextMeshProUGUI sample = UIManager.inst.BattleTalkTextUI.GetComponentInChildren<TextMeshProUGUI>(true);
                if (sample != null && sample.font != null)
                {
                    tmp.font = sample.font;
                    tmp.fontSharedMaterial = sample.fontSharedMaterial;
                }
            }
        }

        private static Sprite LoadPigSprite()
        {
            if (pigSprite != null)
            {
                return pigSprite;
            }

            string path = FindPigImagePath();
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError("找不到猪！演出图片 WisdomTrial_PigMainImage.png。");
                return null;
            }

            try
            {
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!tex.LoadImage(File.ReadAllBytes(path)))
                {
                    UnityEngine.Object.Destroy(tex);
                    Debug.LogError("猪！演出图片解码失败：" + path);
                    return null;
                }

                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                pigSprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0u,
                    SpriteMeshType.FullRect);
                pigSprite.name = "WisdomTrial_PigEmoji";
                return pigSprite;
            }
            catch (Exception ex)
            {
                Debug.LogError("加载猪！演出图片异常：" + ex);
                return null;
            }
        }

        private static string FindPigImagePath()
        {
            string modDir = ZhuLucy.ModDirectory;
            if (string.IsNullOrEmpty(modDir))
            {
                var info = ModManager.getModInfo("WisdomTrial");
                if (info != null)
                {
                    modDir = info.DirectoryName;
                }
            }

            if (!string.IsNullOrEmpty(modDir))
            {
                string inMod = Path.Combine(modDir, "Assets", "WisdomTrial_Pig", "WisdomTrial_PigMainImage.png");
                if (File.Exists(inMod))
                {
                    return inMod;
                }
            }

            if (File.Exists(PigImageFallback))
            {
                return PigImageFallback;
            }

            return null;
        }
    }
}

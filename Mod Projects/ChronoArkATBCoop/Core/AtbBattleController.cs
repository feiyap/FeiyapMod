using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkATBCoop.Net;
using UnityEngine;

namespace ChronoArkATBCoop.Core
{
    /// <summary>
    /// 挂接于 BattleSystem 上的战斗行动条总控组件（M1 单机闭环，结构已预留 M3 联机指令路由接入点）
    /// </summary>
    public class AtbBattleController : MonoBehaviour
    {
        public static AtbBattleController Instance { get; private set; }

        public BattleSystem Battle { get; private set; }
        public AtbPhase Phase { get; private set; } = AtbPhase.Inactive;

        public readonly List<AtbAllyTrack> Allies = new List<AtbAllyTrack>();
        public readonly List<AtbCountdownTrack> Countdowns = new List<AtbCountdownTrack>();
        public readonly List<AtbEnemyActionTrack> EnemyActions = new List<AtbEnemyActionTrack>();

        public AtbAllyTrack CurrentActiveTrack { get; private set; }
        public BattleAlly CurrentActiveAlly => CurrentActiveTrack != null ? CurrentActiveTrack.Ally : null;

        public AtbPreviewInfo HoverPreview { get; private set; }
        public float ThinkTimerRemaining { get; private set; }
        public bool IsAllowingVanillaTurnEnd { get; private set; }
        public bool IsManagedBattle => Battle != null && !Battle.BattleEndBool;
        public bool IsActive => IsManagedBattle && Phase != AtbPhase.Inactive;
        public bool IsLocalPlayersTurn => Phase == AtbPhase.WaitingAllyInput && CurrentActiveTrack != null &&
                                          PartyOwnershipManager.Instance.CanLocalPlayerControlSlot(CurrentActiveTrack.SlotIndex);

        private readonly Dictionary<BattleEnemy, int> _enemySpawnOrders = new Dictionary<BattleEnemy, int>();
        private int _nextEnemySpawnOrder = 1;
        private int _nextTrackId = 1;
        private bool _firstTurnInitialized;

        // 记录待扣除的技能行动条（解决露西牌 ActionAlly 指向 LucyChar 以及施放后过载变更的问题）
        private bool _hasPendingSkillDeduct;
        private int _pendingAtbCost;
        private int _pendingCounting;
        private Coroutine _activeLoopCo;
        private readonly Queue<AtbStepSyncPayload> _hostStepQueue = new Queue<AtbStepSyncPayload>();

        public static AtbBattleController Attach(BattleSystem battle)
        {
            if (battle == null)
            {
                return null;
            }
            AtbBattleController existing = battle.GetComponent<AtbBattleController>();
            if (existing != null)
            {
                existing.Init(battle);
                return existing;
            }
            AtbBattleController ctrl = battle.gameObject.AddComponent<AtbBattleController>();
            ctrl.Init(battle);
            return ctrl;
        }

        private void Init(BattleSystem battle)
        {
            Battle = battle;
            Instance = this;
            Phase = AtbPhase.Inactive;
            Allies.Clear();
            Countdowns.Clear();
            EnemyActions.Clear();
            _enemySpawnOrders.Clear();
            _nextEnemySpawnOrder = 1;
            _nextTrackId = 1;
            _firstTurnInitialized = false;
            _hasPendingSkillDeduct = false;
            CurrentActiveTrack = null;
            IsAllowingVanillaTurnEnd = false;
            HoverPreview = default(AtbPreviewInfo);
            _hostStepQueue.Clear();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            // 单机调试热键：F1~F4 切换模拟 P1~P4 视角，F5 恢复全控
            if (!PartyOwnershipManager.Instance.IsCoopSession)
            {
                if (Input.GetKeyDown(KeyCode.F1)) PartyOwnershipManager.Instance.SetLocalDebugSeat(0);
                else if (Input.GetKeyDown(KeyCode.F2)) PartyOwnershipManager.Instance.SetLocalDebugSeat(1);
                else if (Input.GetKeyDown(KeyCode.F3)) PartyOwnershipManager.Instance.SetLocalDebugSeat(2);
                else if (Input.GetKeyDown(KeyCode.F4)) PartyOwnershipManager.Instance.SetLocalDebugSeat(3);
                else if (Input.GetKeyDown(KeyCode.F5)) PartyOwnershipManager.Instance.SetLocalDebugSeat(-1);
            }

            if (Phase != AtbPhase.WaitingAllyInput || Battle == null || Battle.BattleEndBool)
            {
                return;
            }

            bool timeoutActive = AtbConfig.EnableThinkTimeout || PartyOwnershipManager.Instance.IsCoopSession;
            if (timeoutActive && Battle.ActWindow != null && Battle.ActWindow.On)
            {
                ThinkTimerRemaining -= Time.deltaTime;
                if (ThinkTimerRemaining <= 0f && IsLocalPlayersTurn)
                {
                    RequestDelayCurrentAlly();
                }
            }
        }

        /// <summary>
        /// 每大回合 MyTurn 抽牌及敌方排阵完毕后进入，保留友军上回合余条并开启跑条
        /// </summary>
        public void OnMacroTurnReady()
        {
            if (Battle == null || Battle.BattleEndBool)
            {
                return;
            }

            IsAllowingVanillaTurnEnd = false;
            _hasPendingSkillDeduct = false;
            CurrentActiveTrack = null;
            HoverPreview = default(AtbPreviewInfo);

            SyncPartyTracks();
            // 新大回合开始时清空全员 Ready 状态，但严格保留 AllyTrack.Atb 余条！
            for (int i = 0; i < Allies.Count; i++)
            {
                Allies[i].IsReady = false;
            }

            // 补录所有尚未入轨的敌方本回合技能红点
            SyncEnemyCastSkills();
            PruneInvalidTracks();

            _firstTurnInitialized = true;
            Battle.ActWindow.On = false;
            StartLoop(RunTimelineLoopCoroutine());
        }

        /// <summary>
        /// 同步我方角色轨道（仅对首次出现的角色赋予开局起跑条，老角色保持余条不变）
        /// </summary>
        public void SyncPartyTracks()
        {
            if (Battle == null)
            {
                return;
            }
            List<BattleAlly> allyList = Battle.AllyList;
            if (allyList == null)
            {
                return;
            }

            for (int i = 0; i < allyList.Count; i++)
            {
                BattleAlly ally = allyList[i];
                if (ally == null || ally.Dummy || ally.IsLucyNoC)
                {
                    continue;
                }
                AtbAllyTrack existing = FindAllyTrack(ally);
                if (existing == null)
                {
                    int initAtb = _firstTurnInitialized
                        ? 5000
                        : Mathf.Clamp(6000 + ally.GetStat.spd * 500 - i * 100, 2000, 9200);
                    Allies.Add(new AtbAllyTrack
                    {
                        Ally = ally,
                        SlotIndex = i,
                        Atb = initAtb,
                        DisplayAtb = initAtb,
                        IsReady = false
                    });
                }
                else
                {
                    existing.SlotIndex = i;
                }
            }
        }

        public void SyncEnemyCastSkills()
        {
            if (Battle == null || Battle.EnemyCastSkills == null)
            {
                return;
            }
            for (int i = 0; i < Battle.EnemyCastSkills.Count; i++)
            {
                RegisterEnemyCast(Battle.EnemyCastSkills[i]);
            }
        }

        public void RegisterEnemyCast(CastingSkill cs)
        {
            if (cs == null || cs.Usestate == null)
            {
                return;
            }
            BattleEnemy enemy = cs.Usestate as BattleEnemy;
            if (enemy == null || enemy.IsDead)
            {
                return;
            }

            for (int i = 0; i < EnemyActions.Count; i++)
            {
                if (EnemyActions[i].Casting == cs)
                {
                    return;
                }
            }

            if (!_enemySpawnOrders.TryGetValue(enemy, out int spawnOrder))
            {
                spawnOrder = _nextEnemySpawnOrder++;
                _enemySpawnOrders[enemy] = spawnOrder;
            }

            int skillIdx = 0;
            for (int i = 0; i < EnemyActions.Count; i++)
            {
                if (EnemyActions[i].Enemy == enemy)
                {
                    skillIdx++;
                }
            }

            int startAtb = AtbConfig.ComputeEnemyStartAtb(cs.CastSpeed);
            EnemyActions.Add(new AtbEnemyActionTrack
            {
                Id = _nextTrackId++,
                Casting = cs,
                Enemy = enemy,
                EnemySpawnOrder = spawnOrder,
                SkillOrderInEnemy = skillIdx,
                Atb = startAtb,
                DisplayAtb = startAtb,
                LastObservedCastSpeed = cs.CastSpeed
            });
        }

        /// <summary>
        /// 捕获即将施放的卡牌行动条代价（在 SkillTargetAdd 扣费与叠过载之前快照）
        /// </summary>
        public void CapturePendingSkillPlay(Skill skill)
        {
            if (skill == null || !IsActive || Phase != AtbPhase.WaitingAllyInput || CurrentActiveTrack == null)
            {
                return;
            }
            _hasPendingSkillDeduct = true;
            _pendingAtbCost = AtbConfig.ComputeSkillAtbCost(skill);
            _pendingCounting = Math.Max(0, skill.Counting);
            HoverPreview = default(AtbPreviewInfo);
        }

        /// <summary>
        /// 注册刚由 CastEnqueue 产生的玩家倒计时技能独立跑道节点（固定跑速 100）
        /// </summary>
        public void RegisterAllyCountdown(CastingSkill cs)
        {
            if (cs == null)
            {
                return;
            }
            for (int i = 0; i < Countdowns.Count; i++)
            {
                if (Countdowns[i].Casting == cs)
                {
                    return;
                }
            }

            BattleAlly caster = CurrentActiveAlly ?? (cs.Usestate as BattleAlly);
            AtbAllyTrack casterTrack = FindAllyTrack(caster);
            int slot = casterTrack != null ? casterTrack.SlotIndex : 0;
            int counting = _pendingCounting > 0 ? _pendingCounting : Math.Max(1, cs.skill != null ? cs.skill.Counting : 1);
            int startAtb = AtbConfig.ComputeCountdownStartAtb(counting);

            Countdowns.Add(new AtbCountdownTrack
            {
                Id = _nextTrackId++,
                Casting = cs,
                Caster = caster,
                CasterSlot = slot,
                Atb = startAtb,
                DisplayAtb = startAtb
            });
        }

        /// <summary>
        /// 原版「延迟敌人倒计时 +delta」自动转译为跑道推条
        /// </summary>
        public void OnEnemyCastSpeedChanged(CastingSkill cs, int oldSpeed, int newSpeed)
        {
            if (cs == null || newSpeed <= oldSpeed)
            {
                return;
            }
            for (int i = 0; i < EnemyActions.Count; i++)
            {
                AtbEnemyActionTrack track = EnemyActions[i];
                if (track.Casting == cs)
                {
                    int delta = newSpeed - oldSpeed;
                    int pushBack = delta * AtbConfig.EnemyCastSpeedSpacing;
                    track.Atb = Math.Max(0, track.Atb - pushBack);
                    track.DisplayAtb = track.Atb;
                    track.LastObservedCastSpeed = newSpeed;
                    return;
                }
            }
        }

        /// <summary>
        /// 由 BattleSystem.ActAfter 协程末尾回调：结算玩家出牌后的扣条并恢复跑条
        /// </summary>
        public void OnActAfterFinished()
        {
            if (Battle == null || Battle.BattleEndBool || Phase == AtbPhase.Inactive)
            {
                return;
            }

            if (_hasPendingSkillDeduct && CurrentActiveTrack != null)
            {
                int cost = _pendingAtbCost;
                _hasPendingSkillDeduct = false;
                _pendingAtbCost = 0;
                _pendingCounting = 0;

                CurrentActiveTrack.Atb = Math.Max(0, CurrentActiveTrack.Atb - cost);
                CurrentActiveTrack.DisplayAtb = CurrentActiveTrack.Atb;
                CurrentActiveTrack = null;
                HoverPreview = default(AtbPreviewInfo);

                Battle.ActWindow.On = false;
                StartLoop(RunTimelineLoopCoroutine());
                return;
            }

            // 若当前处于停表等待操作（例如玩家使用了 0 扣条交换手牌），保持窗口可交互；否则锁住防止跑条期间误点
            if (Phase != AtbPhase.WaitingAllyInput)
            {
                Battle.ActWindow.On = false;
            }
        }

        /// <summary>
        /// 统一延后待机：经由房主权威路由提交（单机零开销回环，联机走 Host 编号广播）
        /// </summary>
        public void RequestDelayCurrentAlly()
        {
            if (Phase != AtbPhase.WaitingAllyInput || CurrentActiveTrack == null || Battle == null || !IsLocalPlayersTurn)
            {
                return;
            }
            if (HostAuthorityRouter.Instance != null)
            {
                HostAuthorityRouter.Instance.SubmitCommand(NetMsgType.CmdDelay, new CmdDelayPayload
                {
                    ActorSlot = CurrentActiveTrack.SlotIndex
                });
            }
            else
            {
                ExecuteDelayApproved();
            }
        }

        public void ExecuteDelayApproved()
        {
            if (Phase != AtbPhase.WaitingAllyInput || CurrentActiveTrack == null || Battle == null)
            {
                return;
            }
            Battle.TargetSelectCancel();
            if (Battle.ActWindow != null && Battle.ActWindow.WasteButton != null)
            {
                Battle.ActWindow.WasteButton.Quit();
            }

            CurrentActiveTrack.Atb = Math.Max(0, CurrentActiveTrack.Atb - AtbConfig.DelayAtbCost);
            CurrentActiveTrack.DisplayAtb = CurrentActiveTrack.Atb;
            CurrentActiveTrack = null;
            HoverPreview = default(AtbPreviewInfo);

            Battle.ActWindow.On = false;
            StartLoop(RunTimelineLoopCoroutine());
        }

        /// <summary>
        /// 勾选当前行动角色的「结束本回合就绪」；经由房主权威路由提交
        /// </summary>
        public void RequestReadyCurrentAlly()
        {
            if (Phase != AtbPhase.WaitingAllyInput || CurrentActiveTrack == null || Battle == null || !IsLocalPlayersTurn)
            {
                return;
            }
            if (HostAuthorityRouter.Instance != null)
            {
                HostAuthorityRouter.Instance.SubmitCommand(NetMsgType.CmdToggleReady, new CmdReadyPayload
                {
                    ActorSlot = CurrentActiveTrack.SlotIndex,
                    Ready = true
                });
            }
            else
            {
                ExecuteReadyApproved(CurrentActiveTrack.SlotIndex, true);
            }
        }

        public void ExecuteReadyApproved(int slotIndex, bool ready)
        {
            if (Battle == null) return;

            for (int i = 0; i < Allies.Count; i++)
            {
                if (Allies[i].SlotIndex == slotIndex)
                {
                    Allies[i].IsReady = ready;
                    break;
                }
            }

            if (ready && CurrentActiveTrack != null && CurrentActiveTrack.SlotIndex == slotIndex && Phase == AtbPhase.WaitingAllyInput)
            {
                Battle.TargetSelectCancel();
                if (Battle.ActWindow != null && Battle.ActWindow.WasteButton != null)
                {
                    Battle.ActWindow.WasteButton.Quit();
                }

                CurrentActiveTrack = null;
                HoverPreview = default(AtbPreviewInfo);
                Battle.ActWindow.On = false;

                if (AreAllAliveAlliesReady())
                {
                    StartLoop(FastForwardTurnEndCoroutine());
                }
                else
                {
                    StartLoop(RunTimelineLoopCoroutine());
                }
            }
        }

        /// <summary>客机接收来自房主的权威 ATB 步进快照，彻底消除跨端帧率或浮点漂移</summary>
        public void EnqueueHostAtbStep(AtbStepSyncPayload step)
        {
            if (step != null)
            {
                _hostStepQueue.Enqueue(step);
            }
        }

        private void BroadcastHostAtbStep(AtbHitEvent hit)
        {
            HostAuthorityRouter router = HostAuthorityRouter.Instance;
            if (router == null || !router.IsCoopActive || !router.IsHost)
            {
                return;
            }

            AtbStepSyncPayload payload = new AtbStepSyncPayload
            {
                TurnNum = Battle != null ? Battle.TurnNum : 0,
                AllyAtbs = new int[Allies.Count],
                AllyReady = new bool[Allies.Count],
                CountdownAtbs = new int[Countdowns.Count],
                EnemyActionAtbs = new int[EnemyActions.Count],
                HitKind = (int)hit.Kind,
                HitIndex = ResolveHitIndex(hit),
                StepTimeUnits = hit.StepTimeUnits
            };

            for (int i = 0; i < Allies.Count; i++)
            {
                payload.AllyAtbs[i] = Allies[i].Atb;
                payload.AllyReady[i] = Allies[i].IsReady;
            }
            for (int i = 0; i < Countdowns.Count; i++) payload.CountdownAtbs[i] = Countdowns[i].Atb;
            for (int i = 0; i < EnemyActions.Count; i++) payload.EnemyActionAtbs[i] = EnemyActions[i].Atb;

            router.SubmitCommand(NetMsgType.AtbStepSync, payload);
        }

        private int ResolveHitIndex(AtbHitEvent hit)
        {
            switch (hit.Kind)
            {
                case AtbEventKind.Ally: return hit.AllyTrack != null ? hit.AllyTrack.SlotIndex : -1;
                case AtbEventKind.Countdown: return hit.CountdownTrack != null ? Countdowns.IndexOf(hit.CountdownTrack) : -1;
                case AtbEventKind.EnemyAction: return hit.EnemyActionTrack != null ? EnemyActions.IndexOf(hit.EnemyActionTrack) : -1;
                default: return -1;
            }
        }

        private AtbHitEvent ApplyHostStepSnapshot(AtbStepSyncPayload step)
        {
            if (step.AllyAtbs != null)
            {
                for (int i = 0; i < Allies.Count && i < step.AllyAtbs.Length; i++)
                {
                    Allies[i].Atb = step.AllyAtbs[i];
                    if (step.AllyReady != null && i < step.AllyReady.Length)
                    {
                        Allies[i].IsReady = step.AllyReady[i];
                    }
                }
            }
            if (step.CountdownAtbs != null)
            {
                for (int i = 0; i < Countdowns.Count && i < step.CountdownAtbs.Length; i++)
                {
                    Countdowns[i].Atb = step.CountdownAtbs[i];
                }
            }
            if (step.EnemyActionAtbs != null)
            {
                for (int i = 0; i < EnemyActions.Count && i < step.EnemyActionAtbs.Length; i++)
                {
                    EnemyActions[i].Atb = step.EnemyActionAtbs[i];
                }
            }

            AtbHitEvent hit = new AtbHitEvent
            {
                Kind = (AtbEventKind)step.HitKind,
                StepTimeUnits = step.StepTimeUnits
            };
            if (hit.Kind == AtbEventKind.Ally)
            {
                for (int i = 0; i < Allies.Count; i++)
                {
                    if (Allies[i].SlotIndex == step.HitIndex) { hit.AllyTrack = Allies[i]; break; }
                }
            }
            else if (hit.Kind == AtbEventKind.Countdown && step.HitIndex >= 0 && step.HitIndex < Countdowns.Count)
            {
                hit.CountdownTrack = Countdowns[step.HitIndex];
            }
            else if (hit.Kind == AtbEventKind.EnemyAction && step.HitIndex >= 0 && step.HitIndex < EnemyActions.Count)
            {
                hit.EnemyActionTrack = EnemyActions[step.HitIndex];
            }
            return hit;
        }

        /// <summary>
        /// 取消指定槽位的就绪状态（方便队友回蓝后反悔插队）
        /// </summary>
        public void CancelReady(int slotIndex)
        {
            if (Phase == AtbPhase.FastForwardTurnEnd || Phase == AtbPhase.Inactive)
            {
                return;
            }
            for (int i = 0; i < Allies.Count; i++)
            {
                if (Allies[i].SlotIndex == slotIndex)
                {
                    Allies[i].IsReady = false;
                    return;
                }
            }
        }

        /// <summary>
        /// 权限过滤核心：仅在停表等待且当前角色归属本机玩家时，允许该角色牌与公共手牌中的露西牌可交互
        /// </summary>
        public bool CanInteractSkill(Skill skill)
        {
            if (!IsActive)
            {
                return true;
            }
            if (Phase != AtbPhase.WaitingAllyInput || CurrentActiveTrack == null || skill == null || skill.Master == null)
            {
                return false;
            }
            if (!PartyOwnershipManager.Instance.CanLocalPlayerControlSlot(CurrentActiveTrack.SlotIndex))
            {
                return false;
            }
            if (skill.Master == CurrentActiveTrack.Ally)
            {
                return true;
            }
            // 露西本人不被控，允许任何满条角色（含被眩晕状态）打出露西牌并消耗自身行动条
            if (Battle != null && Battle.AllyTeam != null && (skill.Master == Battle.AllyTeam.LucyChar || skill.Master.IsLucyNoC))
            {
                return true;
            }
            return false;
        }

        public void SetHoverPreview(Skill skill)
        {
            if (Phase != AtbPhase.WaitingAllyInput || CurrentActiveTrack == null || skill == null || !CanInteractSkill(skill))
            {
                HoverPreview = default(AtbPreviewInfo);
                return;
            }

            int cost = AtbConfig.ComputeSkillAtbCost(skill);
            int projected = Math.Max(0, CurrentActiveTrack.Atb - cost);
            bool hasCd = skill.Counting >= 1;
            HoverPreview = new AtbPreviewInfo
            {
                Active = true,
                ActorSlot = CurrentActiveTrack.SlotIndex,
                CurrentAtb = CurrentActiveTrack.Atb,
                ProjectedAtb = projected,
                AtbCost = cost,
                HasCountdown = hasCd,
                CountdownStartAtb = hasCd ? AtbConfig.ComputeCountdownStartAtb(skill.Counting) : 0,
                IsLucyCard = skill.Master != null && (skill.Master.IsLucyNoC || (Battle != null && Battle.AllyTeam != null && skill.Master == Battle.AllyTeam.LucyChar)),
                SkillName = skill.MySkill != null ? skill.MySkill.Name : string.Empty
            };
        }

        public void ClearHoverPreview()
        {
            HoverPreview = default(AtbPreviewInfo);
        }

        private void StartLoop(IEnumerator routine)
        {
            if (_activeLoopCo != null)
            {
                StopCoroutine(_activeLoopCo);
                _activeLoopCo = null;
            }
            _activeLoopCo = StartCoroutine(routine);
        }

        private IEnumerator RunTimelineLoopCoroutine()
        {
            Phase = AtbPhase.Running;

            while (Battle != null && !Battle.BattleEndBool)
            {
                yield return WaitForBattleIdle();
                if (Battle == null || Battle.BattleEndBool || IsBattleConcluded())
                {
                    Phase = AtbPhase.Inactive;
                    yield break;
                }

                SyncPartyTracks();
                SyncEnemyCastSkills();
                PruneInvalidTracks();

                if (AreAllAliveAlliesReady())
                {
                    _activeLoopCo = StartCoroutine(FastForwardTurnEndCoroutine());
                    yield break;
                }

                // 快照推进前的显示位置
                Dictionary<object, float> startPos = CaptureDisplayPositions();
                AtbHitEvent hit;
                bool isCoopClient = HostAuthorityRouter.Instance != null && HostAuthorityRouter.Instance.IsCoopActive && !HostAuthorityRouter.Instance.IsHost;
                if (isCoopClient)
                {
                    float waitStart = Time.realtimeSinceStartup;
                    while (_hostStepQueue.Count == 0 && Battle != null && !Battle.BattleEndBool && Time.realtimeSinceStartup - waitStart < 15f)
                    {
                        yield return null;
                    }
                    if (_hostStepQueue.Count > 0)
                    {
                        hit = ApplyHostStepSnapshot(_hostStepQueue.Dequeue());
                    }
                    else
                    {
                        // 超时兜底本地确定性推进，防网络极端抖动死锁
                        hit = AtbTimelineSimulator.AdvanceToNextHit(Allies, Countdowns, EnemyActions, fastForwardOnly: false);
                    }
                }
                else
                {
                    hit = AtbTimelineSimulator.AdvanceToNextHit(Allies, Countdowns, EnemyActions, fastForwardOnly: false);
                    BroadcastHostAtbStep(hit);
                }
                if (hit.Kind == AtbEventKind.None)
                {
                    _activeLoopCo = StartCoroutine(FastForwardTurnEndCoroutine());
                    yield break;
                }

                // 依据步进长度平滑插值（0 费幻影剑 10 点短步进仅 0.06s，连砍极度干脆）
                if (hit.StepTimeUnits > 0.001f)
                {
                    float duration = Mathf.Clamp(hit.StepTimeUnits * 0.025f, 0.06f, 0.34f);
                    yield return AnimateDisplayPositions(startPos, duration);
                }
                else
                {
                    SnapDisplayPositions();
                }

                if (hit.Kind == AtbEventKind.Ally && hit.AllyTrack != null)
                {
                    CurrentActiveTrack = hit.AllyTrack;
                    ThinkTimerRemaining = AtbConfig.ThinkTimeoutSeconds;
                    Phase = AtbPhase.WaitingAllyInput;
                    Battle.ActWindow.On = true;
                    _activeLoopCo = null;
                    yield break;
                }

                if (hit.Kind == AtbEventKind.Countdown && hit.CountdownTrack != null)
                {
                    yield return ExecuteCountdownTrack(hit.CountdownTrack);
                    continue;
                }

                if (hit.Kind == AtbEventKind.EnemyAction && hit.EnemyActionTrack != null)
                {
                    yield return ExecuteEnemyActionTrack(hit.EnemyActionTrack);
                    continue;
                }
            }

            _activeLoopCo = null;
        }

        private IEnumerator FastForwardTurnEndCoroutine()
        {
            Phase = AtbPhase.FastForwardTurnEnd;
            CurrentActiveTrack = null;
            HoverPreview = default(AtbPreviewInfo);

            while (Battle != null && !Battle.BattleEndBool)
            {
                yield return WaitForBattleIdle();
                if (Battle == null || Battle.BattleEndBool || IsBattleConcluded())
                {
                    Phase = AtbPhase.Inactive;
                    yield break;
                }

                SyncEnemyCastSkills();
                PruneInvalidTracks();

                if (Countdowns.Count == 0 && EnemyActions.Count == 0)
                {
                    break;
                }

                Dictionary<object, float> startPos = CaptureDisplayPositions();
                AtbHitEvent hit = AtbTimelineSimulator.AdvanceToNextHit(Allies, Countdowns, EnemyActions, fastForwardOnly: true);
                if (hit.Kind == AtbEventKind.None)
                {
                    break;
                }

                if (hit.StepTimeUnits > 0.001f)
                {
                    float duration = Mathf.Clamp(hit.StepTimeUnits * 0.015f, 0.05f, 0.18f);
                    yield return AnimateDisplayPositions(startPos, duration);
                }
                else
                {
                    SnapDisplayPositions();
                }

                if (hit.Kind == AtbEventKind.Countdown && hit.CountdownTrack != null)
                {
                    yield return ExecuteCountdownTrack(hit.CountdownTrack);
                }
                else if (hit.Kind == AtbEventKind.EnemyAction && hit.EnemyActionTrack != null)
                {
                    yield return ExecuteEnemyActionTrack(hit.EnemyActionTrack);
                }
            }

            // 所有本回合剩余倒计时与敌方红点均已按跑道顺序放完 -> 交还给原版 EnemyTurn(true) 完成 TurnEnd 与 MyTurn
            if (Battle != null && !Battle.BattleEndBool)
            {
                Battle.CastSkills.Clear();
                Battle.EnemyCastSkills.Clear();
                IsAllowingVanillaTurnEnd = true;
                Phase = AtbPhase.ExecutingAction;
                Battle.ActWindow.On = false;
                Battle.StartCoroutine(Battle.EnemyTurn(EndButton: true));
            }

            _activeLoopCo = null;
        }

        private IEnumerator ExecuteCountdownTrack(AtbCountdownTrack track)
        {
            Phase = AtbPhase.ExecutingAction;
            Battle.ActWindow.On = false;
            Countdowns.Remove(track);

            if (track.Casting == null)
            {
                yield break;
            }

            // 施法者死亡或被眩晕时打断移除该倒计时技能节点
            bool interrupted = track.Caster == null || track.Caster.IsDead || track.Caster.GetStat.Stun;
            if (interrupted)
            {
                if (Battle.ActWindow != null)
                {
                    Battle.ActWindow.CastingWaste(track.Casting);
                }
                Battle.CastSkills.Remove(track.Casting);
                yield break;
            }

            yield return Battle.StartCoroutine(Battle.AllyCastingSkillUse(track.Casting));
            Battle.CastSkills.Remove(track.Casting);
            yield return WaitForBattleIdle();
        }

        private IEnumerator ExecuteEnemyActionTrack(AtbEnemyActionTrack track)
        {
            Phase = AtbPhase.ExecutingAction;
            Battle.ActWindow.On = false;
            EnemyActions.Remove(track);

            if (track.Casting == null || track.Enemy == null || track.Enemy.IsDead)
            {
                if (track.Casting != null)
                {
                    Battle.EnemyCastSkills.Remove(track.Casting);
                }
                yield break;
            }

            // 与原版 EnemyTurn 保持一致：施放前若 AI 需要动态重选目标则刷新目标
            try
            {
                if (track.Enemy.Ai != null && track.Enemy.Ai.ReturnTargetAI(track.Casting.skill))
                {
                    List<BattleChar> list = track.Enemy.Ai.TargetSelect(track.Casting.skill);
                    if (list != null && list.Count >= 1)
                    {
                        track.Casting.Target = list[0];
                    }
                    if (track.Casting.TargetPlus != null && list != null && list.Count >= 2)
                    {
                        track.Casting.TargetPlus = list[1];
                    }
                }
            }
            catch
            {
            }

            Battle.EnemyCheck = true;
            yield return Battle.StartCoroutine(Battle.EnemyActionScene(track.Casting));
            Battle.EnemyCastSkills.Remove(track.Casting);
            Battle.EnemyCheck = false;
            yield return WaitForBattleIdle();
        }

        private IEnumerator WaitForBattleIdle()
        {
            while (Battle != null && !Battle.BattleEndBool &&
                   (Battle.DelayWait || Battle.ListWait || Battle.Particles.Count != 0 ||
                    GameObject.FindGameObjectsWithTag("EffectView").Length != 0))
            {
                yield return new WaitForSeconds(0.05f);
            }
        }

        private Dictionary<object, float> CaptureDisplayPositions()
        {
            var dict = new Dictionary<object, float>();
            for (int i = 0; i < Allies.Count; i++) dict[Allies[i]] = Allies[i].DisplayAtb;
            for (int i = 0; i < Countdowns.Count; i++) dict[Countdowns[i]] = Countdowns[i].DisplayAtb;
            for (int i = 0; i < EnemyActions.Count; i++) dict[EnemyActions[i]] = EnemyActions[i].DisplayAtb;
            return dict;
        }

        private IEnumerator AnimateDisplayPositions(Dictionary<object, float> startPos, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                for (int i = 0; i < Allies.Count; i++)
                {
                    float s = startPos.TryGetValue(Allies[i], out float v) ? v : Allies[i].Atb;
                    Allies[i].DisplayAtb = Mathf.Lerp(s, Allies[i].Atb, t);
                }
                for (int i = 0; i < Countdowns.Count; i++)
                {
                    float s = startPos.TryGetValue(Countdowns[i], out float v) ? v : Countdowns[i].Atb;
                    Countdowns[i].DisplayAtb = Mathf.Lerp(s, Countdowns[i].Atb, t);
                }
                for (int i = 0; i < EnemyActions.Count; i++)
                {
                    float s = startPos.TryGetValue(EnemyActions[i], out float v) ? v : EnemyActions[i].Atb;
                    EnemyActions[i].DisplayAtb = Mathf.Lerp(s, EnemyActions[i].Atb, t);
                }
                yield return null;
            }
            SnapDisplayPositions();
        }

        private void SnapDisplayPositions()
        {
            for (int i = 0; i < Allies.Count; i++) Allies[i].DisplayAtb = Allies[i].Atb;
            for (int i = 0; i < Countdowns.Count; i++) Countdowns[i].DisplayAtb = Countdowns[i].Atb;
            for (int i = 0; i < EnemyActions.Count; i++) EnemyActions[i].DisplayAtb = EnemyActions[i].Atb;
        }

        private void PruneInvalidTracks()
        {
            Countdowns.RemoveAll(c => !c.IsValid || (Battle != null && !Battle.CastSkills.Contains(c.Casting)));
            EnemyActions.RemoveAll(e => !e.IsValid || (Battle != null && !Battle.EnemyCastSkills.Contains(e.Casting)));
        }

        private bool AreAllAliveAlliesReady()
        {
            bool anyAlive = false;
            for (int i = 0; i < Allies.Count; i++)
            {
                if (Allies[i].IsAlive)
                {
                    anyAlive = true;
                    if (!Allies[i].IsReady)
                    {
                        return false;
                    }
                }
            }
            return anyAlive;
        }

        private bool IsBattleConcluded()
        {
            if (Battle == null)
            {
                return true;
            }
            if (Battle.EnemyList == null || Battle.EnemyList.Count == 0)
            {
                return true;
            }
            for (int i = 0; i < Allies.Count; i++)
            {
                if (Allies[i].IsAlive)
                {
                    return false;
                }
            }
            return Allies.Count > 0;
        }

        public AtbAllyTrack FindAllyTrack(BattleAlly ally)
        {
            if (ally == null)
            {
                return null;
            }
            for (int i = 0; i < Allies.Count; i++)
            {
                if (Allies[i].Ally == ally)
                {
                    return Allies[i];
                }
            }
            return null;
        }
    }
}
